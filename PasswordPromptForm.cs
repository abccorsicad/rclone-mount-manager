// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Finestra minimale per chiedere una password. Con requireConfirmation=true
    /// (usata in export) chiede la password due volte e verifica che coincidano.
    /// </summary>
    public class PasswordPromptForm : Form
    {
        private readonly TextBox _txtPassword = new TextBox { UseSystemPasswordChar = true, Width = 200 };
        private readonly TextBox _txtConfirm = new TextBox { UseSystemPasswordChar = true, Width = 200 };
        private readonly bool _requireConfirmation;
        private readonly Button _btnOk = new Button { Width = 90 };
        private readonly Button _btnCancel = new Button { Width = 90, DialogResult = DialogResult.Cancel };

        public string Password { get; private set; }

        public PasswordPromptForm(string title, string message, bool requireConfirmation)
        {
            AppIcon.Apply(this);
            _requireConfirmation = requireConfirmation;

            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(380, requireConfirmation ? 190 : 150);

            var lblMsg = new Label { Text = message, AutoSize = false, Location = new Point(12, 12), Size = new Size(356, 44) };
            Controls.Add(lblMsg);

            var lblPwd = new Label { Text = Lang.Get("passwordprompt.password"), AutoSize = true, Location = new Point(12, 64) };
            _txtPassword.Location = new Point(120, 61);
            Controls.Add(lblPwd);
            Controls.Add(_txtPassword);

            int buttonY = 100;
            if (requireConfirmation)
            {
                var lblConfirm = new Label { Text = Lang.Get("passwordprompt.confirm"), AutoSize = true, Location = new Point(12, 94) };
                _txtConfirm.Location = new Point(120, 91);
                Controls.Add(lblConfirm);
                Controls.Add(_txtConfirm);
                buttonY = 134;
            }

            _btnOk.Text = Lang.Get("common.ok");
            _btnCancel.Text = Lang.Get("common.cancel");
            _btnOk.Location = new Point(180, buttonY);
            _btnCancel.Location = new Point(278, buttonY);
            _btnOk.Click += (s, e) => TryAccept();
            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);

            AcceptButton = _btnOk;
            CancelButton = _btnCancel;
        }

        private void TryAccept()
        {
            if (string.IsNullOrEmpty(_txtPassword.Text))
            {
                MessageBox.Show(this, Lang.Get("passwordprompt.error.empty"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_requireConfirmation && _txtPassword.Text != _txtConfirm.Text)
            {
                MessageBox.Show(this, Lang.Get("passwordprompt.error.mismatch"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Password = _txtPassword.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
