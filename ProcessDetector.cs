// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;

namespace RcloneMountManager
{
    public class RcloneProcessInfo
    {
        public int Pid;
        public string CommandLine;
    }

    /// <summary>Un'istanza di rclone.exe rilevata in esecuzione con --rc attivo, con
    /// tutto cio' che si riesce a dedurre dalla sola riga di comando (usato dalla
    /// finestra "Trasferimenti in corso", che mostra OGNI istanza con --rc trovata,
    /// non solo quelle avviate da questo stesso programma).</summary>
    public class RcloneInstanceInfo
    {
        public int Pid;
        public int Port;
        public string Remote;      // sorgente del mount (es. "onedrive:foto"), se individuata
        public string MountPoint;  // punto di mount locale (es. "E:\" o "C:\mnt\onedrive"), se individuato
        public string CommandLine;
    }

    /// <summary>
    /// Interroga i processi Windows realmente attivi (via WMI, perche' la classe
    /// Process di .NET non espone la riga di comando) per capire quali mount
    /// sono davvero montati in questo momento, indipendentemente dal fatto che
    /// siano stati avviati da questa istanza del programma o da una precedente.
    /// </summary>
    public static class ProcessDetector
    {
        private const int DefaultRcPort = 5572; // porta di default di "rclone rc" quando --rc-addr non e' specificato esplicitamente

