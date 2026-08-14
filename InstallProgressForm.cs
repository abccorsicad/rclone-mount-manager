// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    public class InstallProgressForm : Form
    {
        private readonly Label _lblStatus = new Label
        {
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(12, 16),
            Size = new Size(356, 34),
        };
        private readonly ProgressBar _progress = new ProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Location = new Point(12, 56),
            Size = new Size(356, 20),
        };

        public InstallProgressForm()
        {
            AppIcon.Apply(this);
            Text = Lang.Get("dependencies.progress.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(380, 96);

            _lblStatus.Text = Lang.Get("dependencies.progress.starting");
            Controls.Add(_lblStatus);
            Controls.Add(_progress);
        }

        /// <summary>Aggiorna il testo di stato; puo' essere chiamato da un thread in background.</summary>
        public void Report(string status)
        {
            if (InvokeRequired) { Invoke(new Action<string>(Report), status); return; }
            _lblStatus.Text = status;
        }
    }
}
