// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;

namespace RcloneMountManager
{
    /// <summary>
    /// Scarica e installa i due componenti richiesti da rclone Mount Manager,
    /// usando gli URL letti da startupDownloadLinks.json (mai codificati qui):
    /// - rclone: zip ufficiale, estratto con TUTTI i suoi file (incluso il
    ///   file di licenza) in una sottocartella del programma.
    /// - WinFsp: installer .msi ufficiale, eseguito in modo NON silenzioso:
    ///   e' l'utente che accetta la licenza durante l'installazione guidata.
    /// </summary>
    public static class DependencyInstaller
    {
        /// <summary>Scarica ed estrae rclone in &lt;appDir&gt;\rclone\. Restituisce il percorso di rclone.exe.</summary>
        public static string DownloadAndInstallRclone(string appDir, string downloadUrl)
        {
            string rcloneDir = Path.Combine(appDir, "rclone");
            Directory.CreateDirectory(rcloneDir);

            string tempZip = Path.Combine(Path.GetTempPath(), "rclone-download-" + Guid.NewGuid().ToString("N") + ".zip");
            string tempExtract = Path.Combine(Path.GetTempPath(), "rclone-extract-" + Guid.NewGuid().ToString("N"));

            try
            {
                DownloadFile(downloadUrl, tempZip);

                Directory.CreateDirectory(tempExtract);
                ZipFile.ExtractToDirectory(tempZip, tempExtract);

                // Lo zip ufficiale contiene una sottocartella tipo
                // "rclone-vX.Y.Z-windows-amd64": ne copiamo TUTTO il contenuto
                // (rclone.exe, licenza COPYING, readme, git-log) in appDir\rclone\.
                string sourceDir = tempExtract;
                if (!File.Exists(Path.Combine(tempExtract, "rclone.exe")))
                {
                    var subdirs = Directory.GetDirectories(tempExtract);
                    if (subdirs.Length == 1) sourceDir = subdirs[0];
                }

                foreach (var file in Directory.GetFiles(sourceDir))
                {
                    string dest = Path.Combine(rcloneDir, Path.GetFileName(file));
                    File.Copy(file, dest, true);
                }

                string exePath = Path.Combine(rcloneDir, "rclone.exe");
                if (!File.Exists(exePath))
                    throw new InvalidOperationException(Lang.Get("dependencies.rclone.exemissing"));

                return exePath;
            }
            finally
            {
                TryDelete(tempZip);
                TryDeleteDir(tempExtract);
            }
        }

        /// <summary>
        /// Scarica l'installer WinFsp dall'URL indicato in startupDownloadLinks.json e lo
        /// avvia in modo NON silenzioso, aspettando che l'utente completi
        /// l'installazione guidata (dove accetta la licenza).
        /// </summary>
        public static void DownloadAndRunWinFspInstaller(InstallProgressForm progress, string downloadUrl)
        {
            string tempMsi = Path.Combine(Path.GetTempPath(), "winfsp-download-" + Guid.NewGuid().ToString("N") + ".msi");

            try
            {
                DownloadFile(downloadUrl, tempMsi);

                progress.Report(Lang.Get("dependencies.progress.winfsp.running"));

                var psi = new ProcessStartInfo
                {
                    FileName = tempMsi,
                    UseShellExecute = true, // apre l'installer MSI normale: NON silenzioso, l'utente accetta la licenza
                };
                using (var proc = Process.Start(psi))
                {
                    proc.WaitForExit();
                }
            }
            finally
            {
                TryDelete(tempMsi);
            }
        }

        private static void DownloadFile(string url, string destPath)
        {
            EnsureModernTls();
            using (var client = new WebClient())
            {
                client.Headers.Add("User-Agent", "RcloneMountManager");
                client.DownloadFile(url, destPath);
            }
        }

        /// <summary>
        /// Su .NET Framework il protocollo di sicurezza di default puo' non
        /// includere TLS 1.2 (dipende dalla configurazione di sistema): senza
        /// questo, i download falliscono con "impossibile creare un canale
        /// sicuro SSL/TLS" contro server moderni come downloads.rclone.org e
        /// github.com. Lo forziamo esplicitamente prima di ogni richiesta.
        /// </summary>
        private static void EnsureModernTls()
        {
            try
            {
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch
            {
                // Se anche questo fallisse (runtime molto vecchio), lasciamo il
                // comportamento di default: il download dara' comunque l'errore
                // chiaro, invece di far crashare il programma qui.
            }
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }

        private static void TryDeleteDir(string path)
        {
            try { if (Directory.Exists(path)) Directory.Delete(path, true); } catch { }
        }
    }
}
