// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>Finestra minimale per chiedere una singola riga di testo.</summary>
    public class TextPromptForm : Form
    {
        private readonly TextBox _txtValue = new TextBox { Width = 260 };
        private readonly Button _btnOk = new Button { Width = 90 };
        private readonly Button _btnCancel = new Button { Width = 90, DialogResult = DialogResult.Cancel };

        public string Value { get; private set; }

        public TextPromptForm(string title, string message, string initialValue)
        {
            AppIcon.Apply(this);
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(360, 120);

            var lbl = new Label { Text = message, AutoSize = true, Location = new Point(12, 14) };
            _txtValue.Location = new Point(12, 38);
            _txtValue.Text = initialValue ?? "";

            _btnOk.Text = Lang.Get("common.ok");
            _btnCancel.Text = Lang.Get("common.cancel");
            _btnOk.Location = new Point(178, 74);
            _btnCancel.Location = new Point(276, 74);
            _btnOk.Click += (s, e) => TryAccept();

            Controls.Add(lbl);
            Controls.Add(_txtValue);
            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);

            AcceptButton = _btnOk;
            CancelButton = _btnCancel;
        }

        private void TryAccept()
        {
            if (string.IsNullOrWhiteSpace(_txtValue.Text))
            {
                MessageBox.Show(this, Lang.Get("textprompt.error.empty"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Value = _txtValue.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
