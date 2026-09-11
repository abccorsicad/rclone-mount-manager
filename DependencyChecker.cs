// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using Microsoft.Win32;

namespace RcloneMountManager
{
    public static class DependencyChecker
    {
        public static bool IsRcloneAvailable(string rcloneExePath)
        {
            try
            {
                var result = RcloneConfig.RunHidden(rcloneExePath, "version");
                return result.Success;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// WinFsp installa sempre il servizio Windows "WinFsp.Launcher": e' il modo
        /// piu' affidabile per rilevarlo senza dipendere da percorsi di installazione
        /// che sono cambiati piu' volte fra le versioni di WinFsp.
        /// </summary>
        public static bool IsWinFspInstalled()
        {
            try
            {
                foreach (var svc in ServiceController.GetServices())
                {
                    if (svc.ServiceName.Equals("WinFsp.Launcher", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch
            {
                // Se non riusciamo a interrogare i servizi, assumiamo che WinFsp non ci sia:
                // e' l'opzione piu' sicura (al peggio riproponiamo un'installazione gia' fatta).
            }
            return false;
        }

        /// <summary>
        /// Versione di rclone leggendo la prima riga di "rclone version" (es.
        /// "rclone v1.65.0"), con il prefisso "rclone " tolto per una visualizzazione
        /// piu' pulita accanto a un'etichetta che gia' dice "rclone". Null se il
        /// comando fallisce o rclone non e' disponibile al percorso indicato.
        /// </summary>
        public static string GetRcloneVersion(string rcloneExePath)
        {
            try
            {
                var result = RcloneConfig.RunHidden(rcloneExePath, "version");
                if (!result.Success || string.IsNullOrWhiteSpace(result.StdOut)) return null;

                string firstLine = result.StdOut
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();
                if (string.IsNullOrEmpty(firstLine)) return null;

                firstLine = firstLine.Trim();
                if (firstLine.StartsWith("rclone ", StringComparison.OrdinalIgnoreCase))
                    firstLine = firstLine.Substring("rclone ".Length).Trim();
                return firstLine;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Cartella di installazione di WinFsp. La via piu' affidabile e' leggere
        /// l'ImagePath del servizio "WinFsp.Launcher" (installato sempre insieme a
        /// WinFsp) e risalire da li' alla cartella radice: il percorso vero di
        /// installazione e' cambiato piu' volte fra le versioni, quindi non va mai
        /// indovinato per primo. Le due cartelle Program Files standard restano
        /// solo un ripiego, per il caso in cui il servizio non si trovi.
        /// </summary>
        /// <summary>
        /// Cartella di installazione di WinFsp, cioe' quella che contiene davvero
        /// license.txt. La via piu' affidabile e' partire dall'ImagePath del
        /// servizio "WinFsp.Launcher" (installato sempre insieme a WinFsp) e
        /// risalire le cartelle superiori FINCHE' non se ne trova una che
        /// contiene license.txt — non un numero fisso di livelli: le versioni
        /// piu' recenti di WinFsp installano i binari veri dentro una struttura
        /// "SxS" (es. WinFsp\SxS\sxs.&lt;timestamp&gt;\bin), con "WinFsp\bin" che e'
        /// solo una giunzione verso li'. Se il servizio e' registrato con il
        /// percorso gia' risolto della giunzione (non con quello della giunzione
        /// stessa), risalire di un livello fisso porta dentro la cartella SxS
        /// specifica della versione, non alla vera radice dell'installazione
        /// (dove sta license.txt, diversi livelli piu' in alto).
        /// </summary>
        public static string FindWinFspInstallDir()
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WinFsp.Launcher"))
                {
                    string imagePath = key != null ? key.GetValue("ImagePath") as string : null;
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        // Trim('"') (overload a singolo carattere) e' un pattern gia' visto causare
                        // MissingMethodException sul vero .NET Framework, pur compilando ed eseguendo
                        // senza problemi con Mono: quell'overload esiste solo nella libreria di Mono,
                        // non nella vera mscorlib di Windows. Si usa sempre la forma esplicita con
                        // array di caratteri, che e' quella davvero presente in .NET Framework.
                        string exePath = imagePath.Trim(new[] { '"' });
                        string dir = Path.GetDirectoryName(exePath);
                        string found = WalkUpToLicenseFile(dir);
                        if (found != null) return found;
                    }
                }
            }
            catch
            {
                // si prosegue con il ripiego sotto
            }

            foreach (var candidate in new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) + @"\WinFsp",
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + @"\WinFsp",
            })
            {
                if (File.Exists(Path.Combine(candidate, "license.txt"))) return candidate;
            }

            return null;
        }

        /// <summary>Risale da "dir" verso l'alto, al massimo per un numero ragionevole
        /// di livelli, finche' non trova una cartella che contiene davvero
        /// "license.txt". Null se non la trova entro il limite (evita di risalire
        /// all'infinito su un percorso inatteso).</summary>
        private static string WalkUpToLicenseFile(string dir)
        {
            const int maxLevels = 6;
            for (int i = 0; i < maxLevels && !string.IsNullOrEmpty(dir); i++)
            {
                if (File.Exists(Path.Combine(dir, "license.txt"))) return dir;
                dir = Path.GetDirectoryName(dir);
            }
            return null;
        }

        /// <summary>
        /// Versione di WinFsp letta dalle informazioni file di uno dei suoi
        /// eseguibili principali (stesso numero di versione per tutti i file della
        /// stessa release, sia in variante 32 che 64 bit). Null se la cartella di
        /// installazione non si trova, o nessuno dei file attesi e' presente.
        /// </summary>
        public static string GetWinFspVersion(string installDir)
        {
            if (string.IsNullOrEmpty(installDir)) return null;

            string[] candidates =
            {
                Path.Combine(installDir, "bin", "winfsp-x64.dll"),
                Path.Combine(installDir, "bin", "winfsp-x86.dll"),
                Path.Combine(installDir, "bin", "launchctl-x64.exe"),
                Path.Combine(installDir, "bin", "launchctl-x86.exe"),
            };

            foreach (var path in candidates)
            {
                if (!File.Exists(path)) continue;
                try
                {
                    var info = FileVersionInfo.GetVersionInfo(path);
                    if (!string.IsNullOrEmpty(info.FileVersion)) return info.FileVersion;
                }
                catch
                {
                    // prova il prossimo file candidato
                }
            }
            return null;
        }
    }
}
