// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// MessageBox standard non permette pulsanti con testo personalizzato
    /// ("Smonta"/"Annulla" invece di "Sì"/"No"): serve una finestra a parte.
    /// </summary>
    public class PendingTransfersConfirmForm : Form
    {
        public PendingTransfersConfirmForm(string message)
        {
            AppIcon.Apply(this);
            Text = Lang.Get("mainform.unmount.pendingconfirm.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(400, 130);

            var lbl = new Label
            {
                Text = message,
                AutoSize = false,
                Location = new Point(16, 16),
                Size = new Size(368, 60),
            };

            var btnCancel = new Button { Text = Lang.Get("common.cancel"), Width = 100, Location = new Point(186, 86) };
            var btnUnmount = new Button { Text = Lang.Get("mainform.button.unmount"), Width = 100, Location = new Point(292, 86), DialogResult = DialogResult.OK };

            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(lbl);
            Controls.Add(btnCancel);
            Controls.Add(btnUnmount);

            AcceptButton = null; // evita che Invio smonti per errore
            CancelButton = btnCancel;
        }
    }
}
