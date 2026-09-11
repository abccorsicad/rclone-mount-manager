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
using System.Text;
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

        // Aggiorna l'elenco ogni 5 secondi mentre il programma e' in esecuzione,
        // cosi' lo stato "Montato" non resta congelato al valore dell'ultima
        // azione manuale (Monta/Smonta/...).
        private readonly System.Windows.Forms.Timer _refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };

        // Processi rclone mount rilevati REALMENTE in esecuzione (via WMI), rilevati
        // ad ogni aggiornamento dell'elenco: cosi' lo stato riflette la realta' anche
        // per mount avviati da un'istanza precedente del programma o da uno script.
        private readonly Dictionary<string, int> _runningProcesses =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Riga di comando completa dei processi rclone attivi (via WMI), da cui si
        // estrae la porta --rc al bisogno (vedi ProcessDetector.ExtractRcPort):
        // niente da salvare, se il processo non c'e' piu' semplicemente non compare.
        private readonly Dictionary<string, string> _runningCommandLines =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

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
        private readonly Button _btnTransfers = new Button();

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

                _refreshTimer.Tick += (s2, e2) => RefreshList();
                _refreshTimer.Start();
            };
            FormClosed += (s, e) => _refreshTimer.Stop();
            _list.SelectedIndexChanged += (s, e) => UpdateButtonState();
            _list.ColumnClick += (s, e) => SortByColumn(e.Column);
            _list.DoubleClick += (s, e) => { if (_btnMount.Enabled) MountSelected(); };
            BuildListContextMenu();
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
            mAbout.Click += (s, e) => { using (var dlg = new AboutForm(_settings.RcloneExePath)) dlg.ShowDialog(this); };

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
            _btnTransfers.Text = Lang.Get("mainform.button.transfers");

            // Gruppo 1: riga 1 = Nuovo / Config. Browser — riga 2 = Modifica / Elimina
            var group1 = BuildButtonGroup(_btnNew, _btnRcloneGui, _btnEdit, _btnDelete);
            // Gruppo 2: riga 1 = Monta / Smonta — riga 2 = Apri percorso / Smonta tutto
            var group2 = BuildButtonGroup(_btnMount, _btnUnmount, _btnOpenPath, _btnUnmountAll);
            group2.Margin = new Padding(24, 0, 0, 0);

            // Terzo gruppo: un solo pulsante, alto quanto i due gruppi 2x2 per coerenza visiva.
            _btnTransfers.Width = 170;
            _btnTransfers.Height = 60;
            _btnTransfers.Margin = new Padding(24, 0, 0, 0);

            panel.Controls.Add(group1);
            panel.Controls.Add(group2);
            panel.Controls.Add(_btnTransfers);

            _btnNew.Click += (s, e) => CreateNew();
            _btnMount.Click += (s, e) => MountSelected();
            _btnUnmount.Click += (s, e) => UnmountSelected();
            _btnEdit.Click += (s, e) => EditSelected();
            _btnDelete.Click += (s, e) => DeleteSelected();
            _btnOpenPath.Click += (s, e) => OpenSelectedPath();
            _btnRcloneGui.Click += (s, e) => OpenRcloneGui();
            _btnUnmountAll.Click += (s, e) => UnmountAll();
            _btnTransfers.Click += (s, e) => ShowTransfers();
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

            string confirmMessage = Lang.Get("mainform.unmountall.confirm", processes.Count);
            if (AnyRunningMountHasPendingTransfers())
                confirmMessage += "\n\n" + Lang.Get("mainform.unmountall.pendingwarning");

            var confirm = MessageBox.Show(this, confirmMessage,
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
            // Aggiorna le righe ESISTENTI sul posto, senza mai svuotare l'elenco
            // (niente _list.Items.Clear()): svuotare e ricostruire da zero, anche
            // provando poi a "riparare" scroll e selezione per assomiglianza col
            // RemoteName, resta comunque disturbante — es. se non c'e' nessuna
            // selezione ancora (l'utente sta solo scorrendo per scegliere cosa
            // cliccare), non c'e' nulla da "restaurare" e l'elenco tornerebbe
            // comunque in cima ad ogni refresh automatico a 5s, rendendo impossibile
            // scorrere con calma un elenco lungo. Aggiornando invece il testo delle
            // righe che esistono gia' (stesso oggetto ListViewItem, mai ricreato),
            // WinForms non tocca ne' lo scroll ne' la selezione da solo, in nessun
            // caso: e' l'unica soluzione davvero robusta, non un aggiustamento
            // a posteriori.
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

            // Mappa RemoteName -> riga gia' presente nell'elenco, per poterla
            // aggiornare invece di ricrearla.
            var existingByRemote = new Dictionary<string, ListViewItem>(StringComparer.OrdinalIgnoreCase);
            foreach (ListViewItem existingItem in _list.Items)
            {
                var existingModel = existingItem.Tag as MountViewModel;
                if (existingModel != null && !existingByRemote.ContainsKey(existingModel.RemoteName))
                    existingByRemote[existingModel.RemoteName] = existingItem;
            }

            var stillPresent = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var m in _current)
            {
                bool running = _runningProcesses.ContainsKey(m.RemoteName);
                string stato = m.Entry == null ? Lang.Get("mainform.status.unconfigured")
                    : (m.Entry.Active ? Lang.Get("mainform.status.active") : Lang.Get("mainform.status.inactive"));
                if (!m.RemoteExists) stato = Lang.Get("mainform.status.remotemissing");

                string displayName = m.Entry != null ? m.Entry.DisplayName : m.RemoteName;
                string mountPoint = m.Entry != null ? m.Entry.MountPoint : "-";
                string remoteType = string.IsNullOrEmpty(m.RemoteType) ? "-" : m.RemoteType;
                string runningText = running ? Lang.Get("common.yes") : Lang.Get("common.no");

                stillPresent.Add(m.RemoteName);

                ListViewItem item;
                if (existingByRemote.TryGetValue(m.RemoteName, out item))
                {
                    // Riga gia' presente: si tocca solo il testo delle celle che sono
                    // davvero cambiate, mai l'oggetto ListViewItem in se' (che e'
                    // quello che porta con se' selezione ed evidenziazione).
                    SetSubItemText(item, 0, displayName);
                    SetSubItemText(item, 1, m.RemoteName);
                    SetSubItemText(item, 2, remoteType);
                    SetSubItemText(item, 3, mountPoint);
                    SetSubItemText(item, 4, stato);
                    SetSubItemText(item, 5, runningText);
                    item.Tag = m; // dati aggiornati (es. Entry.Active) per chi li legge da qui in seguito
                }
                else
                {
                    // Mount comparso da quando l'elenco e' stato letto l'ultima volta:
                    // si aggiunge una riga nuova, senza toccare le altre gia' presenti.
                    item = new ListViewItem(new[] { displayName, m.RemoteName, remoteType, mountPoint, stato, runningText });
                    item.Tag = m;
                    _list.Items.Add(item);
                }
            }

            // Rimuove SOLO le righe di mount che non esistono piu' (es. eliminati):
            // si scorre all'indietro per poter togliere elementi dall'elenco senza
            // sbagliare gli indici di quelli ancora da esaminare.
            for (int i = _list.Items.Count - 1; i >= 0; i--)
            {
                var model = _list.Items[i].Tag as MountViewModel;
                if (model != null && !stillPresent.Contains(model.RemoteName))
                    _list.Items.RemoveAt(i);
            }

            if (_sortColumn >= 0) _list.Sort(); // riapplica l'ordinamento scelto dall'utente anche dopo un aggiornamento

            UpdateButtonState();
        }

        /// <summary>Aggiorna il testo di una singola cella solo se e' davvero cambiato
        /// (evita scritture superflue sulla stessa riga ad ogni refresh a 5s, quando
        /// il piu' delle volte nulla e' davvero cambiato per quel mount).</summary>
        private static void SetSubItemText(ListViewItem item, int index, string newText)
        {
            if (item.SubItems[index].Text != newText)
                item.SubItems[index].Text = newText;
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
        /// Legge la porta --rc direttamente dalla riga di comando del processo
        /// rclone attivo per questo mount (WMI, gia' raccolta in
        /// DetectRunningProcesses): niente da salvare, sempre aggiornata, e mai
        /// obsoleta dopo un riavvio del programma o una chiusura non pulita.
        /// </summary>
        private int? GetRcPortForRunningMount(string remoteName)
        {
            string commandLine;
            if (!_runningCommandLines.TryGetValue(remoteName, out commandLine)) return null;
            return ProcessDetector.ExtractRcPort(commandLine);
        }

        private List<MountPreset> LoadPresets()
        {
            return PresetStore.LoadOrCreateDefaults(_settings.ResolvedPresetsJsonPath());
        }

        /// <summary>True se il mount usa una cache VFS attiva (non "off"/vuota): usato
        /// solo per decidere se ha senso interrogare vfs/stats prima di smontare
        /// (avviso "trasferimenti in coda") — --rc si avvia sempre, a prescindere
        /// dalla cache (vedi PerformMount), quindi qui non c'entra piu' quella scelta.
        /// Risolve le opzioni (preset o personalizzate) al momento della chiamata.</summary>
        private bool IsCacheActive(MountEntry e)
        {
            var options = MountStore.ResolveOptions(e, LoadPresets());
            return IsCacheActiveOptions(options);
        }

        /// <summary>Stessa logica di IsCacheActive, ma su un elenco di opzioni gia' risolto
        /// (evita di rileggere presets.json quando lo si e' gia' fatto poco prima).</summary>
        private static bool IsCacheActiveOptions(List<string> options)
        {
            if (options == null) return false; // non risolvibile: nessuna coda da interrogare comunque
            string mode = FindOptionValue(options, "--vfs-cache-mode");
            if (mode == null) return false; // rclone stesso usa "off" come default se non specificato
            return !string.Equals(mode.Trim(), "off", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Cerca un flag nell'elenco di opzioni (formato libero "--flag valore" o
        /// "--flag" senza valore) e ne ritorna il valore. Null se il flag non c'e'
        /// affatto, stringa vuota se c'e' ma senza valore (es. --direct-io).
        /// </summary>
        private static string FindOptionValue(List<string> options, string flagName)
        {
            if (options == null) return null;
            foreach (var opt in options)
            {
                if (string.IsNullOrWhiteSpace(opt)) continue;
                string trimmed = opt.Trim();
                if (trimmed.Equals(flagName, StringComparison.OrdinalIgnoreCase)) return "";
                if (trimmed.StartsWith(flagName + " ", StringComparison.OrdinalIgnoreCase))
                    return trimmed.Substring(flagName.Length).Trim();
            }
            return null;
        }

        /// <summary>
        /// Ricostruisce da zero l'elenco dei mount realmente in esecuzione,
        /// interrogando i processi rclone.exe di sistema (non solo quelli
        /// avviati da questa istanza del programma).
        /// </summary>
        private void DetectRunningProcesses()
        {
            _runningProcesses.Clear();
            _runningCommandLines.Clear();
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
                if (!pid.HasValue) continue;

                _runningProcesses[m.RemoteName] = pid.Value;
                var matched = processes.Find(p => p.Pid == pid.Value);
                if (matched != null) _runningCommandLines[m.RemoteName] = matched.CommandLine;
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

        /// <summary>
        /// Apre la finestra "Trasferimenti in corso" per TUTTI i mount attivi in
        /// questo momento, non solo quello selezionato: la finestra rileva da sola
        /// (ProcessDetector.DetectRunningInstancesWithRc) ogni processo rclone.exe
        /// con --rc attivo, quindi non serve passarle nulla del mount selezionato.
        /// </summary>
        private void ShowTransfers()
        {
            using (var dlg = new TransfersDialog())
                dlg.ShowDialog(this);

            FocusListDeferred();
        }

        /// <summary>
        /// Menu contestuale (clic destro) sull'elenco: le stesse azioni dei pulsanti,
        /// piu' una voce "Monta"/"Smonta" che cambia a seconda dello stato del mount
        /// sotto al cursore. Il clic destro su Windows non seleziona automaticamente
        /// l'elemento sotto al cursore: lo facciamo a mano prima di aprire il menu.
        /// </summary>
        private void BuildListContextMenu()
        {
            var menu = new ContextMenuStrip();
            var miMountToggle = new ToolStripMenuItem();
            var miEdit = new ToolStripMenuItem(Lang.Get("mainform.button.edit"));
            var miDelete = new ToolStripMenuItem(Lang.Get("mainform.button.delete"));
            var miOpenPath = new ToolStripMenuItem(Lang.Get("mainform.button.openpath"));

            miMountToggle.Click += (s, e) =>
            {
                var m = SelectedModel;
                if (m == null) return;
                if (_runningProcesses.ContainsKey(m.RemoteName)) UnmountSelected();
                else MountSelected();
            };
            miEdit.Click += (s, e) => EditSelected();
            miDelete.Click += (s, e) => DeleteSelected();
            miOpenPath.Click += (s, e) => OpenSelectedPath();

            menu.Items.Add(miMountToggle);
            menu.Items.Add(miEdit);
            menu.Items.Add(miDelete);
            menu.Items.Add(miOpenPath);

            menu.Opening += (s, e) =>
            {
                var m = SelectedModel;
                if (m == null || m.Entry == null) { e.Cancel = true; return; }

                bool running = _runningProcesses.ContainsKey(m.RemoteName);
                miMountToggle.Text = running ? Lang.Get("mainform.button.unmount") : Lang.Get("mainform.button.mount");
                miEdit.Enabled = m.RemoteExists;
            };

            _list.MouseUp += (s, e) =>
            {
                if (e.Button != MouseButtons.Right) return;
                var hit = _list.HitTest(e.Location);
                if (hit.Item != null) hit.Item.Selected = true;
            };
            _list.ContextMenuStrip = menu;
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

            // Avviamo SEMPRE il mount con un endpoint --rc dedicato (porta libera sul
            // solo loopback), non piu' solo quando la cache VFS e' attiva: core/stats
            // (interrogato dalla finestra "Trasferimenti in corso") e' un endpoint
            // globale al processo rclone, non specifico alla cache — funziona anche
            // per i mount con cache "off"/--direct-io, che senza --rc resterebbero
            // altrimenti invisibili a qualunque monitoraggio (verificato con un test
            // reale: un mount --direct-io scrive comunque in modo sequenziale verso
            // il cloud, e core/stats lo segnala).
            var options = MountStore.ResolveOptions(m.Entry, LoadPresets());
            if (options == null)
            {
                MessageBox.Show(this, Lang.Get("mainform.mount.presetmissing", m.Entry.PresetName),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                FocusListDeferred();
                return;
            }

            int? rcPort = RcloneRcClient.FindFreePort();

            string args = BuildMountArgs(m.Entry, options, rcPort);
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
        /// Compone la riga di comando "mount": punto di mount, le opzioni gia'
        /// risolte (dal preset scelto o personalizzate, gia' pronte cosi' come
        /// sono nel json), poi i flag di meccanica del mount non legati alle
        /// opzioni rclone stesse (--network-mode, l'endpoint --rc dedicato).
        /// </summary>
        private static string BuildMountArgs(MountEntry e, List<string> options, int? rcPort)
        {
            string cmd = "mount " + RcloneConfig.QuoteArg(e.RemoteName + ":") + " " + RcloneConfig.QuoteArg(e.MountPoint);

            if (options != null)
                foreach (var opt in options)
                    if (!string.IsNullOrWhiteSpace(opt)) cmd += " " + opt.Trim();

            if (e.NetworkMode && MountPointKind.IsDriveLetter(e.MountPoint)) cmd += " --network-mode";
            if (rcPort.HasValue) cmd += " --rc --rc-addr 127.0.0.1:" + rcPort.Value + " --rc-no-auth";

            return cmd;
        }

        private void UnmountSelected()
        {
            var m = SelectedModel;
            if (m == null) return;
            if (!_runningProcesses.ContainsKey(m.RemoteName)) return;

            // Interrogato PRIMA di terminare il processo: dopo, il suo endpoint --rc
            // sparisce insieme a lui e non potremmo piu' sapere dove sia la sua cache.
            VfsStatsInfo vfsStats = GetVfsStatsForEntry(m);
            int pendingCount = vfsStats != null ? vfsStats.PendingCount : 0;
            bool userConfirmedDespiteWarning = false;

            if (pendingCount > 0)
            {
                using (var dlg = new PendingTransfersConfirmForm(Lang.Get("mainform.unmount.pendingconfirm", pendingCount)))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK)
                    {
                        FocusListDeferred();
                        return;
                    }
                }
                userConfirmedDespiteWarning = true;
            }

            int pid = _runningProcesses[m.RemoteName];
            try
            {
                var proc = Process.GetProcessById(pid);
                if (!proc.HasExited)
                {
                    proc.Kill();
                    WaitForProcessToExit(pid, 15000); // guarda il PID finche' non e' davvero sparito, non un'attesa fissa
                }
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
                // Ripulisce la cache SOLO se c'erano davvero trasferimenti interrotti e l'utente
                // ha scelto consapevolmente di smontare comunque (mai per uno smontaggio normale
                // a coda vuota, e mai per un crash/spegnimento improvviso: li' la cache resta,
                // come richiesto, cosi' un mancato riavvio pulito non perde nulla di suo).
                if (userConfirmedDespiteWarning && vfsStats != null)
                {
                    var cleanupResult = TryCleanupPartialCache(vfsStats);
                    if (!cleanupResult.AllOk)
                        ShowCacheCleanupErrorWithRetry(vfsStats, cleanupResult);
                }

                MountStore.SetActive(_settings.ResolvedMountsJsonPath(), m.RemoteName, false);
                RefreshList();
            }
        }

        /// <summary>
        /// Aspetta che il processo con questo PID sia DAVVERO sparito, controllando
        /// il PID stesso a intervalli (non un'attesa a tempo fisso): appena
        /// Process.GetProcessById lancia ArgumentException, il sistema operativo ha
        /// gia' rilasciato il processo e tutte le sue risorse (incluso il file
        /// system driver WinFsp), quindi e' sicuro provare a cancellare la cache.
        /// </summary>
        private static void WaitForProcessToExit(int pid, int maxWaitMilliseconds)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(maxWaitMilliseconds);
            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    var p = Process.GetProcessById(pid);
                    if (p.HasExited) return;
                }
                catch (ArgumentException)
                {
                    return; // il processo non esiste piu': confermato sparito
                }
                Thread.Sleep(200);
                Application.DoEvents(); // non blocca l'interfaccia durante l'attesa
            }
        }

        /// <summary>Vero se almeno uno dei mount attualmente attivi (con cache attiva) ha
        /// trasferimenti in coda in questo momento: usato per l'avviso in "Smonta tutto".</summary>
        private bool AnyRunningMountHasPendingTransfers()
        {
            foreach (var m in _current)
            {
                if (m.Entry == null || !_runningProcesses.ContainsKey(m.RemoteName) || !IsCacheActive(m.Entry))
                    continue;
                var stats = GetVfsStatsForEntry(m);
                if (stats != null && stats.PendingCount > 0) return true;
            }
            return false;
        }

        /// <summary>Stats VFS (conteggio + percorsi cache) per questo mount, o null se
        /// la cache e' "off" o l'endpoint --rc non e' raggiungibile in questo momento.</summary>
        private VfsStatsInfo GetVfsStatsForEntry(MountViewModel m)
        {
            if (m.Entry == null || !IsCacheActive(m.Entry)) return null;
            int? port = GetRcPortForRunningMount(m.RemoteName);
            if (!port.HasValue) return null;
            return RcloneRcClient.GetVfsStats(port.Value);
        }

        /// <summary>Esito della pulizia della cache: se qualcosa non e' riuscito, tiene
        /// il percorso e il motivo esatto, per poterlo mostrare all'utente e offrire "Riprova".</summary>
        private class CacheCleanupResult
        {
            public bool CacheDeleted;
            public bool CacheMetaDeleted;
            public string CachePath;
            public string CacheMetaPath;
            public string CacheError;
            public string CacheMetaError;

            public bool AllOk { get { return CacheDeleted && CacheMetaDeleted; } }
        }

        /// <summary>
        /// Cancella le cartelle di cache (dati + metadati) che rclone stesso ci ha
        /// indicato per questo mount: senza, al prossimo mount rclone riprenderebbe
        /// a caricare il file lasciato a meta', che pero' e' gia' finito corrotto e
        /// incompleto sul lato cloud (il nome resta quello giusto, il contenuto no).
        /// </summary>
        private static CacheCleanupResult TryCleanupPartialCache(VfsStatsInfo stats)
        {
            string cacheError, cacheMetaError;
            bool cacheOk = TryDeleteDirectory(stats.CachePath, out cacheError);
            bool cacheMetaOk = TryDeleteDirectory(stats.CacheMetaPath, out cacheMetaError);

            return new CacheCleanupResult
            {
                CacheDeleted = cacheOk,
                CacheMetaDeleted = cacheMetaOk,
                CachePath = stats.CachePath,
                CacheMetaPath = stats.CacheMetaPath,
                CacheError = cacheError,
                CacheMetaError = cacheMetaError,
            };
        }

        /// <summary>
        /// Prova a cancellare una cartella, ritentando se occupata (vedi commento
        /// sotto). Non nasconde mai il motivo di un fallimento: lo restituisce in
        /// "error", cosi' il chiamante puo' mostrarlo invece di far sparire il
        /// problema in silenzio senza che l'utente possa capire cosa e' successo.
        /// </summary>
        private static bool TryDeleteDirectory(string path, out string error)
        {
            error = null;

            if (string.IsNullOrEmpty(path))
            {
                error = Lang.Get("mainform.cachecleanup.error.nopath");
                return false;
            }

            // Anche dopo che il processo e' confermato sparito (vedi WaitForProcessToExit),
            // il driver WinFsp o un antivirus possono tenere la cartella occupata per un
            // istante in piu': qualche tentativo con una breve pausa risolve la stragrande
            // maggioranza dei casi.
            //
            // Niente controllo preventivo con Directory.Exists(): quel metodo, se incontra
            // QUALUNQUE errore nel verificarlo (accesso negato, risorsa ancora agganciata dal
            // driver...), non lancia un'eccezione ma restituisce semplicemente false, come se
            // la cartella non esistesse affatto — facendoci credere per errore che non ci sia
            // piu' nulla da cancellare, quando invece c'e' e la cancellazione vera non viene
            // mai nemmeno tentata. Ci affidiamo solo all'esito reale di Directory.Delete().
            const int maxAttempts = 6;
            const int delayMilliseconds = 400;
            Exception lastException = null;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    Directory.Delete(path, true);
                    return true; // cancellata davvero
                }
                catch (DirectoryNotFoundException)
                {
                    return true; // non c'era (o non c'e' piu'): va bene
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    if (attempt == maxAttempts) break;
                    Thread.Sleep(delayMilliseconds);
                }
            }

            error = lastException != null ? lastException.Message : Lang.Get("mainform.cachecleanup.error.unknown");
            return false;
        }

        /// <summary>
        /// Mostra l'esito della pulizia se qualcosa non e' andato a buon fine, con
        /// il percorso e il motivo esatto, e un pulsante "Riprova" che ritenta sul
        /// posto senza dover richiudere e riaprire la finestra.
        /// </summary>
        private void ShowCacheCleanupErrorWithRetry(VfsStatsInfo stats, CacheCleanupResult result)
        {
            while (!result.AllOk)
            {
                var sb = new StringBuilder();
                sb.AppendLine(Lang.Get("mainform.cachecleanup.error.intro"));
                sb.AppendLine();
                if (!result.CacheDeleted)
                    sb.AppendLine(Lang.Get("mainform.cachecleanup.error.pathline", result.CachePath, result.CacheError));
                if (!result.CacheMetaDeleted)
                    sb.AppendLine(Lang.Get("mainform.cachecleanup.error.pathline", result.CacheMetaPath, result.CacheMetaError));

                var choice = MessageBox.Show(this, sb.ToString(), Lang.Get("mainform.cachecleanup.error.title"),
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                if (choice != DialogResult.Retry) return;

                result = TryCleanupPartialCache(stats);
            }

            MessageBox.Show(this, Lang.Get("mainform.cachecleanup.retrysuccess"),
                Lang.Get("mainform.cachecleanup.error.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                var links = LinksConfig.LoadOrCreateDefaults(_settings.ResolvedStartupDownloadLinksJsonPath());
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
