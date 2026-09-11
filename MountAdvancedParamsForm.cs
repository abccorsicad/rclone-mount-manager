// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Editor avanzato dei parametri di un mount: una tabella libera
    /// parametro/valore, senza alcuno schema fisso di campi (lo stesso modello
    /// a elenco libero di opzioni usato da MountPreset in PresetStore.cs). Ogni
    /// riga ha un pulsante "-" per eliminarla; un pulsante "+" sotto la tabella
    /// ne aggiunge una vuota. "Salva come nuova" scrive il set corrente
    /// direttamente in presets.json con un nome scelto dall'utente, cosi'
    /// diventa un preset riutilizzabile per qualunque mount.
    /// </summary>
    public class MountAdvancedParamsForm : Form
    {
        private const string DeleteColumnName = "DeleteButton";

        private readonly List<MountPreset> _presets;
        private readonly string _presetsJsonPath;

        private readonly DataGridView _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        };
        private readonly Button _btnAddRow = new Button { Width = 40, Text = "+" };
        private readonly Button _btnSaveAsNew = new Button { Width = 150 };
        private readonly Button _btnOk = new Button { Width = 90, DialogResult = DialogResult.OK };
        private readonly Button _btnCancel = new Button { Width = 90, DialogResult = DialogResult.Cancel };

        /// <summary>Le opzioni risultanti dalla tabella, valorizzate solo se DialogResult == OK.</summary>
        public List<string> ResultOptions { get; private set; }

        /// <summary>Valorizzato SOLO se si e' usato "Salva come nuova": il nome con cui il
        /// preset e' stato appena aggiunto a presets.json. Null se si e' premuto solo OK.</summary>
        public string SavedAsPresetName { get; private set; }

        public MountAdvancedParamsForm(List<string> currentOptions, List<MountPreset> presets, string presetsJsonPath)
        {
            AppIcon.Apply(this);
            _presets = presets;
            _presetsJsonPath = presetsJsonPath;

            Text = Lang.Get("advparams.title");
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(420, 320);
            ClientSize = new Size(480, 420);
            Font = new Font("Segoe UI", 9f);

            BuildGrid();
            BuildLayout();
            WireEvents();
            PopulateGrid(currentOptions);
        }

        private void BuildGrid()
        {
            _grid.Columns.Add("Parameter", Lang.Get("advparams.grid.parameter"));
            _grid.Columns.Add("Value", Lang.Get("advparams.grid.value"));

            var deleteCol = new DataGridViewButtonColumn
            {
                Name = DeleteColumnName,
                HeaderText = "",
                Text = "−",
                UseColumnTextForButtonValue = true,
                Width = 36,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            };
            _grid.Columns.Add(deleteCol);

            _grid.Columns["Parameter"].FillWeight = 55;
            _grid.Columns["Value"].FillWeight = 45;
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10),
            };
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            root.Controls.Add(_grid, 0, 0);

            var addRowPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 6, 0, 6),
            };
            addRowPanel.Controls.Add(_btnAddRow);
            root.Controls.Add(addRowPanel, 0, 1);

            // Posizionamento esplicito (non affidato ad AutoSize/FlowLayoutPanel
            // annidati, che si sono gia' rivelati inaffidabili altrove in questo
            // programma): tutti e tre i pulsanti sulla stessa riga, "Salva come
            // nuova" a sinistra, OK piu' a destra di tutti, Annulla subito alla
            // sua sinistra. Ricalcolato ad ogni ridimensionamento del pannello.
            var bottomPanel = new Panel { Dock = DockStyle.Fill, Height = 40 };

            _btnSaveAsNew.Text = Lang.Get("advparams.button.saveas");
            _btnOk.Text = Lang.Get("common.ok");
            _btnCancel.Text = Lang.Get("common.cancel");

            _btnSaveAsNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            bottomPanel.Controls.Add(_btnSaveAsNew);
            bottomPanel.Controls.Add(_btnOk);
            bottomPanel.Controls.Add(_btnCancel);

            Action positionBottomButtons = () =>
            {
                int y = bottomPanel.ClientSize.Height - _btnOk.Height - 4;
                _btnSaveAsNew.Location = new Point(0, y);
                _btnOk.Location = new Point(bottomPanel.ClientSize.Width - _btnOk.Width, y);
                _btnCancel.Location = new Point(_btnOk.Left - _btnCancel.Width - 8, y);
            };
            bottomPanel.SizeChanged += (s, e) => positionBottomButtons();
            Shown += (s, e) => positionBottomButtons();

            root.Controls.Add(bottomPanel, 0, 2);

            Controls.Add(root);
            AcceptButton = null;
            CancelButton = _btnCancel;
        }

        private void WireEvents()
        {
            _btnAddRow.Click += (s, e) => _grid.Rows.Add("", "");
            _grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (_grid.Columns[e.ColumnIndex].Name == DeleteColumnName)
                    _grid.Rows.RemoveAt(e.RowIndex);
            };
            _btnOk.Click += (s, e) => TryAccept();
            _btnSaveAsNew.Click += (s, e) => SaveAsNewPreset();
        }

        /// <summary>Scompone ogni opzione ("--flag valore" o solo "--flag") in due colonne.</summary>
        private void PopulateGrid(List<string> options)
        {
            _grid.Rows.Clear();
            if (options == null) return;

            foreach (var opt in options)
            {
                if (string.IsNullOrWhiteSpace(opt)) continue;
                string trimmed = opt.Trim();
                int spaceIdx = trimmed.IndexOf(' ');
                string parameter = spaceIdx >= 0 ? trimmed.Substring(0, spaceIdx) : trimmed;
                string value = spaceIdx >= 0 ? trimmed.Substring(spaceIdx + 1).Trim() : "";
                _grid.Rows.Add(parameter, value);
            }
        }

        /// <summary>Ricompone l'elenco di opzioni dalla tabella, ignorando le righe senza
        /// nome del parametro (vuote o lasciate a meta').</summary>
        private List<string> BuildOptionsFromGrid()
        {
            var result = new List<string>();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                string parameter = Convert.ToString(row.Cells["Parameter"].Value ?? "").Trim();
                string value = Convert.ToString(row.Cells["Value"].Value ?? "").Trim();
                if (string.IsNullOrEmpty(parameter)) continue;
                result.Add(string.IsNullOrEmpty(value) ? parameter : parameter + " " + value);
            }
            return result;
        }

        private void TryAccept()
        {
            _grid.EndEdit(); // porta a termine l'editing in corso su una cella prima di leggere i valori
            ResultOptions = BuildOptionsFromGrid();
            SavedAsPresetName = null;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SaveAsNewPreset()
        {
            _grid.EndEdit();
            var options = BuildOptionsFromGrid();

            using (var dlg = new TextPromptForm(Lang.Get("advparams.saveas.title"), Lang.Get("advparams.saveas.message"), ""))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string name = dlg.Value;

                if (name.Equals(MountEditForm.PersonalizedSentinelName, StringComparison.OrdinalIgnoreCase) ||
                    _presets.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show(this, Lang.Get("advparams.duplicatename"), Lang.Get("advparams.duplicatename.title"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var preset = new MountPreset
                {
                    Name = name,
                    Options = options,
                    Notes = "",
                };
                _presets.Add(preset);
                PresetStore.Save(_presetsJsonPath, _presets);

                ResultOptions = options;
                SavedAsPresetName = name;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
