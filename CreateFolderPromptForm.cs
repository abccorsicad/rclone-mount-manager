// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    public enum CreateFolderChoice { Cancel, Create, Ignore }

    /// <summary>
    /// MessageBox standard non permette pulsanti con testo personalizzato:
    /// serve una finestra a parte per offrire esattamente Annulla/Crea/Ignora.
    /// </summary>
    public class CreateFolderPromptForm : Form
    {
        public CreateFolderChoice Choice { get; private set; }

        public CreateFolderPromptForm(string message)
        {
            AppIcon.Apply(this);
            Choice = CreateFolderChoice.Cancel;

            Text = Lang.Get("mount.createfolder.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(420, 140);

            var lbl = new Label
            {
                Text = message,
                AutoSize = false,
                Location = new Point(16, 16),
                Size = new Size(388, 60),
            };

            var btnCancel = new Button { Text = Lang.Get("common.cancel"), Width = 100, Location = new Point(16, 92) };
            var btnIgnore = new Button { Text = Lang.Get("mount.createfolder.ignore"), Width = 100, Location = new Point(200, 92) };
            var btnCreate = new Button { Text = Lang.Get("mount.createfolder.create"), Width = 100, Location = new Point(306, 92) };

            btnCancel.Click += (s, e) => { Choice = CreateFolderChoice.Cancel; DialogResult = DialogResult.Cancel; Close(); };
            btnIgnore.Click += (s, e) => { Choice = CreateFolderChoice.Ignore; DialogResult = DialogResult.OK; Close(); };
            btnCreate.Click += (s, e) => { Choice = CreateFolderChoice.Create; DialogResult = DialogResult.OK; Close(); };

            Controls.Add(lbl);
            Controls.Add(btnCancel);
            Controls.Add(btnIgnore);
            Controls.Add(btnCreate);

            AcceptButton = btnCreate;
            CancelButton = btnCancel;
        }
    }
}
