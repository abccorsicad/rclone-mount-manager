// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Finestra di creazione/modifica di un mount. Per un remote NUOVO mostra
    /// anche il tipo di cloud, le credenziali (per tipo) e il pulsante che
    /// esegue la configurazione/login in rclone. Per un remote gia'
    /// configurato in rclone, credenziali e tipo non si toccano piu': si
    /// modificano solo i dati locali (punto di mount, parametri, note...).
    /// </summary>
    public class MountEditForm : Form
    {
        private readonly string _rcloneExePath;
        private readonly string _presetsJsonPath;
        private readonly List<MountPreset> _presets;
        private readonly HashSet<string> _availableRemoteNames; // remote rclone non ancora configurati in mounts.json
        // Pannello che contiene tutti i campi: serve tenerlo qui (non solo locale
        // dentro BuildLayout) per poterne leggere la dimensione preferita alla
        // fine del costruttore, quando tutta la visibilita' dei campi e' ormai
        // decisa (es. il gruppo tipo cloud nascosto in Modifica), e ridimensionare
        // la finestra di conseguenza (vedi FormSizing.FitToContent in fondo).
        private FlowLayoutPanel _rootLayout;
        private bool _remoteConfiguredInRclone; // true se il remote esiste gia' in rclone (o e' appena stato creato)

        // --- sezione remote ---
        private readonly ComboBox _cboRemote = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Width = 260 };
        private readonly TextBox _txtDisplayName = new TextBox { Width = 260 };
        private readonly Label _lblRemoteStatus = new Label { AutoSize = true, ForeColor = Color.DarkGreen };
        private readonly Label _lblRemoteValidation = new Label { AutoSize = true, ForeColor = Color.DarkRed, Visible = false };

        // --- sezione tipo di cloud + credenziali (solo per remote nuovi) ---
        private readonly GroupBox _grpCloudType = new GroupBox { Width = 500, AutoSize = true };
        private readonly ComboBox _cboCloudType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly Label _lblOauthHint = new Label { AutoSize = false, Width = 400, Height = 34, ForeColor = Color.Gray };
        private readonly Panel _pnlCredentials = new Panel { AutoSize = true, Width = 470 };
        private readonly Button _btnConfigure = new Button { Width = 180 };

        // campi webdav
        private readonly TextBox _webdavUrl = new TextBox { Width = 260 };
        private readonly ComboBox _webdavVendor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
        private readonly TextBox _webdavUser = new TextBox { Width = 180 };
        private readonly TextBox _webdavPass = new TextBox { Width = 180, UseSystemPasswordChar = true };

        // campi sftp
        private readonly TextBox _sftpHost = new TextBox { Width = 180 };
        private readonly TextBox _sftpPort = new TextBox { Width = 60, Text = "22" };
        private readonly TextBox _sftpUser = new TextBox { Width = 180 };
        private readonly TextBox _sftpPass = new TextBox { Width = 180, UseSystemPasswordChar = true };

        // campi ftp
        private readonly TextBox _ftpHost = new TextBox { Width = 180 };
        private readonly TextBox _ftpPort = new TextBox { Width = 60, Text = "21" };
        private readonly TextBox _ftpUser = new TextBox { Width = 180 };
        private readonly TextBox _ftpPass = new TextBox { Width = 180, UseSystemPasswordChar = true };
        private readonly CheckBox _ftpExplicitTls = new CheckBox { AutoSize = true };
        private readonly CheckBox _ftpNoCheckCert = new CheckBox { AutoSize = true };

        // campi s3
        private readonly ComboBox _s3Provider = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
        private readonly TextBox _s3Key = new TextBox { Width = 180 };
        private readonly TextBox _s3Secret = new TextBox { Width = 180, UseSystemPasswordChar = true };
        private readonly TextBox _s3Endpoint = new TextBox { Width = 180 };
        private readonly TextBox _s3Region = new TextBox { Width = 100, Text = "eu-west-1" };

        // --- sezione montaggio ---
        private readonly RadioButton _rbDriveLetter = new RadioButton { Checked = true };
        private readonly RadioButton _rbFolder = new RadioButton();
        private readonly ComboBox _cboDriveLetter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
        private readonly TextBox _txtFolderPath = new TextBox { Width = 260, Text = @"C:\Mount\MioDisco" };
        private readonly Label _lblMountPoint = new Label { AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
        // Larghezza fissa esplicita, altezza calcolata a mano misurando il testo reale
        // (vedi RefreshMountPointWarning): affidarsi ad AutoSize+MaximumSize dentro una
        // cella di TableLayoutPanel che occupa piu' colonne si e' rivelato inaffidabile
        // (il testo restava troncato su una riga sola invece di andare a capo).
        private readonly Label _lblMountPointWarning = new Label
        {
            AutoSize = false,
            Width = 440,
            Height = 0,
            ForeColor = Color.DarkOrange,
            TextAlign = ContentAlignment.TopLeft,
            Visible = false,
        };

        private readonly ComboBox _cboPreset = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly Button _btnPersonalizza = new Button { Width = 130 };

        // Voce speciale aggiunta in fondo all'elenco preset (vedi RefreshPresetList):
        // non e' un preset vero salvato in presets.json. Compare selezionata quando
        // il mount ha opzioni personalizzate (UsesPreset false), cosi' l'elenco non
        // mostra mai un nome di preset fuorviante. "Salva come nuova" (nella finestra
        // "Personalizza") non permette di usare questo stesso nome, per evitare
        // l'ambiguita' con un preset vero chiamato cosi'.
        public const string PersonalizedSentinelName = "Personalizzato";

        // Opzioni attualmente in vigore per questo mount: quelle del preset scelto
        // nell'elenco, oppure (se _usingCustomOptions e' true) quelle personalizzate
        // impostate tramite "Personalizza", indipendenti da qualunque preset con nome.
        private List<string> _selectedOptions = new List<string>();

        // True se l'utente ha personalizzato i parametri tramite "Personalizza" (senza
        // salvarli come nuovo preset con nome): in quel caso l'elenco preset mostra la
        // voce speciale PersonalizedSentinelName, non un preset vero.
        private bool _usingCustomOptions;

        // Mostrata quando _usingCustomOptions e' true: rinforza visivamente il fatto
        // che il mount non sta usando nessun preset con nome (la voce speciale
        // nell'elenco lo dice gia', ma qui e' impossibile non notarlo).
        private readonly Label _lblCustomOptionsNotice = new Label
        {
            AutoSize = true,
            ForeColor = Color.DarkOrange,
            Visible = false,
        };

        // Tipo di cloud "vero" del mount: in modifica il selettore e' nascosto (non si
        // cambiano credenziali/tipo), quindi serve leggerlo da qui per preservarlo
        // in TryAccept() (altrimenti finirebbe azzerato ad ogni modifica).
        private string _existingCloudType = "";
        private readonly CheckBox _chkNetworkMode = new CheckBox { AutoSize = true };
        private readonly TextBox _txtNotes = new TextBox { Multiline = true, Height = 50, Width = 400, ScrollBars = ScrollBars.Vertical };
        private readonly CheckBox _chkAutoStart = new CheckBox { AutoSize = true };

        private readonly Button _btnOk = new Button { Width = 90 };
        private readonly Button _btnCancel = new Button { Width = 90 };

        public MountEntry Result { get; private set; }

        public MountEditForm(MountEntry existing, IEnumerable<string> availableRemoteNames,
            string rcloneExePath, List<MountPreset> presets, string presetsJsonPath)
        {
            AppIcon.Apply(this);
            _rcloneExePath = rcloneExePath;
            _presets = presets;
            _presetsJsonPath = presetsJsonPath;
            _availableRemoteNames = new HashSet<string>(availableRemoteNames, StringComparer.OrdinalIgnoreCase);
            _remoteConfiguredInRclone = existing != null; // se stiamo modificando, il remote esiste gia'

            Text = existing == null ? Lang.Get("mountedit.title.new") : Lang.Get("mountedit.title.edit", existing.RemoteName);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScroll = true;
            MinimumSize = new Size(540, 420);
            Font = new Font("Segoe UI", 9f);

            PopulateStaticLists();
            BuildLayout();
            WireEvents();
            RefreshPresetList(); // popola subito l'elenco preset (mostra sempre tutti, nessun filtro)

            if (existing != null)
            {
                FillFromExisting(existing);
                _cboRemote.Enabled = false;
                _grpCloudType.Visible = false; // credenziali e tipo non si toccano in modifica
                _lblRemoteStatus.Text = string.IsNullOrEmpty(existing.CloudType)
                    ? Lang.Get("mountedit.remote.alreadyconfigured")
                    : Lang.Get("mountedit.remote.alreadyconfigured.type", existing.CloudType);
            }
            else
            {
                _cboRemote.Items.AddRange(_availableRemoteNames.ToArray());
                RefreshRemoteMode();
            }

            RefreshCloudFields();
            RefreshMountKind();
            RefreshSelectedOptions();
            UpdateOkEnabled();

            // Dimensiona la finestra sul contenuto vero, ora che tutta la visibilita'
            // dei campi e' decisa (es. il gruppo tipo cloud nascosto in Modifica
            // rende la finestra piu' bassa che in Nuovo): stessa MinimumSize/
            // AutoScroll di sempre, quindi restano identici il ridimensionamento
            // manuale e l'eventuale comparsa della barra di scorrimento se il
            // contenuto e' comunque piu' alto dello schermo disponibile.
            FormSizing.FitToContent(this, _rootLayout);
        }

        // ---------------------------------------------------------------
        // Costruzione layout
        // ---------------------------------------------------------------

        private void PopulateStaticLists()
        {
            _cboCloudType.Items.AddRange(new object[]
            {
                new ComboItem("drive", Lang.Get("mountedit.cloud.drive")),
                new ComboItem("onedrive", Lang.Get("mountedit.cloud.onedrive")),
                new ComboItem("dropbox", Lang.Get("mountedit.cloud.dropbox")),
                new ComboItem("webdav", Lang.Get("mountedit.cloud.webdav")),
                new ComboItem("sftp", Lang.Get("mountedit.cloud.sftp")),
                new ComboItem("ftp", Lang.Get("mountedit.cloud.ftp")),
                new ComboItem("s3", Lang.Get("mountedit.cloud.s3")),
            });
            _cboCloudType.SelectedIndex = 0;

            _webdavVendor.Items.AddRange(new object[] { "nextcloud", "owncloud", "other" });
            _webdavVendor.SelectedIndex = 0;

            _s3Provider.Items.AddRange(new object[] { "AWS", "Other" });
            _s3Provider.SelectedIndex = 0;

            foreach (var letter in GetDriveLetterOptions())
                _cboDriveLetter.Items.Add(letter);
            if (_cboDriveLetter.Items.Count > 0) _cboDriveLetter.SelectedIndex = 0;

            // L'elenco preset viene popolato una sola volta, subito dopo, da
            // RefreshPresetList() nel costruttore: farlo anche qui duplicherebbe
            // il lavoro (e senza la voce speciale "Personalizzato" che solo
            // RefreshPresetList() aggiunge).

            _grpCloudType.Text = Lang.Get("mountedit.group.cloudtype");
            _lblOauthHint.Text = Lang.Get("mountedit.oauth.hint");
            _btnConfigure.Text = Lang.Get("mountedit.button.configure");
            _ftpExplicitTls.Text = Lang.Get("mountedit.ftp.explicittls");
            _ftpNoCheckCert.Text = Lang.Get("mountedit.ftp.nocheckcert");
            _rbDriveLetter.Text = Lang.Get("mountedit.mount.driveletter");
            _rbFolder.Text = Lang.Get("mountedit.mount.folder");
            _lblMountPoint.Text = Lang.Get("mountedit.mount.driveletter");
            _chkNetworkMode.Text = Lang.Get("mountedit.mount.networkmode");
            _btnPersonalizza.Text = Lang.Get("mountedit.button.personalizza");
            _chkAutoStart.Text = Lang.Get("mountedit.mount.autostart");
            _btnOk.Text = Lang.Get("common.ok");
            _btnCancel.Text = Lang.Get("common.cancel");
        }

        private void BuildLayout()
        {
            var root = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = false,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(12),
                Dock = DockStyle.Top,
            };

            // ---- gruppo remote ----
            var grpRemote = new GroupBox { Text = Lang.Get("mountedit.group.rclone"), Width = 500, AutoSize = true };
            var remoteLayout = SimpleFieldLayout();
            AddField(remoteLayout, Lang.Get("mountedit.field.remoteid"), _cboRemote);
            AddField(remoteLayout, Lang.Get("mountedit.field.displayname"), _txtDisplayName);
            AddFullWidthRow(remoteLayout, _lblRemoteValidation);
            AddFullWidthRow(remoteLayout, _lblRemoteStatus);
            grpRemote.Controls.Add(remoteLayout);
            remoteLayout.Location = new Point(12, 22);
            root.Controls.Add(grpRemote);

            // ---- gruppo tipo cloud + credenziali ----
            var cloudLayout = SimpleFieldLayout();
            AddField(cloudLayout, Lang.Get("mountedit.field.service"), _cboCloudType);
            AddFullWidthRow(cloudLayout, _lblOauthHint);
            AddFullWidthRow(cloudLayout, _pnlCredentials);

            BuildCredentialPanels();

            var configureRow = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            configureRow.Controls.Add(_btnConfigure);
            AddFullWidthRow(cloudLayout, configureRow);

            _grpCloudType.Controls.Add(cloudLayout);
            cloudLayout.Location = new Point(12, 22);
            root.Controls.Add(_grpCloudType);

            // ---- gruppo montaggio ----
            var grpMount = new GroupBox { Text = Lang.Get("mountedit.group.mount"), Width = 500, AutoSize = true };
            var mountLayout = SimpleFieldLayout();

            var kindRow = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            kindRow.Controls.Add(_rbDriveLetter);
            kindRow.Controls.Add(_rbFolder);
            AddFullWidthRow(mountLayout, kindRow);

            int mpRow = mountLayout.RowCount;
            mountLayout.RowCount++;
            mountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mountLayout.Controls.Add(_lblMountPoint, 0, mpRow);
            _cboDriveLetter.Margin = new Padding(3);
            _txtFolderPath.Margin = new Padding(3);
            mountLayout.Controls.Add(_cboDriveLetter, 1, mpRow);
            mountLayout.Controls.Add(_txtFolderPath, 1, mpRow);
            AddFullWidthRow(mountLayout, _lblMountPointWarning);

            AddFullWidthRow(mountLayout, _chkNetworkMode);

            var presetRow = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            presetRow.Controls.Add(_cboPreset);
            presetRow.Controls.Add(_btnPersonalizza);
            AddField(mountLayout, Lang.Get("mountedit.field.preset"), presetRow);
            AddFullWidthRow(mountLayout, _lblCustomOptionsNotice);

            AddStackedField(mountLayout, Lang.Get("mountedit.field.notes"), _txtNotes);
            AddFullWidthRow(mountLayout, _chkAutoStart);

            grpMount.Controls.Add(mountLayout);
            mountLayout.Location = new Point(12, 22);
            root.Controls.Add(grpMount);

            // ---- pulsanti OK/Annulla ----
            var buttonRow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 8, 0, 0),
            };
            _btnCancel.DialogResult = DialogResult.Cancel;
            buttonRow.Controls.Add(_btnCancel);
            buttonRow.Controls.Add(_btnOk);
            root.Controls.Add(buttonRow);

            Controls.Add(root);
            _rootLayout = root;
            AcceptButton = null; // evita OK accidentale con Invio nei campi testo
            CancelButton = _btnCancel;
        }

        private static TableLayoutPanel SimpleFieldLayout()
        {
            var t = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Width = 470 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return t;
        }

        /// <summary>
        /// Come AddField, ma etichetta sopra e controllo sotto (entrambi a piena
        /// larghezza, allineati a sinistra): usato per campi multilinea come le
        /// Note, dove tenere l'etichetta a fianco lascia troppo spazio vuoto.
        /// </summary>
        private static void AddStackedField(TableLayoutPanel layout, string label, Control control)
        {
            int labelRow = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var lbl = new Label { Text = label, AutoSize = true, Margin = new Padding(3, 6, 3, 0) };
            layout.Controls.Add(lbl, 0, labelRow);
            layout.SetColumnSpan(lbl, 2);

            int controlRow = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Margin = new Padding(3, 0, 3, 3);
            control.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            layout.Controls.Add(control, 0, controlRow);
            layout.SetColumnSpan(control, 2);
        }

        private static Label AddField(TableLayoutPanel layout, string label, Control control)
        {
            int row = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var lbl = new Label { Text = label, AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
            layout.Controls.Add(lbl, 0, row);
            control.Margin = new Padding(3);
            layout.Controls.Add(control, 1, row);
            return lbl;
        }

        /// <summary>
        /// Aggiunge un controllo su una riga propria, occupando entrambe le colonne.
        /// Usa sempre questo (mai layout.Controls.Add(control) diretto) per i controlli
        /// senza etichetta: un'aggiunta "non posizionata" non fa avanzare RowCount e
        /// puo' finire nella stessa cella di una riga aggiunta dopo con AddField,
        /// mescolando l'ordine visivo dei campi.
        /// </summary>
        private static void AddFullWidthRow(TableLayoutPanel layout, Control control)
        {
            int row = layout.RowCount;
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Margin = new Padding(3);
            layout.Controls.Add(control, 0, row);
            layout.SetColumnSpan(control, 2);
        }

        private void BuildCredentialPanels()
        {
            int y = 0;

            var webdavPanel = NewSubPanel("webdav", ref y);
            AddSubField(webdavPanel, Lang.Get("mountedit.field.webdavurl"), _webdavUrl);
            AddSubField(webdavPanel, Lang.Get("mountedit.field.vendor"), _webdavVendor);
            AddSubField(webdavPanel, Lang.Get("mountedit.field.user"), _webdavUser);
            AddSubField(webdavPanel, Lang.Get("mountedit.field.password"), _webdavPass);

            var sftpPanel = NewSubPanel("sftp", ref y);
            AddSubField(sftpPanel, Lang.Get("mountedit.field.host"), _sftpHost);
            AddSubField(sftpPanel, Lang.Get("mountedit.field.port"), _sftpPort);
            AddSubField(sftpPanel, Lang.Get("mountedit.field.user"), _sftpUser);
            AddSubField(sftpPanel, Lang.Get("mountedit.field.password"), _sftpPass);

            var ftpPanel = NewSubPanel("ftp", ref y);
            AddSubField(ftpPanel, Lang.Get("mountedit.field.host"), _ftpHost);
            AddSubField(ftpPanel, Lang.Get("mountedit.field.port"), _ftpPort);
            AddSubField(ftpPanel, Lang.Get("mountedit.field.user"), _ftpUser);
            AddSubField(ftpPanel, Lang.Get("mountedit.field.password"), _ftpPass);
            AddFullWidthRow(ftpPanel, _ftpExplicitTls);
            AddFullWidthRow(ftpPanel, _ftpNoCheckCert);

            var s3Panel = NewSubPanel("s3", ref y);
            AddSubField(s3Panel, Lang.Get("mountedit.field.provider"), _s3Provider);
            AddSubField(s3Panel, Lang.Get("mountedit.field.accesskey"), _s3Key);
            AddSubField(s3Panel, Lang.Get("mountedit.field.secretkey"), _s3Secret);
            AddSubField(s3Panel, Lang.Get("mountedit.field.endpoint"), _s3Endpoint);
            AddSubField(s3Panel, Lang.Get("mountedit.field.region"), _s3Region);

            _credentialPanels["webdav"] = webdavPanel;
            _credentialPanels["sftp"] = sftpPanel;
            _credentialPanels["ftp"] = ftpPanel;
            _credentialPanels["s3"] = s3Panel;
        }

        private readonly Dictionary<string, TableLayoutPanel> _credentialPanels = new Dictionary<string, TableLayoutPanel>();

        private TableLayoutPanel NewSubPanel(string key, ref int y)
        {
            var t = SimpleFieldLayout();
            t.Visible = false;
            _pnlCredentials.Controls.Add(t);
            t.Location = new Point(0, y);
            return t;
        }

        private static void AddSubField(TableLayoutPanel layout, string label, Control control)
        {
            AddField(layout, label, control);
        }

        // ---------------------------------------------------------------
        // Comportamento dinamico
        // ---------------------------------------------------------------

        private void WireEvents()
        {
            _cboRemote.TextChanged += (s, e) => RefreshRemoteMode();
            _cboCloudType.SelectedIndexChanged += (s, e) => { RefreshCloudFields(); MarkNotConfiguredYet(); };
            _rbDriveLetter.CheckedChanged += (s, e) => RefreshMountKind();
            _cboDriveLetter.SelectedIndexChanged += (s, e) => RefreshMountPointWarning();
            _txtFolderPath.TextChanged += (s, e) => RefreshMountPointWarning();
            _ftpExplicitTls.CheckedChanged += (s, e) => RefreshFtpTlsFields();
            _cboPreset.SelectedIndexChanged += (s, e) => RefreshSelectedOptions();
            _btnPersonalizza.Click += (s, e) => OpenPersonalizza();
            _btnConfigure.Click += (s, e) => ConfigureInRclone();
            _btnOk.Click += (s, e) => TryAccept();
        }

        private void RefreshRemoteMode()
        {
            string text = _cboRemote.Text.Trim();
            bool isExisting = _availableRemoteNames.Contains(text);
            _remoteConfiguredInRclone = isExisting;
            _grpCloudType.Visible = !isExisting && text.Length > 0;
            _lblRemoteStatus.Text = isExisting ? Lang.Get("mountedit.remote.willusesame") : "";

            string validationError;
            RcloneNameValidator.IsValid(text, out validationError);
            _lblRemoteValidation.Visible = text.Length > 0 && !string.IsNullOrEmpty(validationError);
            _lblRemoteValidation.Text = _lblRemoteValidation.Visible ? validationError : "";

            UpdateOkEnabled();
        }

        private bool IsRemoteNameValid()
        {
            string error;
            string text = _cboRemote.Text.Trim();
            return text.Length > 0 && RcloneNameValidator.IsValid(text, out error);
        }

        private void MarkNotConfiguredYet()
        {
            if (!_grpCloudType.Visible) return;
            _remoteConfiguredInRclone = false;
            _lblRemoteStatus.Text = "";
            UpdateOkEnabled();
        }

        private void RefreshCloudFields()
        {
            var item = (ComboItem)_cboCloudType.SelectedItem;
            string type = item != null ? item.Value : "drive";
            bool isOauth = (type == "drive" || type == "onedrive" || type == "dropbox");

            _lblOauthHint.Visible = isOauth;
            foreach (var kv in _credentialPanels) kv.Value.Visible = false;
            if (!isOauth && _credentialPanels.ContainsKey(type)) _credentialPanels[type].Visible = true;

            _btnConfigure.Text = isOauth ? Lang.Get("mountedit.button.login") : Lang.Get("mountedit.button.configure");
        }

        private void RefreshMountKind()
        {
            bool isDrive = _rbDriveLetter.Checked;
            _lblMountPoint.Text = isDrive ? Lang.Get("mountedit.mount.driveletter") : Lang.Get("mountedit.mount.folder");
            _cboDriveLetter.Visible = isDrive;
            _txtFolderPath.Visible = !isDrive;
            _chkNetworkMode.Visible = isDrive;
            if (!isDrive) _chkNetworkMode.Checked = false;
            RefreshMountPointWarning();
        }

        /// <summary>
        /// Avviso non bloccante (non impedisce mai OK): se la lettera scelta e'
        /// gia' montata in questo momento, o se la cartella scelta esiste gia'.
        /// </summary>
        private void RefreshMountPointWarning()
        {
            if (_rbDriveLetter.Checked)
            {
                string letter = _cboDriveLetter.SelectedItem as string;
                bool mounted = false;
                if (!string.IsNullOrEmpty(letter))
                {
                    try
                    {
                        string root = letter.EndsWith(":") ? letter + "\\" : letter;
                        mounted = new DriveInfo(root).IsReady;
                    }
                    catch
                    {
                        mounted = false;
                    }
                }
                SetMountPointWarning(mounted ? Lang.Get("mountedit.warning.driveinuse") : null);
            }
            else
            {
                string path = _txtFolderPath.Text.Trim();
                bool exists = !string.IsNullOrEmpty(path) && Directory.Exists(path);
                SetMountPointWarning(exists ? Lang.Get("mountedit.warning.folderexists") : null);
            }
        }

        /// <summary>
        /// Imposta il testo dell'avviso e ne calcola l'altezza misurando il testo
        /// vero (a questa larghezza, con lo stesso font), invece di affidarsi al
        /// ridimensionamento automatico di WinForms: garantisce che il testo vada
        /// sempre a capo per intero, qualunque sia la sua lunghezza nelle 8 lingue.
        /// </summary>
        private void SetMountPointWarning(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                _lblMountPointWarning.Visible = false;
                _lblMountPointWarning.Text = "";
                _lblMountPointWarning.Height = 0;
                return;
            }

            _lblMountPointWarning.Text = text;
            var measured = TextRenderer.MeasureText(text, _lblMountPointWarning.Font,
                new Size(_lblMountPointWarning.Width, int.MaxValue), TextFormatFlags.WordBreak);
            _lblMountPointWarning.Height = measured.Height + 4;
            _lblMountPointWarning.Visible = true;
        }

        private void RefreshFtpTlsFields()
        {
            _ftpNoCheckCert.Enabled = _ftpExplicitTls.Checked;
            if (!_ftpExplicitTls.Checked) _ftpNoCheckCert.Checked = false;
        }

        /// <summary>
        /// Ripopola l'elenco a discesa dei preset con TUTTI quelli disponibili,
        /// senza alcun filtro per tipo di cloud: l'utente decide da solo quale
        /// preset usare, anche se pensato per un provider diverso (es. puo'
        /// scegliere "OneDrive — ottimizzato" anche per un mount Dropbox).
        /// </summary>
        private void RefreshPresetList()
        {
            string previouslySelected = _cboPreset.SelectedItem as string;

            _cboPreset.Items.Clear();
            foreach (var p in _presets)
                _cboPreset.Items.Add(p.Name);
            _cboPreset.Items.Add(PersonalizedSentinelName);

            if (previouslySelected != null && _cboPreset.Items.Contains(previouslySelected))
                _cboPreset.SelectedItem = previouslySelected;
            else if (_cboPreset.Items.Count > 0)
                _cboPreset.SelectedIndex = 0;
        }

        /// <summary>
        /// Aggiorna l'elenco interno delle opzioni in base al preset appena scelto,
        /// leggendole da presets.json. Scegliere un preset dall'elenco annulla
        /// qualunque personalizzazione precedente fatta con "Personalizza".
        /// </summary>
        private void RefreshSelectedOptions()
        {
            string selected = _cboPreset.SelectedItem as string;

            if (selected == PersonalizedSentinelName)
            {
                // La voce speciale non e' un preset da cui copiare valori: selezionarla
                // (che sia l'utente a mano, o il programma dopo "Personalizza"/al
                // caricamento di un mount con opzioni personalizzate) non deve MAI
                // azzerare _selectedOptions gia' impostato altrove, altrimenti si
                // perderebbero proprio le impostazioni che questa voce rappresenta.
                _usingCustomOptions = true;
                RefreshCustomOptionsNotice();
                return;
            }

            var preset = _presets.FirstOrDefault(p => p.Name == selected);
            _selectedOptions = preset != null && preset.Options != null
                ? new List<string>(preset.Options)
                : new List<string>();
            _usingCustomOptions = false;
            RefreshCustomOptionsNotice();
        }

        private void RefreshCustomOptionsNotice()
        {
            _lblCustomOptionsNotice.Visible = _usingCustomOptions;
            if (_usingCustomOptions) _lblCustomOptionsNotice.Text = Lang.Get("mountedit.customoptions.notice");
        }

        /// <summary>
        /// Apre l'editor avanzato (tabella libera parametro/valore) partendo dalle
        /// opzioni attualmente in vigore. Se si conferma con OK, quelle diventano
        /// le opzioni personalizzate del mount (non piu' legate a nessun preset con
        /// nome); se si usa "Salva come nuova", diventano anche un preset vero e
        /// proprio in presets.json, e il mount torna a "usa un preset" su quello.
        /// </summary>
        private void OpenPersonalizza()
        {
            using (var dlg = new MountAdvancedParamsForm(_selectedOptions, _presets, _presetsJsonPath))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                if (!string.IsNullOrEmpty(dlg.SavedAsPresetName))
                {
                    // Salvato come nuovo preset: l'elenco a discesa lo mostra e lo
                    // seleziona, il mount torna a "usa un preset" su quello.
                    RefreshPresetList();
                    if (_cboPreset.Items.Contains(dlg.SavedAsPresetName))
                        _cboPreset.SelectedItem = dlg.SavedAsPresetName; // fa scattare RefreshSelectedOptions()
                }
                else
                {
                    // Opzioni personalizzate senza nome: si imposta lo stato PRIMA di
                    // selezionare la voce speciale, cosi' RefreshSelectedOptions() (che
                    // scatta selezionandola) trova gia' tutto pronto e non lo tocca.
                    _selectedOptions = dlg.ResultOptions ?? new List<string>();
                    _usingCustomOptions = true;
                    if (_cboPreset.Items.Contains(PersonalizedSentinelName))
                        _cboPreset.SelectedItem = PersonalizedSentinelName;
                    RefreshCustomOptionsNotice();
                }
            }
        }

        private void FillFromExisting(MountEntry e)
        {
            _cboRemote.Text = e.RemoteName;
            _txtDisplayName.Text = e.DisplayName;
            _rbFolder.Checked = e.MountKind == "folder";
            _rbDriveLetter.Checked = e.MountKind != "folder";
            if (e.MountKind == "folder") _txtFolderPath.Text = e.MountPoint;
            else if (_cboDriveLetter.Items.Contains(e.MountPoint)) _cboDriveLetter.SelectedItem = e.MountPoint;

            _existingCloudType = e.CloudType ?? "";
            if (e.UsesPreset && !string.IsNullOrEmpty(e.PresetName) && _cboPreset.Items.Contains(e.PresetName))
            {
                _cboPreset.SelectedItem = e.PresetName; // fa scattare RefreshSelectedOptions()
            }
            else if (!e.UsesPreset && e.Options != null)
            {
                // Mount con opzioni personalizzate: si imposta lo stato PRIMA di
                // selezionare la voce speciale "Personalizzato", cosi' non si perdono
                // (RefreshSelectedOptions(), che scatta selezionandola, le lascia stare).
                _selectedOptions = new List<string>(e.Options);
                _usingCustomOptions = true;
                if (_cboPreset.Items.Contains(PersonalizedSentinelName))
                    _cboPreset.SelectedItem = PersonalizedSentinelName;
                RefreshCustomOptionsNotice();
            }
            else
            {
                // Il preset che usava non esiste piu' in presets.json: si mostra il primo
                // preset disponibile come riferimento provvisorio, senza alterare nulla
                // finche' non si preme OK.
                if (_cboPreset.Items.Count > 0) _cboPreset.SelectedIndex = 0;
            }

            _chkNetworkMode.Checked = e.NetworkMode;
            _txtNotes.Text = e.Notes;
            _chkAutoStart.Checked = e.AutoStartAtLogin;
        }

        private void UpdateOkEnabled()
        {
            _btnOk.Enabled = _remoteConfiguredInRclone && IsRemoteNameValid();
        }

        // ---------------------------------------------------------------
        // Configurazione/login in rclone
        // ---------------------------------------------------------------

        private void ConfigureInRclone()
        {
            string name = _cboRemote.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.needname"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nameError;
            if (!RcloneNameValidator.IsValid(name, out nameError))
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.invalidname", nameError), Lang.Get("common.invaliddata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = (ComboItem)_cboCloudType.SelectedItem;
            string type = item.Value;

            try
            {
                string args;

                if (type == "drive" || type == "onedrive" || type == "dropbox")
                    args = RcloneConfig.BuildOAuthArgs(name, type);
                else if (type == "webdav")
                    args = RcloneConfig.BuildWebdavArgs(_rcloneExePath, name,
                        _webdavUrl.Text.Trim(), (string)_webdavVendor.SelectedItem, _webdavUser.Text.Trim(), _webdavPass.Text);
                else if (type == "sftp")
                    args = RcloneConfig.BuildSftpArgs(_rcloneExePath, name,
                        _sftpHost.Text.Trim(), string.IsNullOrEmpty(_sftpPort.Text) ? "22" : _sftpPort.Text.Trim(),
                        _sftpUser.Text.Trim(), _sftpPass.Text);
                else if (type == "ftp")
                    args = RcloneConfig.BuildFtpArgs(_rcloneExePath, name,
                        _ftpHost.Text.Trim(), string.IsNullOrEmpty(_ftpPort.Text) ? "21" : _ftpPort.Text.Trim(),
                        _ftpUser.Text.Trim(), _ftpPass.Text, _ftpExplicitTls.Checked, _ftpNoCheckCert.Checked);
                else // s3
                    args = RcloneConfig.BuildS3Args(name, (string)_s3Provider.SelectedItem,
                        _s3Key.Text.Trim(), _s3Secret.Text, _s3Endpoint.Text.Trim(),
                        string.IsNullOrEmpty(_s3Region.Text) ? "eu-west-1" : _s3Region.Text.Trim());

                // Sempre interattivo e visibile: alcuni backend (anche non OAuth) possono
                // comunque fare domande extra di conferma durante "config create".
                RcloneConfig.RunInteractive(_rcloneExePath, args);

                var remotesNow = MountStore.GetRcloneRemotes(_rcloneExePath);
                bool created = remotesNow.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                _remoteConfiguredInRclone = created;
                _lblRemoteStatus.ForeColor = created ? Color.DarkGreen : Color.DarkRed;
                _lblRemoteStatus.Text = created ? Lang.Get("mountedit.remote.configured") : Lang.Get("mountedit.remote.notcreated");
                UpdateOkEnabled();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.configurefailed", ex.Message),
                    Lang.Get("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Conferma
        // ---------------------------------------------------------------

        private void TryAccept()
        {
            string remoteName = _cboRemote.Text.Trim();
            if (string.IsNullOrEmpty(remoteName))
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.selectname"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nameError;
            if (!RcloneNameValidator.IsValid(remoteName, out nameError))
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.invalidname", nameError), Lang.Get("common.invaliddata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_remoteConfiguredInRclone)
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.configurefirst"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isDrive = _rbDriveLetter.Checked;
            string mountPoint = isDrive ? (string)_cboDriveLetter.SelectedItem : _txtFolderPath.Text.Trim();
            if (string.IsNullOrEmpty(mountPoint))
            {
                MessageBox.Show(this, Lang.Get("mountedit.error.needmountpoint"), Lang.Get("common.missingdata"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = (ComboItem)_cboCloudType.SelectedItem;
            string presetName = _cboPreset.SelectedItem != null ? _cboPreset.SelectedItem.ToString() : "";

            Result = new MountEntry
            {
                RemoteName = remoteName,
                DisplayName = string.IsNullOrWhiteSpace(_txtDisplayName.Text) ? remoteName : _txtDisplayName.Text.Trim(),
                CloudType = _grpCloudType.Visible && item != null ? item.Value : _existingCloudType,
                MountKind = isDrive ? "drive" : "folder",
                MountPoint = mountPoint,
                NetworkMode = _chkNetworkMode.Checked,
                Notes = _txtNotes.Text.Trim(),
                AutoStartAtLogin = _chkAutoStart.Checked,
                // Se le opzioni sono state personalizzate con "Personalizza" (senza
                // salvarle come nuovo preset con nome), si salva l'elenco libero; se
                // invece e' selezionato un preset dell'elenco, si salva solo il suo nome:
                // le opzioni si leggono da presets.json al momento del montaggio.
                UsesPreset = !_usingCustomOptions,
                PresetName = !_usingCustomOptions ? presetName : null,
                Options = _usingCustomOptions ? _selectedOptions : null,
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        // ---------------------------------------------------------------
        // Utilita'
        // ---------------------------------------------------------------

        /// <summary>
        /// Elenca TUTTE le lettere D-Z, senza escludere quelle gia' montate:
        /// altrimenti, modificando un mount la cui lettera e' attiva in quel
        /// momento, la sua stessa lettera sparirebbe dall'elenco (bug reale
        /// riscontrato: dopo OK non era piu' possibile nemmeno smontarla,
        /// perche' non risultava piu' associata a quella voce). L'eventuale
        /// conflitto viene segnalato a parte con un'etichetta di avviso non
        /// bloccante (vedi RefreshMountPointWarning), non impedendo la scelta.
        /// </summary>
        private static List<string> GetDriveLetterOptions()
        {
            var all = new List<string>();
            for (char c = 'D'; c <= 'Z'; c++) all.Add(c + ":");
            return all;
        }

        private class ComboItem
        {
            public string Value;
            public string Label;
            public ComboItem(string value, string label) { Value = value; Label = label; }
            public override string ToString() { return Label; }
        }
    }
}
