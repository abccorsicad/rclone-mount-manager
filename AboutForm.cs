// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            AppIcon.Apply(this);
            Text = Lang.Get("about.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(360, 180);

            var lblProgram = new Label
            {
                Text = Lang.Get("about.program"),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                AutoSize = false,
                Location = new Point(16, 16),
                Size = new Size(328, 26),
            };

            var lblCredits = new Label
            {
                Text = Lang.Get("about.credits"),
                AutoSize = false,
                Location = new Point(16, 48),
                Size = new Size(328, 24),
            };

            var btnLicense = new Button { Text = Lang.Get("about.button.license"), Width = 150, Location = new Point(16, 100) };
            var btnClose = new Button { Text = Lang.Get("common.close"), Width = 90, Location = new Point(254, 138), DialogResult = DialogResult.OK };

            btnLicense.Click += (s, e) => { using (var dlg = new LicenseViewerForm()) dlg.ShowDialog(this); };

            Controls.Add(lblProgram);
            Controls.Add(lblCredits);
            Controls.Add(btnLicense);
            Controls.Add(btnClose);

            AcceptButton = btnClose;
            CancelButton = btnClose;
        }
    }
}
