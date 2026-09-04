// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Finestra "Parametri avanzati". Non possiede i controlli dei valori: li
    /// riceve dal chiamante (MountEditForm) e li ospita temporaneamente, cosi'
    /// i valori restano gli stessi oggetti/istanze e non serve sincronizzare
    /// nulla fra le due finestre. Prima che il dialog venga distrutto, il
    /// chiamante deve richiamare DetachSharedControls() per riprendersi i
    /// controlli. Possiede invece la gestione delle preimpostazioni (Salva /
    /// Salva con nome / Elimina), che scrive direttamente in presets.json.
    /// </summary>
    public class MountAdvancedParamsForm : Form
    {
        private readonly Control[] _sharedControls;
        private readonly List<MountPreset> _presets;
        private readonly string _presetsJsonPath;
        private readonly ComboBox _cboPreset;
        private readonly ComboBox _cboVfsMode;
        private readonly TextBox _txtBufferSize;
        private readonly CheckBox _chkDirectIO;
        private readonly TextBox _txtVfsReadChunkSize;
        private readonly TextBox _txtVfsReadChunkSizeLimit;
        private readonly TextBox _txtVfsCacheMaxSize;
        private readonly TextBox _txtVfsCacheMaxAge;

        private readonly Button _btnSave = new Button { Width = 90 };
        private readonly Button _btnSaveAs = new Button { Width = 130 };
        private readonly Button _btnDelete = new Button { Width = 90 };
        private readonly Button _btnOk = new Button { DialogResult = DialogResult.OK, Width = 90 };
        private readonly Button _btnCancel = new Button { DialogResult = DialogResult.Cancel, Width = 90 };

        public MountAdvancedParamsForm(
            ComboBox cboPreset, ComboBox cboVfsMode, TextBox txtBufferSize, CheckBox chkDirectIO,
            TextBox txtVfsReadChunkSize, TextBox txtVfsReadChunkSizeLimit,
            TextBox txtVfsCacheMaxSize, TextBox txtVfsCacheMaxAge, TextBox txtExtraArgs,
            List<MountPreset> presets, string presetsJsonPath)
        {
            AppIcon.Apply(this);
            _cboPreset = cboPreset;
            _cboVfsMode = cboVfsMode;
            _txtBufferSize = txtBufferSize;
            _chkDirectIO = chkDirectIO;
            _txtVfsReadChunkSize = txtVfsReadChunkSize;
            _txtVfsReadChunkSizeLimit = txtVfsReadChunkSizeLimit;
            _txtVfsCacheMaxSize = txtVfsCacheMaxSize;
            _txtVfsCacheMaxAge = txtVfsCacheMaxAge;
            _presets = presets;
            _presetsJsonPath = presetsJsonPath;

            _sharedControls = new Control[]
            {
                cboPreset, cboVfsMode, txtBufferSize, chkDirectIO, txtVfsReadChunkSize,
                txtVfsReadChunkSizeLimit, txtVfsCacheMaxSize, txtVfsCacheMaxAge, txtExtraArgs
            };

            Text = Lang.Get("advparams.title");
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            AutoScroll = true;
            MinimumSize = new Size(560, 420);
            ClientSize = new Size(620, 460);

            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                AutoSize = true,
                Width = 580,
                Location = new Point(12, 12),
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var presetRow = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
            presetRow.Controls.Add(cboPreset);
            AddRow(layout, Lang.Get("advparams.field.preset"), presetRow);

            AddRow(layout, Lang.Get("advparams.field.vfsmode"), cboVfsMode);
            AddRow(layout, Lang.Get("advparams.field.buffersize"), txtBufferSize);
            AddFullWidthRow(layout, chkDirectIO);
            AddRow(layout, Lang.Get("advparams.field.chunksize"), txtVfsReadChunkSize);
            AddRow(layout, Lang.Get("advparams.field.chunksizelimit"), txtVfsReadChunkSizeLimit);
            AddRow(layout, Lang.Get("advparams.field.cachemaxsize"), txtVfsCacheMaxSize);
            AddRow(layout, Lang.Get("advparams.field.cachemaxage"), txtVfsCacheMaxAge);
            AddRow(layout, Lang.Get("advparams.field.extraargs"), txtExtraArgs);
            Controls.Add(layout);

            // TableLayoutPanel a colonne: 3 pulsanti a sinistra, una colonna elastica
            // di riempimento, 2 pulsanti a destra. Ogni cella e' AutoSize sulla
            // dimensione naturale del pulsante stesso (che ha gia' una Width fissa
            // impostata sopra): nessun pannello AutoSize annidato dentro una colonna
            // AutoSize, che e' quanto aveva causato i pulsanti spariti/fuori bordo nei
            // due tentativi precedenti.
            var buttonRow = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(12, 10, 12, 10),
            };
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // spaziatore elastico
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buttonRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _btnSave.Text = Lang.Get("advparams.button.save");
            _btnSaveAs.Text = Lang.Get("advparams.button.saveas");
            _btnDelete.Text = Lang.Get("advparams.button.delete");
            _btnOk.Text = Lang.Get("common.ok");
            _btnCancel.Text = Lang.Get("common.cancel");

            _btnSave.Margin = new Padding(0, 3, 8, 3);
            _btnSaveAs.Margin = new Padding(0, 3, 8, 3);
            _btnDelete.Margin = new Padding(0, 3, 0, 3);
            _btnCancel.Margin = new Padding(0, 3, 8, 3);
            _btnOk.Margin = new Padding(0, 3, 0, 3);

            buttonRow.Controls.Add(_btnSave, 0, 0);
            buttonRow.Controls.Add(_btnSaveAs, 1, 0);
            buttonRow.Controls.Add(_btnDelete, 2, 0);
            buttonRow.Controls.Add(_btnCancel, 4, 0);
            buttonRow.Controls.Add(_btnOk, 5, 0);
            Controls.Add(buttonRow);

            _btnSave.Click += (s, e) => SaveCurrentPreset();
            _btnSaveAs.Click += (s, e) => SaveAsNewPreset();
            _btnDelete.Click += (s, e) => DeleteCurrentPreset();

            AcceptButton = null;
            CancelButton = _btnCancel;
        }

        /// <summary>
        /// Toglie i controlli condivisi da questo dialog PRIMA che venga distrutto
        /// (fine del blocco "using" nel chiamante): Dispose() altrimenti li
        /// distruggerebbe insieme al dialog, anche se appartengono al form
        /// principale (MountEditForm).
        /// </summary>
        public void DetachSharedControls()
        {
            foreach (var c in _sharedControls)
            {
                if (c.Parent != null) c.Parent.Controls.Remove(c);
            }
        }

        // ---------------------------------------------------------------
        // Gestione preimpostazioni
        // ---------------------------------------------------------------

        private void SaveCurrentPreset()
        {
            int idx = _cboPreset.SelectedIndex;
            if (idx < 0 || idx >= _presets.Count) return;

            var preset = _presets[idx];
            preset.VfsCacheMode = (string)_cboVfsMode.SelectedItem;
            preset.BufferSize = _txtBufferSize.Text.Trim();
            preset.DirectIO = _chkDirectIO.Checked;
            preset.VfsReadChunkSize = _txtVfsReadChunkSize.Text.Trim();
            preset.VfsReadChunkSizeLimit = _txtVfsReadChunkSizeLimit.Text.Trim();
            preset.VfsCacheMaxSize = _txtVfsCacheMaxSize.Text.Trim();
            preset.VfsCacheMaxAge = _txtVfsCacheMaxAge.Text.Trim();

            PresetStore.Save(_presetsJsonPath, _presets);
            MessageBox.Show(this, Lang.Get("advparams.saved", preset.Name), Lang.Get("advparams.presets.title"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveAsNewPreset()
        {
            using (var dlg = new TextPromptForm(Lang.Get("advparams.saveas.title"), Lang.Get("advparams.saveas.message"), ""))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string name = dlg.Value;

                foreach (var p in _presets)
                {
                    if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(this, Lang.Get("advparams.duplicatename"), Lang.Get("advparams.duplicatename.title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                var preset = new MountPreset
                {
                    Name = name,
                    Editable = false,
                    VfsCacheMode = (string)_cboVfsMode.SelectedItem,
                    BufferSize = _txtBufferSize.Text.Trim(),
                    DirectIO = _chkDirectIO.Checked,
                    VfsReadChunkSize = _txtVfsReadChunkSize.Text.Trim(),
                    VfsReadChunkSizeLimit = _txtVfsReadChunkSizeLimit.Text.Trim(),
                    VfsCacheMaxSize = _txtVfsCacheMaxSize.Text.Trim(),
                    VfsCacheMaxAge = _txtVfsCacheMaxAge.Text.Trim(),
                };
                _presets.Add(preset);
                PresetStore.Save(_presetsJsonPath, _presets);

                _cboPreset.Items.Add(preset.Name);
                _cboPreset.SelectedIndex = _cboPreset.Items.Count - 1; // fa scattare RefreshPresetFields in MountEditForm
            }
        }

        private void DeleteCurrentPreset()
        {
            int idx = _cboPreset.SelectedIndex;
            if (idx < 0 || idx >= _presets.Count) return;

            if (_presets.Count <= 1)
            {
                MessageBox.Show(this, Lang.Get("advparams.lastone"), Lang.Get("advparams.presets.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var preset = _presets[idx];
            var confirm = MessageBox.Show(this,
                Lang.Get("advparams.delete.confirm", preset.Name),
                Lang.Get("advparams.delete.confirm.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            _presets.RemoveAt(idx);
            PresetStore.Save(_presetsJsonPath, _presets);

            _cboPreset.Items.RemoveAt(idx);
            _cboPreset.SelectedIndex = 0; // fa scattare RefreshPresetFields in MountEditForm
        }

        private static void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            int row = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 6, 3, 3) }, 0, row);
            control.Margin = new Padding(3);
            layout.Controls.Add(control, 1, row);
        }

        /// <summary>Aggiunge un controllo su una riga propria, a piena larghezza (usato per il checkbox Direct I/O).</summary>
        private static void AddFullWidthRow(TableLayoutPanel layout, Control control)
        {
            int row = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Margin = new Padding(3, 6, 3, 3);
            layout.Controls.Add(control, 0, row);
            layout.SetColumnSpan(control, 2);
        }
    }
}
