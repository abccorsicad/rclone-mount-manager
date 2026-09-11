// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Mostra il contenuto testuale di un file di licenza locale. Generico
    /// apposta: lo stesso visualizzatore serve sia per la licenza del programma
    /// (LICENSE.txt accanto all'eseguibile) sia per quella di WinFsp (nella sua
    /// cartella di installazione) — cambia solo il titolo e il percorso passati.
    /// </summary>
    public class LicenseViewerForm : Form
    {
        private readonly TextBox _txtLicense = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9f),
            WordWrap = true,
        };

        public LicenseViewerForm(string title, string filePath)
        {
            AppIcon.Apply(this);
            Text = title;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            MinimumSize = new Size(480, 360);
            ClientSize = new Size(640, 480);

            _txtLicense.Text = LoadLicenseText(filePath);

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                Height = 46,
            };
            var btnClose = new Button { Text = Lang.Get("common.close"), Width = 90, DialogResult = DialogResult.OK };
            bottomPanel.Controls.Add(btnClose);

            Controls.Add(_txtLicense);
            Controls.Add(bottomPanel);

            AcceptButton = btnClose;
            CancelButton = btnClose;
        }

        private static string LoadLicenseText(string filePath)
        {
            try
            {
                return File.Exists(filePath) ? File.ReadAllText(filePath) : Lang.Get("license.notfound", filePath);
            }
            catch (Exception ex)
            {
                return Lang.Get("license.loaderror", ex.Message);
            }
        }
    }
}
