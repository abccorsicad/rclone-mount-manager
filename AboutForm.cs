// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Finestra "Informazioni": tre sezioni (Rclone Mount Manager, rclone,
    /// WinFsp), ciascuna con nome+versione e due pulsanti (Licenza/Sito web).
    /// Nome e versione del programma sono in evidenza (carattere piu' grande
    /// e grassetto, letti direttamente dall'eseguibile in esecuzione, non da
    /// una costante di compilazione), con l'autore subito sotto; rclone e
    /// WinFsp sotto, in carattere normale, con la versione rilevata a runtime
    /// da ciascuno dei due. La finestra si dimensiona da sola sul contenuto
    /// vero (FormSizing.FitToContent), ma resta liberamente ridimensionabile
    /// a mano dopo.
    /// </summary>
    public class AboutForm : Form
    {
        public AboutForm(string rcloneExePath)
        {
            AppIcon.Apply(this);
            Text = Lang.Get("about.title");
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScroll = true;
            MinimumSize = new Size(340, 280);
            Font = new Font("Segoe UI", 9f);

            var root = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Padding = new Padding(16),
                Location = new Point(0, 0),
            };

            // --- Rclone Mount Manager: in evidenza, grassetto e piu' grande, con
            // l'autore subito sotto (prima dei pulsanti di questa stessa sezione) ---
            string mmVersion = GetOwnExeVersion();
            AddSectionHeader(root,
                mmVersion != null
                    ? Lang.Get("about.program") + "  " + Lang.Get("about.version.label", mmVersion)
                    : Lang.Get("about.program"),
                bold: true);
            var lblCredits = new Label
            {
                Text = Lang.Get("about.credits"),
                AutoSize = true,
                ForeColor = Color.Gray,
                Margin = new Padding(0, 0, 0, 8),
            };
            root.Controls.Add(lblCredits);
            AddSectionButtons(root,
                openLicense: () => ShowLocalLicense(Lang.Get("about.program"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LICENSE.txt")),
                openWebsite: () => OpenUrl("https://github.com/abccorsicad/rclone-mount-manager"));

            // --- rclone: carattere normale ---
            string rcloneVersion = DependencyChecker.GetRcloneVersion(rcloneExePath);
            AddSectionHeader(root,
                "rclone  " + (rcloneVersion != null
                    ? Lang.Get("about.version.label", rcloneVersion)
                    : Lang.Get("about.version.unavailable")),
                bold: false);
            AddSectionButtons(root,
                // La licenza di rclone non e' un file locale spedito col programma:
                // si apre direttamente la pagina ufficiale nel browser.
                openLicense: () => OpenUrl("https://rclone.org/licence/"),
                openWebsite: () => OpenUrl("https://rclone.org"));

            // --- WinFsp: carattere normale ---
            string winFspDir = DependencyChecker.FindWinFspInstallDir();
            string winFspVersion = DependencyChecker.GetWinFspVersion(winFspDir);
            AddSectionHeader(root,
                "WinFsp  " + (winFspVersion != null
                    ? Lang.Get("about.version.label", winFspVersion)
                    : Lang.Get("about.version.unavailable")),
                bold: false);
            AddSectionButtons(root,
                // La licenza di WinFsp e' un file locale nella sua cartella di
                // installazione (non spedito col programma: il percorso dipende
                // da dove l'utente l'ha installato). La mostriamo se la troviamo;
                // se non si trova, il visualizzatore stesso lo segnala invece di
                // far sparire il pulsante o fallire in silenzio.
                openLicense: () => ShowLocalLicense("WinFsp",
                    winFspDir != null ? Path.Combine(winFspDir, "license.txt") : ""),
                openWebsite: () => OpenUrl("https://winfsp.dev/"));

            // --- Chiudi: ultima riga del flusso, niente posizionamento manuale ---
            var closeRow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 16, 0, 0) };
            var btnClose = new Button { Text = Lang.Get("common.close"), Width = 90, DialogResult = DialogResult.OK };
            closeRow.Controls.Add(btnClose);
            root.Controls.Add(closeRow);

            Controls.Add(root);
            AcceptButton = btnClose;
            CancelButton = btnClose;

            // Il pannello e' gia' completo a questo punto (tutti i controlli
            // aggiunti sopra): la sua dimensione preferita riflette esattamente
            // lo spazio che serve davvero, non un ClientSize indovinato a mano.
            FormSizing.FitToContent(this, root);
        }

        /// <summary>Aggiunge la riga nome+versione di una sezione (senza i pulsanti,
        /// per poter inserire altro fra l'intestazione e i pulsanti se serve).</summary>
        private static void AddSectionHeader(FlowLayoutPanel root, string headerText, bool bold)
        {
            var lbl = new Label
            {
                Text = headerText,
                Font = bold ? new Font("Segoe UI", 14f, FontStyle.Bold) : new Font("Segoe UI", 10f),
                AutoSize = true,
                Margin = new Padding(0, bold ? 4 : 14, 0, 4),
            };
            root.Controls.Add(lbl);
        }

        /// <summary>Aggiunge la riga con i due pulsanti (Licenza/Sito web) di una sezione.</summary>
        private static void AddSectionButtons(FlowLayoutPanel root, Action openLicense, Action openWebsite)
        {
            var buttonRow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0),
            };
            var btnLicense = new Button { Text = Lang.Get("about.button.license"), Width = 150 };
            var btnWebsite = new Button { Text = Lang.Get("about.button.website"), Width = 150, Margin = new Padding(6, 0, 0, 0) };
            btnLicense.Click += (s, e) => openLicense();
            btnWebsite.Click += (s, e) => openWebsite();
            buttonRow.Controls.Add(btnLicense);
            buttonRow.Controls.Add(btnWebsite);
            root.Controls.Add(buttonRow);
        }

        private void ShowLocalLicense(string title, string filePath)
        {
            using (var dlg = new LicenseViewerForm(Lang.Get("license.title") + " — " + title, filePath))
                dlg.ShowDialog(this);
        }

        /// <summary>Versione letta direttamente dal file .exe in esecuzione (non da una
        /// costante di compilazione), cosi' riflette sempre il file davvero installato.</summary>
        private static string GetOwnExeVersion()
        {
            try
            {
                return FileVersionInfo.GetVersionInfo(Application.ExecutablePath).FileVersion;
            }
            catch
            {
                return null;
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch
            {
                // Se non riesce ad aprire il browser, non e' un'operazione critica: ignoriamo in silenzio.
            }
        }
    }
}
