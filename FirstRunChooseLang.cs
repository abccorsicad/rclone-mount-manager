// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Scelta della lingua al primissimo avvio, mostrata subito dopo il
    /// disclaimer. Sempre in inglese fisso (nessuna lingua e' ancora stata
    /// scelta a questo punto, quindi Lang.Get non si puo' usare): l'elenco
    /// delle lingue disponibili si legge direttamente dai file lang-*.json
    /// presenti (LanguageFiles.Discover), ciascuna mostrata col proprio nome
    /// nella lingua stessa (es. "Italiano", "Français", "العربية"), senza che
    /// il codice debba conoscerle in anticipo.
    /// </summary>
    public class FirstRunChooseLang : Form
    {
        private readonly ListBox _list = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
        private readonly Button _btnOk = new Button { Text = "OK", Width = 90 };

        /// <summary>Valorizzato solo se si conferma con OK: il codice del file
        /// lang-&lt;codice&gt;.json scelto (es. "it", "en", "fr"...).</summary>
        public string ChosenLanguageCode { get; private set; }

        public FirstRunChooseLang(string appDir)
        {
            AppIcon.Apply(this);
            Text = "Choose your language";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(360, 320);
            MinimumSize = new Size(300, 260);

            var lblHint = new Label
            {
                Text = "Select the language you want to use:",
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(12, 12, 12, 6),
            };

            var listWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 12) };
            // Niente DisplayMember: LanguageInfo.DisplayName e' un campo, non una
            // proprieta' (ListBox.DisplayMember lo ignorerebbe in silenzio); la
            // ListBox mostra ogni voce tramite LanguageInfo.ToString(), gia'
            // pensato apposta per questo (vedi LanguageFiles.cs).
            foreach (var lang in LanguageFiles.Discover(appDir))
                _list.Items.Add(lang);
            if (_list.Items.Count > 0) _list.SelectedIndex = 0;
            _list.DoubleClick += (s, e) => TryAccept();
            listWrapper.Controls.Add(_list);

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                Height = 46,
            };
            var btnCancel = new Button { Text = "Exit", Width = 90, DialogResult = DialogResult.Cancel };
            _btnOk.Click += (s, e) => TryAccept();
            bottomPanel.Controls.Add(_btnOk); // primo aggiunto = piu' a destra (RightToLeft), vedi FirstRunDisclaimer
            bottomPanel.Controls.Add(btnCancel);

            Controls.Add(listWrapper);
            Controls.Add(lblHint);
            Controls.Add(bottomPanel);

            AcceptButton = _btnOk;
            CancelButton = btnCancel;
        }

        private void TryAccept()
        {
            var selected = _list.SelectedItem as LanguageInfo;
            if (selected == null) return;
            ChosenLanguageCode = selected.Code;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
