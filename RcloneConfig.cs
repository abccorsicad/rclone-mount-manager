// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Diagnostics;
using System.Text;

namespace RcloneMountManager
{
    /// <summary>
    /// Esito di un comando rclone eseguito in background (nascosto).
    /// </summary>
    public class RcloneRunResult
    {
        public int ExitCode;
        public string StdOut;
        public string StdErr;
        public bool Success { get { return ExitCode == 0; } }
    }

    /// <summary>
    /// Wrapper per i comandi "rclone config create" / "rclone obscure".
    /// Le credenziali passano SOLO da qui verso rclone.exe: non vengono mai
    /// scritte in mounts.json (il file "leggero" con solo i dati di mount),
    /// per lo stesso motivo per cui il vecchio generatore di script non le
    /// salvava in localStorage. Fa eccezione solo l'export "completo" con
    /// credenziali, esplicitamente richiesto dall'utente e gestito a parte
    /// in FullConfigExport.cs.
    /// </summary>
    public static class RcloneConfig
    {
        /// <summary>
        /// Percorso del file rclone.conf dedicato a questo programma. Impostato
        /// una volta all'avvio (MainForm) e usato da RunHidden/RunInteractive per
        /// tutte le chiamate a rclone.exe, cosi' i remote gestiti da qui restano
        /// isolati dal rclone.conf di sistema e sono esportabili/importabili
        /// come semplice file.
        /// </summary>
        public static string ConfigPath = "";

        private static string WithConfig(string arguments)
        {
            if (string.IsNullOrEmpty(ConfigPath)) return arguments;
            return "--config " + QuoteArg(ConfigPath) + " " + arguments;
        }

        // ---------------------------------------------------------------
        // Quoting argomenti stile Windows (stesso algoritmo di winQuoteArg
        // nel vecchio tool: raddoppia i backslash, esegue l'escape delle
        // virgolette, cosi' password/percorsi con spazi o simboli arrivano
        // intatti a rclone.exe).
        // ---------------------------------------------------------------
        public static string QuoteArg(string s)
        {
            if (s == null) s = "";
            var result = new StringBuilder();
            result.Append('"');
            int i = 0;
            while (i < s.Length)
            {
                int numBackslashes = 0;
                while (i < s.Length && s[i] == '\\') { numBackslashes++; i++; }

                if (i == s.Length)
                {
                    for (int k = 0; k < numBackslashes * 2; k++) result.Append('\\');
                    break;
                }
                else if (s[i] == '"')
                {
                    for (int k = 0; k < numBackslashes * 2 + 1; k++) result.Append('\\');
                    result.Append('"');
                    i++;
                }
                else
                {
                    for (int k = 0; k < numBackslashes; k++) result.Append('\\');
                    result.Append(s[i]);
                    i++;
                }
            }
            result.Append('"');
            return result.ToString();
        }

        // ---------------------------------------------------------------
        // Esecuzione nascosta (per obscure, config dump, config show...)
        // ---------------------------------------------------------------
        public static RcloneRunResult RunHidden(string rcloneExePath, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = rcloneExePath,
                Arguments = WithConfig(arguments),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using (var proc = Process.Start(psi))
            {
                string stdout = proc.StandardOutput.ReadToEnd();
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                return new RcloneRunResult { ExitCode = proc.ExitCode, StdOut = stdout, StdErr = stderr };
            }
        }

        /// <summary>
        /// Esecuzione VISIBILE e interattiva: usata per "config create", perche'
        /// alcuni backend (OneDrive, Drive, Dropbox) aprono il browser per il
        /// login OAuth e possono fare altre domande dopo (es. quale account/drive
        /// usare) a cui bisogna poter rispondere digitando nella console.
        /// </summary>
        public static int RunInteractive(string rcloneExePath, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = rcloneExePath,
                Arguments = WithConfig(arguments),
                UseShellExecute = false,
                CreateNoWindow = false,
            };
            using (var proc = Process.Start(psi))
            {
                proc.WaitForExit();
                return proc.ExitCode;
            }
        }

        public static string Obscure(string rcloneExePath, string plainText)
        {
            var result = RunHidden(rcloneExePath, "obscure " + QuoteArg(plainText ?? ""));
            if (!result.Success)
                throw new InvalidOperationException("rclone obscure ha fallito: " + result.StdErr);
            return result.StdOut.Trim();
        }

        // ---------------------------------------------------------------
        // Costruzione della riga di comando "config create ..." per ogni tipo,
        // stessa logica del vecchio generatore di script.
        // ---------------------------------------------------------------

        public static string BuildOAuthArgs(string name, string cloudType)
        {
            if (cloudType == "drive") return "config create " + name + " drive scope=drive";
            if (cloudType == "onedrive") return "config create " + name + " onedrive";
            if (cloudType == "dropbox") return "config create " + name + " dropbox";
            throw new ArgumentException("Tipo non OAuth: " + cloudType);
        }

        public static string BuildWebdavArgs(string rcloneExePath, string name,
            string url, string vendor, string user, string pass)
        {
            string obscured = Obscure(rcloneExePath, pass);
            return "config create " + name + " webdav" +
                " url=" + QuoteArg(url) +
                " vendor=" + vendor +
                " user=" + QuoteArg(user) +
                " pass=" + QuoteArg(obscured);
        }

        public static string BuildSftpArgs(string rcloneExePath, string name,
            string host, string port, string user, string pass)
        {
            string obscured = Obscure(rcloneExePath, pass);
            return "config create " + name + " sftp" +
                " host=" + QuoteArg(host) +
                " port=" + QuoteArg(port) +
                " user=" + QuoteArg(user) +
                " pass=" + QuoteArg(obscured);
        }

        public static string BuildFtpArgs(string rcloneExePath, string name,
            string host, string port, string user, string pass, bool explicitTls, bool noCheckCert)
        {
            string obscured = Obscure(rcloneExePath, pass);
            string args = "config create " + name + " ftp" +
                " host=" + QuoteArg(host) +
                " port=" + QuoteArg(port) +
                " user=" + QuoteArg(user);
            if (explicitTls) args += " explicit_tls=true";
            if (explicitTls && noCheckCert) args += " no_check_certificate=true";
            args += " pass=" + QuoteArg(obscured);
            return args;
        }

        public static string BuildS3Args(string name, string provider,
            string accessKey, string secretKey, string endpoint, string region)
        {
            // La secret key S3 NON viene offuscata: e' cosi' anche nella configurazione standard di rclone.
            string args = "config create " + name + " s3" +
                " provider=" + provider +
                " access_key_id=" + QuoteArg(accessKey) +
                " secret_access_key=" + QuoteArg(secretKey);
            if (!string.IsNullOrEmpty(endpoint)) args += " endpoint=" + QuoteArg(endpoint);
            args += " region=" + QuoteArg(region);
            return args;
        }

    }
}
