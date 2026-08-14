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

        public LicenseViewerForm()
        {
            AppIcon.Apply(this);
            Text = Lang.Get("license.title");
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            MinimumSize = new Size(480, 360);
            ClientSize = new Size(640, 480);

            _txtLicense.Text = LoadLicenseText();

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                Height = 46,
            };

            var btnClose = new Button { Text = Lang.Get("common.close"), Width = 90, DialogResult = DialogResult.OK };
            var btnWinFsp = new Button { Text = Lang.Get("license.button.winfsp"), Width = 140 };
            var btnRclone = new Button { Text = Lang.Get("license.button.rclone"), Width = 140 };

            btnRclone.Click += (s, e) => OpenUrl("https://rclone.org");
            btnWinFsp.Click += (s, e) => OpenUrl("https://winfsp.dev");

            bottomPanel.Controls.Add(btnClose);
            bottomPanel.Controls.Add(btnWinFsp);
            bottomPanel.Controls.Add(btnRclone);

            Controls.Add(_txtLicense);
            Controls.Add(bottomPanel);

            AcceptButton = btnClose;
            CancelButton = btnClose;
        }

        private static string LoadLicenseText()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LICENSE.txt");
            try
            {
                return File.Exists(path) ? File.ReadAllText(path) : Lang.Get("license.notfound");
            }
            catch (Exception ex)
            {
                return Lang.Get("license.loaderror", ex.Message);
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
