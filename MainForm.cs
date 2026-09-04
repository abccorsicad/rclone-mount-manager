// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace RcloneMountManager
{
    public class MainForm : Form
    {
        private readonly Settings _settings;
        private readonly bool _isAutoStart;
        private readonly ListView _list = new ListView
        {
            View = View.Details,
            FullRowSelect = true,
            Dock = DockStyle.Fill,
            MultiSelect = false,
        };

        // Processi rclone mount rilevati REALMENTE in esecuzione (via WMI), rilevati
        // ad ogni aggiornamento dell'elenco: cosi' lo stato riflette la realta' anche
        // per mount avviati da un'istanza precedente del programma o da uno script.
        private readonly Dictionary<string, int> _runningProcesses =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private const int MountTimeoutSeconds = 20;

        private List<MountViewModel> _current = new List<MountViewModel>();

        private readonly Button _btnMount = new Button();
        private readonly Button _btnUnmount = new Button();
        private readonly Button _btnEdit = new Button();
        private readonly Button _btnDelete = new Button();
        private readonly Button _btnNew = new Button();
        private readonly Button _btnOpenPath = new Button();
        private readonly Button _btnRcloneGui = new Button();
        private readonly Button _btnUnmountAll = new Button();

        public MainForm(Settings settings, bool isAutoStart)
        {
            _isAutoStart = isAutoStart;
            AppIcon.Apply(this);
            _settings = settings;
            RcloneConfig.ConfigPath = _settings.ResolvedRcloneConfigPath();

            Text = Lang.Get("mainform.title");
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 490);
            Font = new Font("Segoe UI", 9f);

            BuildList();
            BuildMenu();
            BuildButtons();

            Load += (s, e) =>
            {
                OfferConfigBootstrap();
                CheckDependenciesAtStartup();
                RefreshList();
                // Auto-riparazione: se il programma era stato registrato per l'avvio
                // automatico con una versione precedente (voce di registro senza
                // l'argomento --autostart), la riallinea al formato corrente, senza
                // aspettare che l'utente modifichi un mount per la prima volta.
                UpdateAutoStartRegistration();
                // Il montaggio automatico scatta SOLO se e' stato Windows a lanciare il
                // programma al login (vedi Program.cs/AutoStartManager), mai quando si
                // apre semplicemente il programma a mano.
                if (_isAutoStart) AutoMountFlaggedEntries();
            };
            _list.SelectedIndexChanged += (s, e) => UpdateButtonState();
            _list.ColumnClick += (s, e) => SortByColumn(e.Column);
            _list.DoubleClick += (s, e) => { if (_btnMount.Enabled) MountSelected(); };
        }

        // ---------------------------------------------------------------
        // Layout
        // ---------------------------------------------------------------

        private void BuildMenu()
        {
            var menu = new MenuStrip();
            var mFile = new ToolStripMenuItem(Lang.Get("mainform.menu.file"));
            var mImport = new ToolStripMenuItem(Lang.Get("mainform.menu.import"));
            var mExport = new ToolStripMenuItem(Lang.Get("mainform.menu.export"));
            var mSettings = new ToolStripMenuItem(Lang.Get("mainform.menu.rclonepath"));
            var mDependencies = new ToolStripMenuItem(Lang.Get("mainform.menu.dependencies"));
            var mExit = new ToolStripMenuItem(Lang.Get("mainform.menu.exit"));
            var mAbout = new ToolStripMenuItem(Lang.Get("mainform.menu.about"));
            var mLanguage = new ToolStripMenuItem(Lang.Get("mainform.menu.language"));
            BuildLanguageMenu(mLanguage);
            var mView = new ToolStripMenuItem(Lang.Get("mainform.menu.view"));
            BuildColumnsMenu(mView);

            mImport.Click += (s, e) => ImportConfig();
            mExport.Click += (s, e) => ExportConfig();
            mSettings.Click += (s, e) => ChangeRclonePath();
            mDependencies.Click += (s, e) => CheckDependencies(true);
            mExit.Click += (s, e) => Close();
            mAbout.Click += (s, e) => { using (var dlg = new AboutForm()) dlg.ShowDialog(this); };

            mFile.DropDownItems.Add(mImport);
            mFile.DropDownItems.Add(mExport);
            mFile.DropDownItems.Add(new ToolStripSeparator());
            mFile.DropDownItems.Add(mSettings);
            mFile.DropDownItems.Add(mDependencies);
            mFile.DropDownItems.Add(new ToolStripSeparator());
            mFile.DropDownItems.Add(mExit);

            menu.Items.Add(mFile);
            menu.Items.Add(mView);
            menu.Items.Add(mLanguage);
            menu.Items.Add(mAbout);
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        /// <summary>
        /// Menu "Visualizza > Colonne": una voce con segno di spunta per ogni
        /// colonna dell'elenco, per mostrarla/nasconderla. La colonna viene
        /// "nascosta" impostandone la larghezza a 0 (WinForms ListView non ha
        /// un vero concetto di colonna nascosta) e ripristinata alla larghezza
        /// originale quando la si riseleziona.
        /// </summary>
        private void BuildColumnsMenu(ToolStripMenuItem mView)
        {
            var mColumns = new ToolStripMenuItem(Lang.Get("mainform.menu.columns"));
            foreach (var col in _columns)
            {
                var item = new ToolStripMenuItem(col.Header.Text) { CheckOnClick = true, Checked = col.Visible };
                var captured = col; // cattura locale per la closure
                item.Click += (s, e) => ToggleColumn(captured, item.Checked);
                mColumns.DropDownItems.Add(item);
            }
            mView.DropDownItems.Add(mColumns);
        }

        private void ToggleColumn(ColumnInfo col, bool visible)
        {
            col.Visible = visible;
            col.Header.Width = visible ? col.DefaultWidth : 0;
        }

        /// <summary>
        /// Elenca i file lang-*.json trovati nella cartella del programma come
        /// voci del menu Lingua, con quella attiva selezionata (spunta). Alla
        /// scelta di una lingua diversa, il programma si riavvia per applicarla.
        /// </summary>
        private void BuildLanguageMenu(ToolStripMenuItem mLanguage)
        {
            var languages = LanguageFiles.Discover(AppDomain.CurrentDomain.BaseDirectory);
            foreach (var lang in languages)
            {
                var item = new ToolStripMenuItem(lang.DisplayName) { Checked = lang.Code == _settings.LanguageCode };
                string code = lang.Code; // cattura locale per la closure
                item.Click += (s, e) => SwitchLanguage(code);
                mLanguage.DropDownItems.Add(item);
            }
        }

        private void SwitchLanguage(string code)
        {
            if (code == _settings.LanguageCode) return;

            _settings.LanguageCode = code;
            _settings.Save();

            MessageBox.Show(this, Lang.Get("language.restart.message"), Lang.Get("language.restart.title"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Process.Start(new ProcessStartInfo { FileName = Application.ExecutablePath, UseShellExecute = true });
            Application.Exit();
        }

        /// <summary>Tiene traccia della larghezza "vera" di ogni colonna, per poterla
        /// nascondere (Width=0) e poi ripristinare esattamente com'era.</summary>
        private class ColumnInfo
        {
            public ColumnHeader Header;
            public int DefaultWidth;
            public bool Visible;
        }
        private readonly List<ColumnInfo> _columns = new List<ColumnInfo>();

        private void BuildList()
        {
            AddColumn(Lang.Get("mainform.column.name"), 180, true);
            AddColumn(Lang.Get("mainform.column.remote"), 130, true);
            AddColumn(Lang.Get("mainform.column.type"), 90, true);
            AddColumn(Lang.Get("mainform.column.mountpoint"), 150, true);
            AddColumn(Lang.Get("mainform.column.status"), 90, false); // "Ultima azione": nascosta di default
            AddColumn(Lang.Get("mainform.column.running"), 100, true);

            var listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 34, 10, 10) };
            listPanel.Controls.Add(_list);
            Controls.Add(listPanel);
            listPanel.BringToFront();
        }

        private void AddColumn(string text, int defaultWidth, bool visible)
        {
            var header = new ColumnHeader { Text = text, Width = visible ? defaultWidth : 0 };
            _list.Columns.Add(header);
            _columns.Add(new ColumnInfo { Header = header, DefaultWidth = defaultWidth, Visible = visible });
        }

        private void BuildButtons()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 96,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
            };

            _btnNew.Text = Lang.Get("mainform.button.new");
            _btnMount.Text = Lang.Get("mainform.button.mount");
            _btnUnmount.Text = Lang.Get("mainform.button.unmount");
            _btnEdit.Text = Lang.Get("mainform.button.edit");
            _btnDelete.Text = Lang.Get("mainform.button.delete");
            _btnOpenPath.Text = Lang.Get("mainform.button.openpath");
            _btnRcloneGui.Text = Lang.Get("mainform.button.rclonegui");
            _btnUnmountAll.Text = Lang.Get("mainform.button.unmountall");

            // Gruppo 1: riga 1 = Nuovo / Config. Browser — riga 2 = Modifica / Elimina
            var group1 = BuildButtonGroup(_btnNew, _btnRcloneGui, _btnEdit, _btnDelete);
            // Gruppo 2: riga 1 = Monta / Smonta — riga 2 = Apri percorso / Smonta tutto
            var group2 = BuildButtonGroup(_btnMount, _btnUnmount, _btnOpenPath, _btnUnmountAll);
            group2.Margin = new Padding(24, 0, 0, 0);

            panel.Controls.Add(group1);
            panel.Controls.Add(group2);

            _btnNew.Click += (s, e) => CreateNew();
            _btnMount.Click += (s, e) => MountSelected();
            _btnUnmount.Click += (s, e) => UnmountSelected();
            _btnEdit.Click += (s, e) => EditSelected();
            _btnDelete.Click += (s, e) => DeleteSelected();
            _btnOpenPath.Click += (s, e) => OpenSelectedPath();
            _btnRcloneGui.Click += (s, e) => OpenRcloneGui();
            _btnUnmountAll.Click += (s, e) => UnmountAll();
            Controls.Add(panel);
        }

        /// <summary>Costruisce un gruppo 2x2 di pulsanti (usato per organizzare la barra pulsanti in blocchi logici).</summary>
        private static TableLayoutPanel BuildButtonGroup(Button topLeft, Button topRight, Button bottomLeft, Button bottomRight)
        {
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, AutoSize = true };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            foreach (var b in new[] { topLeft, topRight, bottomLeft, bottomRight })
            {
                b.Width = 110;
                b.Height = 26;
                b.Margin = new Padding(2);
            }
            table.Controls.Add(topLeft, 0, 0);
            table.Controls.Add(topRight, 1, 0);
            table.Controls.Add(bottomLeft, 0, 1);
            table.Controls.Add(bottomRight, 1, 1);
            return table;
        }

        /// <summary>
        /// Termina TUTTI i processi rclone.exe trovati sul sistema, a
        /// prescindere che siano associati o meno a un mount configurato in
        /// questo programma. Utile per "ripulire" in un colpo solo, anche
        /// mount avviati da fuori (script esterni, un'altra istanza...).
        /// </summary>
        private void UnmountAll()
        {
            List<RcloneProcessInfo> processes;
            try
            {
                string exeName = Path.GetFileName(_settings.RcloneExePath);
                processes = ProcessDetector.FindProcesses(string.IsNullOrEmpty(exeName) ? "rclone.exe" : exeName);
            }
            catch
            {
                processes = new List<RcloneProcessInfo>();
            }

            if (processes.Count == 0)
            {
                MessageBox.Show(this, Lang.Get("mainform.unmountall.none"), Lang.Get("mainform.button.unmountall"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FocusListDeferred();
                return;
            }

            var confirm = MessageBox.Show(this, Lang.Get("mainform.unmountall.confirm", processes.Count),
                Lang.Get("mainform.button.unmountall"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                FocusListDeferred();
                return;
            }

            foreach (var p in processes)
            {
                try
                {
                    var proc = Process.GetProcessById(p.Pid);
                    if (!proc.HasExited) proc.Kill();
                }
                catch
                {
                    // Il processo potrebbe essere gia' terminato da solo nel frattempo: va bene comunque.
                }
            }

            // Nessun mount puo' essere considerato ancora attivo dopo "Smonta tutto".
            string jsonPath = _settings.ResolvedMountsJsonPath();
            var entries = MountStore.LoadEntries(jsonPath);
            foreach (var e in entries) e.Active = false;
            MountStore.SaveEntries(jsonPath, entries);

            RefreshList();
        }

        /// <summary>
        /// Avvia "rclone gui" (l'interfaccia di configurazione integrata di
        /// rclone, nel browser) sul file di configurazione dedicato di questo
        /// programma, senza mostrare la finestra della console.
        /// </summary>
        private void OpenRcloneGui()
        {
            try
            {
                string args = "gui";
                if (!string.IsNullOrEmpty(RcloneConfig.ConfigPath))
                    args += " --config " + RcloneConfig.QuoteArg(RcloneConfig.ConfigPath);

                var psi = new ProcessStartInfo
                {
                    FileName = _settings.RcloneExePath,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.rclonegui.failed", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Caricamento elenco
        // ---------------------------------------------------------------

        private void RefreshList()
        {
            // Cattura la selezione corrente PRIMA di ricostruire l'elenco (gli
            // elementi vengono ricreati da zero, quindi la selezione andrebbe
            // altrimenti persa ad ogni Monta/Smonta/Modifica).
            var selected = SelectedModel;
            string previouslySelectedRemote = selected != null ? selected.RemoteName : null;

            try
            {
                _current = MountStore.GetAll(_settings.RcloneExePath, _settings.ResolvedMountsJsonPath());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.error.readremotes", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                _current = new List<MountViewModel>();
            }

            DetectRunningProcesses();

            _list.Items.Clear();
            ListViewItem itemToReselect = null;
            foreach (var m in _current)
            {
                bool running = _runningProcesses.ContainsKey(m.RemoteName);
                string stato = m.Entry == null ? Lang.Get("mainform.status.unconfigured")
                    : (m.Entry.Active ? Lang.Get("mainform.status.active") : Lang.Get("mainform.status.inactive"));
                if (!m.RemoteExists) stato = Lang.Get("mainform.status.remotemissing");

                string displayName = m.Entry != null ? m.Entry.DisplayName : m.RemoteName;
                string mountPoint = m.Entry != null ? m.Entry.MountPoint : "-";

                var item = new ListViewItem(new[]
                {
                    displayName,
                    m.RemoteName,
                    string.IsNullOrEmpty(m.RemoteType) ? "-" : m.RemoteType,
                    mountPoint,
                    stato,
                    running ? Lang.Get("common.yes") : Lang.Get("common.no"),
                });
                item.Tag = m;
                _list.Items.Add(item);

                if (previouslySelectedRemote != null &&
                    string.Equals(m.RemoteName, previouslySelectedRemote, StringComparison.OrdinalIgnoreCase))
                    itemToReselect = item;
            }

            if (_sortColumn >= 0) _list.Sort(); // riapplica l'ordinamento scelto dall'utente anche dopo un aggiornamento

            if (itemToReselect != null)
            {
                itemToReselect.Selected = true;
                itemToReselect.Focused = true;
                itemToReselect.EnsureVisible();
                FocusListDeferred();
            }

            UpdateButtonState();
        }

        /// <summary>
        /// Riporta il focus sull'elenco, rimandato al giro successivo del ciclo
        /// messaggi (BeginInvoke). Chiamare Focus() nello stesso istante in cui
        /// si chiude una finestra modale (es. dopo "Modifica"/"Nuovo") spesso non
        /// funziona sul vero .NET Framework: la finestra principale non ha
        /// ancora riottenuto l'attivazione. Rimandarlo risolve in entrambi i
        /// casi (con o senza dialogo di mezzo).
        /// </summary>
        private void FocusListDeferred()
        {
            BeginInvoke(new Action(() => { if (!IsDisposed) _list.Focus(); }));
        }

        /// <summary>
        /// Ricostruisce da zero l'elenco dei mount realmente in esecuzione,
        /// interrogando i processi rclone.exe di sistema (non solo quelli
        /// avviati da questa istanza del programma).
        /// </summary>
        private void DetectRunningProcesses()
        {
            _runningProcesses.Clear();
            List<RcloneProcessInfo> processes;
            try
            {
                string exeName = Path.GetFileName(_settings.RcloneExePath);
                processes = ProcessDetector.FindProcesses(string.IsNullOrEmpty(exeName) ? "rclone.exe" : exeName);
            }
            catch
            {
                processes = new List<RcloneProcessInfo>(); // WMI non disponibile: l'elenco restera' vuoto, non blocchiamo la GUI
            }

            foreach (var m in _current)
            {
                if (m.Entry == null) continue;
                int? pid = ProcessDetector.FindMatchingPid(processes, m.Entry);
                if (pid.HasValue) _runningProcesses[m.RemoteName] = pid.Value;
            }
        }

        /// <summary>Colonna e verso dell'ordinamento correnti (per l'inversione al clic ripetuto).</summary>
        private int _sortColumn = -1;
        private bool _sortAscending = true;

        /// <summary>Clic sull'intestazione: ordina per quella colonna, invertendo il verso se e' gia' quella attiva.</summary>
        private void SortByColumn(int column)
        {
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }

            _list.ListViewItemSorter = new ListViewTextComparer(_sortColumn, _sortAscending);
            _list.Sort();
        }

        /// <summary>Ordina le righe della ListView confrontando il testo visualizzato nella colonna indicata.</summary>
        private class ListViewTextComparer : IComparer
        {
            private readonly int _column;
            private readonly bool _ascending;

            public ListViewTextComparer(int column, bool ascending)
            {
                _column = column;
                _ascending = ascending;
            }

            public int Compare(object x, object y)
            {
                var itemX = (ListViewItem)x;
                var itemY = (ListViewItem)y;
                string textX = _column < itemX.SubItems.Count ? itemX.SubItems[_column].Text : "";
                string textY = _column < itemY.SubItems.Count ? itemY.SubItems[_column].Text : "";
                int result = string.Compare(textX, textY, StringComparison.CurrentCultureIgnoreCase);
                return _ascending ? result : -result;
            }
        }

        private MountViewModel SelectedModel
        {
            get { return _list.SelectedItems.Count == 0 ? null : (MountViewModel)_list.SelectedItems[0].Tag; }
        }

        private void UpdateButtonState()
        {
            var m = SelectedModel;
            bool running = m != null && _runningProcesses.ContainsKey(m.RemoteName);
            bool configured = m != null && m.Entry != null;

            _btnMount.Enabled = configured && !running;
            _btnUnmount.Enabled = configured && running;
            _btnEdit.Enabled = m != null && m.RemoteExists;
            _btnDelete.Enabled = configured;
            _btnOpenPath.Enabled = configured;
        }

        // ---------------------------------------------------------------
        // Azioni
        // ---------------------------------------------------------------

        private void CreateNew()
        {
            List<RcloneRemote> remotes;
            try { remotes = MountStore.GetRcloneRemotes(_settings.RcloneExePath); }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.error.readremotes", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var alreadyConfigured = new HashSet<string>(
                _current.Where(m => m.Entry != null).Select(m => m.RemoteName), StringComparer.OrdinalIgnoreCase);
            var available = remotes.Select(r => r.Name).Where(n => !alreadyConfigured.Contains(n));
            var presets = PresetStore.LoadOrCreateDefaults(_settings.ResolvedPresetsJsonPath());

            using (var dlg = new MountEditForm(null, available, _settings.RcloneExePath, presets, _settings.ResolvedPresetsJsonPath()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
                {
                    MountStore.Save(_settings.ResolvedMountsJsonPath(), dlg.Result);
                    UpdateAutoStartRegistration();
                    RefreshList();
                }
                else
                {
                    // Annullato: RefreshList() non viene chiamata, quindi il ritorno del
                    // focus all'elenco va richiesto esplicitamente qui.
                    FocusListDeferred();
                }
            }
        }

        private void EditSelected()
        {
            var m = SelectedModel;
            if (m == null) return;

            var presets = PresetStore.LoadOrCreateDefaults(_settings.ResolvedPresetsJsonPath());

            using (var dlg = new MountEditForm(m.Entry, new[] { m.RemoteName }, _settings.RcloneExePath, presets, _settings.ResolvedPresetsJsonPath()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
                {
                    MountStore.Save(_settings.ResolvedMountsJsonPath(), dlg.Result);
                    UpdateAutoStartRegistration();
                    RefreshList();
                }
                else
                {
                    FocusListDeferred();
                }
            }
        }

        private void DeleteSelected()
        {
            var m = SelectedModel;
            if (m == null || m.Entry == null) return;

            if (_runningProcesses.ContainsKey(m.RemoteName))
            {
                MessageBox.Show(this, Lang.Get("mainform.delete.mountactive"),
                    Lang.Get("mainform.delete.mountactive.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FocusListDeferred();
                return;
            }

            var confirm = MessageBox.Show(this,
                Lang.Get("mainform.delete.confirm", m.Entry.DisplayName ?? m.RemoteName),
                Lang.Get("mainform.delete.confirm.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                FocusListDeferred();
                return;
            }

            try
            {
                var result = RcloneConfig.RunHidden(_settings.RcloneExePath, "config delete " + m.RemoteName);
                if (!result.Success)
                {
                    MessageBox.Show(this, Lang.Get("mainform.delete.rclonefailed", result.StdErr),
                        Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    FocusListDeferred();
                    return; // non tocchiamo mounts.json se rclone non e' stato ripulito
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.delete.rclonefailed", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                FocusListDeferred();
                return;
            }

            MountStore.Delete(_settings.ResolvedMountsJsonPath(), m.RemoteName);
            UpdateAutoStartRegistration();
            RefreshList();
        }

        /// <summary>
        /// Aggiorna la voce nel Registro di Windows che fa partire il programma
        /// al login: presente se ALMENO un mount ha "Avvio automatico al login"
        /// attivo, assente altrimenti. Va richiamato dopo ogni salvataggio o
        /// eliminazione di un mount.
        /// </summary>
        private void UpdateAutoStartRegistration()
        {
            try
            {
                var entries = MountStore.LoadEntries(_settings.ResolvedMountsJsonPath());
                bool any = entries.Any(e => e.AutoStartAtLogin);
                AutoStartManager.SetEnabled(any);
            }
            catch
            {
                // Non deve mai impedire il normale salvataggio/eliminazione del mount.
            }
        }

        /// <summary>
        /// Chiamato all'avvio del programma: monta automaticamente ogni voce
        /// con "Avvio automatico al login" attivo, se non gia' in esecuzione.
        /// </summary>
        private void AutoMountFlaggedEntries()
        {
            foreach (var m in _current.ToList())
            {
                if (m.Entry != null && m.Entry.AutoStartAtLogin && !_runningProcesses.ContainsKey(m.RemoteName))
                    PerformMount(m);
            }
        }

        private void OpenSelectedPath()
        {
            var m = SelectedModel;
            if (m == null || m.Entry == null || string.IsNullOrEmpty(m.Entry.MountPoint)) return;

            try
            {
                Process.Start(new ProcessStartInfo { FileName = m.Entry.MountPoint, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.openpath.failed", m.Entry.MountPoint, ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Non passa mai da RefreshList() (non cambia nulla nei mount): il ritorno
                // del focus all'elenco va richiesto esplicitamente qui.
                FocusListDeferred();
            }
        }

        private void MountSelected()
        {
            var m = SelectedModel;
            if (m == null || m.Entry == null) return;
            PerformMount(m);
        }

        /// <summary>
        /// Il vero e proprio "Monta": estratto a parte (non piu' legato alla sola
        /// selezione nella lista) cosi' puo' essere richiamato anche dal
        /// montaggio automatico all'avvio del programma.
        /// </summary>
        private void PerformMount(MountViewModel m)
        {
            if (m.Entry == null) return;

            if (!MountPointKind.IsDriveLetter(m.Entry.MountPoint) && !EnsureParentFolderExists(m.Entry.MountPoint))
            {
                FocusListDeferred();
                return; // l'utente ha scelto Annulla, o la creazione della cartella e' fallita
            }

            string args = BuildMountArgs(m.Entry);
            if (!string.IsNullOrEmpty(RcloneConfig.ConfigPath))
                args = "--config " + RcloneConfig.QuoteArg(RcloneConfig.ConfigPath) + " " + args;

            var psi = new ProcessStartInfo
            {
                FileName = _settings.RcloneExePath,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
            };

            Process proc;
            try
            {
                proc = Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.mount.startfailed", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                FocusListDeferred();
                return;
            }

            Cursor = Cursors.WaitCursor;
            bool mounted = WaitForMountToAppear(m.Entry, proc, MountTimeoutSeconds);
            Cursor = Cursors.Default;

            string jsonPath = _settings.ResolvedMountsJsonPath();

            if (mounted)
            {
                MountStore.SetActive(jsonPath, m.RemoteName, true);
            }
            else if (proc.HasExited)
            {
                string err = "";
                try { err = proc.StandardError.ReadToEnd(); } catch { /* ignora: mostriamo comunque il codice di uscita */ }

                MessageBox.Show(this,
                    Lang.Get("mainform.mount.failed", m.RemoteName, proc.ExitCode,
                        string.IsNullOrWhiteSpace(err) ? Lang.Get("mainform.mount.nodetails") : err),
                    Lang.Get("mainform.mount.failed.title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                MountStore.SetActive(jsonPath, m.RemoteName, false);
            }
            else
            {
                // Il processo rclone e' ancora vivo ma il mount non e' comparso su disco entro
                // il timeout: non lo consideriamo piu' un semplice "forse e' lento", ma un vero
                // fallimento da segnalare chiaramente (es. cartella di destinazione mancante).
                // Non leggiamo stderr qui: il processo non e' terminato, quindi ReadToEnd()
                // si bloccherebbe in attesa della sua chiusura.
                MessageBox.Show(this,
                    Lang.Get("mainform.mount.timeout", m.RemoteName, MountTimeoutSeconds),
                    Lang.Get("mainform.mount.failed.title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                MountStore.SetActive(jsonPath, m.RemoteName, false);
            }

            RefreshList();
        }

        /// <summary>
        /// Per un mount su cartella NTFS, la cartella SUPERIORE al punto di mount
        /// deve esistere gia' (WinFsp non la crea da solo). Se manca, chiede
        /// all'utente cosa fare: Annulla (interrompe il mount), Crea (la crea e
        /// prosegue), Ignora (prosegue comunque, a proprio rischio).
        /// Ritorna false se il mount va interrotto.
        /// </summary>
        private bool EnsureParentFolderExists(string mountPoint)
        {
            string parent;
            try { parent = Path.GetDirectoryName(mountPoint.TrimEnd(new[] { '\\' })); }
            catch { return true; } // percorso non parsabile: lasciamo che sia rclone a segnalare l'errore

            if (string.IsNullOrEmpty(parent) || Directory.Exists(parent)) return true;

            using (var dlg = new CreateFolderPromptForm(Lang.Get("mount.createfolder.message", parent)))
            {
                dlg.ShowDialog(this);

                if (dlg.Choice == CreateFolderChoice.Cancel) return false;

                if (dlg.Choice == CreateFolderChoice.Create)
                {
                    try
                    {
                        Directory.CreateDirectory(parent);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, Lang.Get("mount.createfolder.failed", ex.Message),
                            Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                // Ignora: si prosegue senza creare nulla, a rischio dell'utente.
                return true;
            }
        }

        /// <summary>
        /// Attende fino a timeoutSeconds che il mount compaia davvero su disco,
        /// interrompendo subito se il processo rclone termina da solo. Usa un
        /// polling con Application.DoEvents() per non bloccare la GUI.
        /// </summary>
        private static bool WaitForMountToAppear(MountEntry entry, Process proc, int timeoutSeconds)
        {
            DateTime deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
            while (DateTime.UtcNow < deadline)
            {
                if (proc.HasExited) return false;
                if (MountPointDetector.IsMounted(entry)) return true;
                Thread.Sleep(300);
                Application.DoEvents();
            }
            return MountPointDetector.IsMounted(entry);
        }

        /// <summary>
        /// Compone la riga di comando "mount" a partire dai parametri strutturati
        /// dell'entry (preimpostazione/VFS/rete) piu' eventuali flag extra liberi.
        /// </summary>
        private static string BuildMountArgs(MountEntry e)
        {
            string cmd = "mount " + RcloneConfig.QuoteArg(e.RemoteName + ":") + " " + RcloneConfig.QuoteArg(e.MountPoint);

            if (!string.IsNullOrEmpty(e.VfsCacheMode)) cmd += " --vfs-cache-mode " + e.VfsCacheMode;
            if (!string.IsNullOrEmpty(e.BufferSize)) cmd += " --buffer-size " + e.BufferSize;
            if (e.DirectIO) cmd += " --direct-io";
            if (!string.IsNullOrEmpty(e.VfsReadChunkSize)) cmd += " --vfs-read-chunk-size " + e.VfsReadChunkSize;
            if (!string.IsNullOrEmpty(e.VfsReadChunkSizeLimit)) cmd += " --vfs-read-chunk-size-limit " + e.VfsReadChunkSizeLimit;
            if (!string.IsNullOrEmpty(e.VfsCacheMaxSize)) cmd += " --vfs-cache-max-size " + e.VfsCacheMaxSize;
            if (!string.IsNullOrEmpty(e.VfsCacheMaxAge)) cmd += " --vfs-cache-max-age " + e.VfsCacheMaxAge;
            if (e.NetworkMode && MountPointKind.IsDriveLetter(e.MountPoint)) cmd += " --network-mode";
            if (!string.IsNullOrEmpty(e.ExtraArgs)) cmd += " " + e.ExtraArgs;

            return cmd;
        }

        private void UnmountSelected()
        {
            var m = SelectedModel;
            if (m == null) return;
            if (!_runningProcesses.ContainsKey(m.RemoteName)) return;

            int pid = _runningProcesses[m.RemoteName];
            try
            {
                var proc = Process.GetProcessById(pid);
                if (!proc.HasExited) proc.Kill();
            }
            catch (ArgumentException)
            {
                // Il processo non esiste piu': va bene, il risultato e' comunque "smontato".
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mainform.unmount.failed", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                MountStore.SetActive(_settings.ResolvedMountsJsonPath(), m.RemoteName, false);
                RefreshList();
            }
        }

        private void ExportConfig()
        {
            using (var pwdDlg = new PasswordPromptForm(
                Lang.Get("mainform.export.title"), Lang.Get("mainform.export.message"), true))
            {
                if (pwdDlg.ShowDialog(this) != DialogResult.OK) return;

                using (var fileDlg = new SaveFileDialog { Filter = Lang.Get("common.filter.zip"), FileName = "mounts-config.zip" })
                {
                    if (fileDlg.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        FullConfigExport.ExportEncrypted(_settings.ResolvedMountsJsonPath(), RcloneConfig.ConfigPath,
                            fileDlg.FileName, pwdDlg.Password);
                        MessageBox.Show(this, Lang.Get("mainform.export.done"), Lang.Get("mainform.export.title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, Lang.Get("mainform.export.failed", ex.Message),
                            Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ImportConfig()
        {
            var warn = MessageBox.Show(this,
                Lang.Get("mainform.import.confirm", RcloneConfig.ConfigPath),
                Lang.Get("mainform.import.title"), MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (warn != DialogResult.OK) return;

            using (var fileDlg = new OpenFileDialog { Filter = Lang.Get("common.filter.zip") })
            {
                if (fileDlg.ShowDialog(this) != DialogResult.OK) return;

                using (var pwdDlg = new PasswordPromptForm(
                    Lang.Get("mainform.import.title"), Lang.Get("mainform.import.password.message"), false))
                {
                    if (pwdDlg.ShowDialog(this) != DialogResult.OK) return;

                    try
                    {
                        bool hasConfig = FullConfigExport.ImportEncrypted(
                            fileDlg.FileName, pwdDlg.Password, _settings.ResolvedMountsJsonPath(), RcloneConfig.ConfigPath);
                        string msg = hasConfig ? Lang.Get("mainform.import.done") : Lang.Get("mainform.import.done.noconfig");
                        MessageBox.Show(this, msg, Lang.Get("mainform.import.title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, Lang.Get("mainform.import.failed", ex.Message),
                            Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ChangeRclonePath()
        {
            using (var dlg = new OpenFileDialog { Filter = Lang.Get("mainform.rclonepath.filter") })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _settings.RcloneExePath = dlg.FileName;
                _settings.Save();
                RefreshList();
            }
        }

        /// <summary>
        /// Al primissimo avvio (file di config dedicato non ancora presente),
        /// se esiste gia' un rclone.conf di sistema con dei remote, propone di
        /// copiarlo come punto di partenza invece di ripartire da zero.
        /// </summary>
        private void OfferConfigBootstrap()
        {
            string dedicated = RcloneConfig.ConfigPath;
            if (File.Exists(dedicated)) return;

            string systemConfig = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "rclone", "rclone.conf");
            if (!File.Exists(systemConfig)) return;

            var choice = MessageBox.Show(this,
                Lang.Get("mainform.bootstrap.message", systemConfig),
                Lang.Get("mainform.bootstrap.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                try { File.Copy(systemConfig, dedicated); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Lang.Get("mainform.bootstrap.copyfailed", ex.Message),
                        Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------------------------------------------------------------
        // Verifica/installazione dipendenze (rclone, WinFsp)
        // ---------------------------------------------------------------

        /// <summary>All'avvio, controlla in silenzio ed eventualmente propone l'installazione senza disturbare se e' gia' tutto a posto.</summary>
        private void CheckDependenciesAtStartup()
        {
            CheckDependencies(false);
        }

        private void CheckDependencies(bool forceShowUpToDateMessage)
        {
            bool rcloneOk = DependencyChecker.IsRcloneAvailable(_settings.RcloneExePath);

            // Se rclone non e' disponibile al percorso configurato, ma l'abbiamo gia'
            // scaricato noi in passato, aggiorniamo il percorso e riproviamo prima di
            // proporre un nuovo download.
            if (!rcloneOk)
            {
                string localRclone = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rclone", "rclone.exe");
                if (File.Exists(localRclone) && DependencyChecker.IsRcloneAvailable(localRclone))
                {
                    _settings.RcloneExePath = localRclone;
                    _settings.Save();
                    rcloneOk = true;
                }
            }

            bool winFspOk = DependencyChecker.IsWinFspInstalled();

            if (rcloneOk && winFspOk)
            {
                if (forceShowUpToDateMessage)
                    MessageBox.Show(this, Lang.Get("dependencies.alreadyok"), Lang.Get("dependencies.title"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new DependencyInstallForm(!rcloneOk, !winFspOk))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                var links = LinksConfig.LoadOrCreateDefaults(_settings.ResolvedLinksJsonPath());
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                using (var progress = new InstallProgressForm())
                {
                    Exception installError = null;
                    var thread = new Thread(() =>
                    {
                        try
                        {
                            if (!rcloneOk)
                            {
                                progress.Report(Lang.Get("dependencies.progress.rclone"));
                                string rcloneExe = DependencyInstaller.DownloadAndInstallRclone(appDir, links.Rclone.DownloadUrl);
                                progress.Invoke(new Action(() =>
                                {
                                    _settings.RcloneExePath = rcloneExe;
                                    _settings.Save();
                                }));
                            }
                            if (!winFspOk)
                            {
                                progress.Report(Lang.Get("dependencies.progress.winfsp"));
                                DependencyInstaller.DownloadAndRunWinFspInstaller(progress, links.WinFsp.DownloadUrl);
                            }
                        }
                        catch (Exception ex)
                        {
                            installError = ex;
                        }
                        finally
                        {
                            progress.Invoke(new Action(() => progress.Close()));
                        }
                    });
                    thread.IsBackground = true;
                    thread.Start();
                    progress.ShowDialog(this);

                    if (installError != null)
                    {
                        MessageBox.Show(this, Lang.Get("dependencies.installfailed", installError.Message),
                            Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(this, Lang.Get("dependencies.installdone"), Lang.Get("dependencies.title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