        public static List<RcloneProcessInfo> FindProcesses(string exeName)
        {
            var result = new List<RcloneProcessInfo>();
            if (string.IsNullOrEmpty(exeName)) return result;

            string safeName = exeName.Replace("'", "''");
            string query = "SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = '" + safeName + "'";

            using (var searcher = new ManagementObjectSearcher(query))
            using (var results = searcher.Get())
            {
                foreach (ManagementObject mo in results)
                {
                    result.Add(new RcloneProcessInfo
                    {
                        Pid = Convert.ToInt32(mo["ProcessId"]),
                        CommandLine = mo["CommandLine"] != null ? mo["CommandLine"].ToString() : "",
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// Trova, fra i processi rclone attivi, quello che sta montando questo
        /// specifico remote: la riga di comando deve contenere sia "nome:" che
        /// il punto di mount (entrambi, per evitare falsi positivi con nomi corti).
        /// </summary>
        public static int? FindMatchingPid(List<RcloneProcessInfo> processes, MountEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.RemoteName)) return null;
            string remoteToken = entry.RemoteName + ":";

            foreach (var p in processes)
            {
                if (string.IsNullOrEmpty(p.CommandLine)) continue;
                bool hasRemote = p.CommandLine.IndexOf(remoteToken, StringComparison.OrdinalIgnoreCase) >= 0;
                bool hasMountPoint = !string.IsNullOrEmpty(entry.MountPoint) &&
                    p.CommandLine.IndexOf(entry.MountPoint, StringComparison.OrdinalIgnoreCase) >= 0;
                if (hasRemote && hasMountPoint) return p.Pid;
            }
            return null;
        }

        private static readonly Regex RcAddrPattern =
            new Regex(@"--rc-addr[=\s]+""?[^:""\s]*:(\d+)""?", RegexOptions.IgnoreCase);
        private static readonly Regex BareRcPattern =
            new Regex(@"(^|\s)--rc(\s|$)", RegexOptions.IgnoreCase);

        /// <summary>
        /// Legge dalla riga di comando stessa (non da uno stato salvato a parte)
        /// la porta --rc di un processo rclone mount, se presente. Cosi' non
        /// serve ricordare l'associazione mount-porta da nessuna parte: se il
        /// processo esiste ancora, WMI ce la restituisce sempre aggiornata; se
        /// non esiste piu', semplicemente non compare, senza alcun file da
        /// tenere sincronizzato ne' rischio di dati obsoleti dopo un crash.
        /// Riconosce sia "--rc-addr host:porta" (con o senza virgolette, con "="
        /// o spazio) sia il semplice flag "--rc" senza indirizzo esplicito, nel
        /// qual caso rclone usa la porta di default 5572 (utile per rilevare
        /// anche istanze rclone avviate da altrove, non solo da questo programma,
        /// che imposta sempre --rc-addr esplicitamente).
        /// </summary>
        public static int? ExtractRcPort(string commandLine)
        {
            if (string.IsNullOrEmpty(commandLine)) return null;

            var addrMatch = RcAddrPattern.Match(commandLine);
            if (addrMatch.Success)
            {
                int parsedPort;
                if (int.TryParse(addrMatch.Groups[1].Value, out parsedPort)) return parsedPort;
            }

            if (BareRcPattern.IsMatch(commandLine)) return DefaultRcPort;

            return null;
        }

        /// <summary>
        /// Rileva OGNI processo rclone.exe attivo con --rc, comunque sia stato
        /// avviato (da questo programma o no), per la finestra "Trasferimenti in
        /// corso": a differenza di FindMatchingPid (che cerca il PID di un mount
        /// GIA' NOTO), questa deduce remote e punto di mount direttamente dalla
        /// riga di comando, senza bisogno di un MountEntry di riferimento.
        /// </summary>
        public static List<RcloneInstanceInfo> DetectRunningInstancesWithRc()
        {
            var result = new List<RcloneInstanceInfo>();

            foreach (var p in FindProcesses("rclone.exe"))
            {
                if (string.IsNullOrEmpty(p.CommandLine)) continue;

                var port = ExtractRcPort(p.CommandLine);
                if (port == null) continue; // non avviato con --rc: fuori dallo scopo di questo elenco

                string remote, mountPoint;
                ExtractMountArgs(p.CommandLine, out remote, out mountPoint);

                result.Add(new RcloneInstanceInfo
                {
                    Pid = p.Pid,
                    Port = port.Value,
                    Remote = remote,
                    MountPoint = mountPoint,
                    CommandLine = p.CommandLine
                });
            }

            return result;
        }

        /// <summary>
        /// Individua remote sorgente e punto di mount dalla command line: cerca il
        /// token "mount" (sottocomando rclone) e prende i due argomenti posizionali
        /// successivi (non-flag).
        /// </summary>
        public static void ExtractMountArgs(string commandLine, out string remote, out string mountPoint)
        {
            remote = null;
            mountPoint = null;

            var tokens = TokenizeCommandLine(commandLine);
            int mountIndex = -1;
            for (int i = 0; i < tokens.Count; i++)
            {
                if (string.Equals(tokens[i], "mount", StringComparison.OrdinalIgnoreCase))
                {
                    mountIndex = i;
                    break;
                }
            }
            if (mountIndex < 0) return;

            var positional = new List<string>();
            for (int i = mountIndex + 1; i < tokens.Count && positional.Count < 2; i++)
            {
                var token = tokens[i];
                if (token.StartsWith("-", StringComparison.Ordinal)) continue; // salta flag e i loro valori "attaccati" (--flag=valore)
                positional.Add(token);
            }

            if (positional.Count >= 1) remote = positional[0];
            if (positional.Count >= 2) mountPoint = positional[1];
        }

        /// <summary>Tokenizzatore semplice che rispetta le virgolette doppie (sufficiente per una command line rclone).</summary>
        public static List<string> TokenizeCommandLine(string commandLine)
        {
            var tokens = new List<string>();
            if (string.IsNullOrEmpty(commandLine)) return tokens;

            var current = new StringBuilder();
            bool inQuotes = false;

            foreach (var c in commandLine)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }
                if (!inQuotes && char.IsWhiteSpace(c))
                {
                    if (current.Length > 0)
                    {
                        tokens.Add(current.ToString());
                        current.Length = 0;
                    }
                    continue;
                }
                current.Append(c);
            }
            if (current.Length > 0) tokens.Add(current.ToString());

            return tokens;
        }
    }
}

