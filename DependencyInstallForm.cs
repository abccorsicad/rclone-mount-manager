// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Spiega cosa sta per essere scaricato/installato (e con quale licenza)
    /// prima di procedere: l'utente deve poter scegliere consapevolmente.
    /// </summary>
    public class DependencyInstallForm : Form
    {
        private readonly Button _btnContinue = new Button { Text = null, DialogResult = DialogResult.OK, Width = 100 };
        private readonly Button _btnCancel = new Button { Text = null, DialogResult = DialogResult.Cancel, Width = 100 };

        public DependencyInstallForm(bool needRclone, bool needWinFsp)
        {
            AppIcon.Apply(this);
            Text = Lang.Get("dependencies.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(460, 260);

            var lblTitle = new Label
            {
                Text = Lang.Get("dependencies.explain.title"),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                AutoSize = false,
                Location = new Point(16, 14),
                Size = new Size(428, 24),
            };

            var lblIntro = new Label
            {
                Text = Lang.Get("dependencies.explain.intro"),
                AutoSize = false,
                Location = new Point(16, 42),
                Size = new Size(428, 40),
            };

            var lblRclone = new Label
            {
                Text = needRclone ? Lang.Get("dependencies.explain.rclone") : Lang.Get("dependencies.explain.rclone.already"),
                AutoSize = false,
                Location = new Point(16, 88),
                Size = new Size(428, 40),
            };

            var lblWinFsp = new Label
            {
                Text = needWinFsp ? Lang.Get("dependencies.explain.winfsp") : Lang.Get("dependencies.explain.winfsp.already"),
                AutoSize = false,
                Location = new Point(16, 132),
                Size = new Size(428, 40),
            };

            string footerKey = needRclone && needWinFsp ? "dependencies.explain.footer"
                : needRclone ? "dependencies.explain.footer.rcloneonly"
                : "dependencies.explain.footer.winfsponly";

            var lblFooter = new Label
            {
                Text = Lang.Get(footerKey),
                AutoSize = false,
                Location = new Point(16, 178),
                Size = new Size(428, 40),
            };

            _btnContinue.Text = Lang.Get("dependencies.explain.continue");
            _btnCancel.Text = Lang.Get("common.cancel");
            _btnContinue.Location = new Point(250, 222);
            _btnCancel.Location = new Point(356, 222);

            Controls.Add(lblTitle);
            Controls.Add(lblIntro);
            Controls.Add(lblRclone);
            Controls.Add(lblWinFsp);
            Controls.Add(lblFooter);
            Controls.Add(_btnContinue);
            Controls.Add(_btnCancel);

            AcceptButton = null;
            CancelButton = _btnCancel;
        }
    }
}
