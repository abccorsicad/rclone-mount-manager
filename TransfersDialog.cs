// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>Direzione di un trasferimento su un mount rclone (vedi CoreTransferItem.IsUpload
    /// in RcloneRcClient.cs per come viene dedotta da "dstFs", verificato sul sorgente rclone).</summary>
    public enum TransferDirection { Unknown, Upload, Download }

    /// <summary>Un singolo file in trasferimento (o in coda) su un mount, pronto per essere
    /// mostrato come riga figlia nell'albero.</summary>
    public class TransferItem
    {
        public string Name;
        public TransferDirection Direction;

        /// <summary>Percentuale 0-100 se calcolabile (core/stats fornisce bytes/size), altrimenti
        /// null (vfs/queue non la fornisce).</summary>
        public int? PercentageOrNull;

        /// <summary>true se il file e' solo in coda di upload (vfs/queue, non ancora "uploading")
        /// e non risulta attivo in core/stats.</summary>
        public bool IsQueuedOnly;
    }

    /// <summary>Stato calcolato per un singolo mount rclone attivo (riga padre + righe figlie).</summary>
    public class MountTransferStatus
    {
        public int Pid;
        public int Port;
        public string Remote;
        public string MountPoint;

        public bool RcReachable;
        public bool IsTransferring;
        public int? TransferCount;

        public List<TransferItem> Items = new List<TransferItem>();
    }

    /// <summary>
    /// Finestra "Trasferimenti in corso": mostra TUTTI i mount rclone attivi in questo
    /// momento (rilevati da ProcessDetector.DetectRunningInstancesWithRc, comunque siano
    /// stati avviati — non solo da questo programma), aggiornata ogni 2 secondi. Un
    /// DataGridView disegnato come "albero" a due livelli (nessun TreeView multi-colonna
    /// nativo in WinForms, niente librerie esterne): riga padre = mount, righe figlie =
    /// singoli file in transito con freccia ↑/↓ e percentuale se disponibile.
    ///
    /// Logica di rilevamento (discussa a lungo con l'utente, verificata con test reali su
    /// un mount --direct-io e leggendo il sorgente rclone stesso, non solo la
    /// documentazione RC):
    ///   1) core/stats (globale al processo, array "transferring") — cattura anche i
    ///      mount con --vfs-cache-mode off/--direct-io, dato che scrivono comunque in modo
    ///      sequenziale verso il cloud. Un elemento resta nell'array anche per un po' DOPO
    ///      che rclone lo ha gia' completato (rimosso solo piu' tardi): si esclude tramite
    ///      CoreTransferItem.IsActive (basato su completed_at). La direzione e' dedotta da
    ///      dstFs (CoreTransferItem.IsUpload).
    ///   2) vfs/queue (solo per mount con cache VFS attiva) — aggiunge file non ancora
    ///      catturati da core/stats (es. ancora solo in coda), deduplicato per nome.
    /// Un mount risulta "in corso" se l'elenco unificato risultante non e' vuoto.
    ///
    /// Per questo, TUTTI i mount ora vengono avviati con --rc (non piu' solo quelli con
    /// cache attiva, vedi PerformMount in MainForm.cs): senza --rc un mount non avrebbe
    /// alcun endpoint da interrogare, restando invisibile a questa finestra.
    /// </summary>
    public class TransfersDialog : Form
    {
        private const int RefreshIntervalMs = 2000;

        /// <summary>Info associata a ogni riga (in Row.Tag) per distinguere padre/figlia e gestire l'espansione.</summary>
        private sealed class RowInfo
        {
            public bool IsParent;
            public string ExpandKey;
            public bool HasChildren;
        }

        private readonly DataGridView _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        };
        private readonly Label _statusLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
        };
        private readonly System.Windows.Forms.Timer _refreshTimer = new System.Windows.Forms.Timer { Interval = RefreshIntervalMs };
        private volatile bool _refreshInProgress;

        private DataGridViewTextBoxColumn _colExpand;
        private DataGridViewTextBoxColumn _colName;
        private DataGridViewTextBoxColumn _colMountPoint;
        private DataGridViewTextBoxColumn _colTransferring;
        private DataGridViewTextBoxColumn _colCount;

        // Stato di espansione per remote+mountpoint+pid, persistito fra un refresh e
        // l'altro (altrimenti ogni refresh a 2s ricostruirebbe le righe e richiuderebbe tutto).
        private readonly Dictionary<string, bool> _expandState = new Dictionary<string, bool>();

        private List<MountTransferStatus> _lastStatuses = new List<MountTransferStatus>();
        private string _lastDetectionError;

        public TransfersDialog()
        {
            AppIcon.Apply(this);
            Text = Lang.Get("mainform.button.transfers");
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(560, 320);
            ClientSize = new Size(760, 440);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);

            BuildLayout();

            Load += (s, e) => { BeginRefresh(); _refreshTimer.Start(); };
            _refreshTimer.Tick += (s, e) => BeginRefresh();
            FormClosed += (s, e) => _refreshTimer.Stop();
        }

        private void BuildLayout()
        {
            _statusLabel.Text = Lang.Get("transfers.waitingfirstupdate");
            TryEnableDoubleBuffering(_grid);

            _colExpand = new DataGridViewTextBoxColumn
            {
                Name = "colExpand",
                HeaderText = "",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 26,
                ReadOnly = true,
            };
            _colExpand.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _colName = new DataGridViewTextBoxColumn { Name = "colName", HeaderText = Lang.Get("transfers.column.name"), FillWeight = 34 };
            _colMountPoint = new DataGridViewTextBoxColumn { Name = "colMountPoint", HeaderText = Lang.Get("transfers.column.mountpoint"), FillWeight = 26 };
            _colTransferring = new DataGridViewTextBoxColumn { Name = "colTransferring", HeaderText = Lang.Get("transfers.column.inprogress"), FillWeight = 14 };
            _colCount = new DataGridViewTextBoxColumn { Name = "colCount", HeaderText = Lang.Get("transfers.column.countpercent"), FillWeight = 12 };

            _grid.Columns.AddRange(new DataGridViewColumn[] { _colExpand, _colName, _colMountPoint, _colTransferring, _colCount });
            _grid.CellClick += Grid_CellClick;

            // Dock: prima il pannello Fill, poi il Top (WinForms applica il Dock
            // nell'ordine inverso di aggiunta ai Controls per lo spazio rimanente).
            Controls.Add(_grid);
            Controls.Add(_statusLabel);
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count) return;
            var info = _grid.Rows[e.RowIndex].Tag as RowInfo;
            if (info == null || !info.IsParent || !info.HasChildren) return;

            bool current;
            _expandState.TryGetValue(info.ExpandKey, out current);
            _expandState[info.ExpandKey] = !current;

            // Ridisegna subito con gli ultimi dati noti, senza aspettare il prossimo
            // refresh ne' rifare le chiamate di rete.
            RenderStatuses(_lastStatuses, _lastDetectionError);
        }

        private static void TryEnableDoubleBuffering(Control control)
        {
            try
            {
                var prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (prop != null) prop.SetValue(control, true, null);
            }
            catch
            {
                // Puramente estetico (riduce lo sfarfallio sul refresh): se fallisce, nessun problema funzionale.
            }
        }

        private void BeginRefresh()
        {
            if (_refreshInProgress) return; // evita refresh sovrapposti se una chiamata RC e' lenta
            _refreshInProgress = true;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                List<MountTransferStatus> statuses;
                string detectionError = null;
                try
                {
                    statuses = CollectAll();
                }
                catch (Exception ex)
                {
                    statuses = new List<MountTransferStatus>();
                    detectionError = ex.Message;
                }

                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)(() =>
                    {
                        RenderStatuses(statuses, detectionError);
                        _refreshInProgress = false;
                    }));
                }
                catch (ObjectDisposedException)
                {
                    _refreshInProgress = false;
                }
                catch (InvalidOperationException)
                {
                    // handle della finestra non piu' valido (chiusura in corso)
                    _refreshInProgress = false;
                }
            });
        }

        /// <summary>
        /// Rileva ogni istanza rclone attiva con --rc e ne calcola lo stato dei
        /// trasferimenti, riusando le strutture RC gia' esistenti in questo progetto
        /// (RcloneRcClient.GetCoreStats/GetVfsStats/GetQueue) invece di duplicarle.
        /// </summary>
        private static List<MountTransferStatus> CollectAll()
        {
            var result = new List<MountTransferStatus>();
            var instances = ProcessDetector.DetectRunningInstancesWithRc();

            foreach (var instance in instances)
            {
                var status = new MountTransferStatus
                {
                    Pid = instance.Pid,
                    Port = instance.Port,
                    Remote = instance.Remote ?? "?",
                    MountPoint = instance.MountPoint ?? "?",
                };

                var core = RcloneRcClient.GetCoreStats(instance.Port);
                var vfsStats = RcloneRcClient.GetVfsStats(instance.Port);
                var vfsQueue = RcloneRcClient.GetQueue(instance.Port);

                ApplyTransferStatus(status, core, vfsStats, vfsQueue);
                result.Add(status);
            }

            return result;
        }

        /// <summary>Combina core/stats e vfs/queue in un unico elenco di file, deduplicato
        /// per nome (stessa logica gia' discussa e verificata con l'utente).</summary>
        private static void ApplyTransferStatus(MountTransferStatus status, CoreStatsInfo core, VfsStatsInfo vfsStats, List<VfsQueueItem> vfsQueue)
        {
            bool coreOk = core != null;
            bool vfsOk = vfsStats != null;

            status.RcReachable = coreOk || vfsOk;
            status.Items.Clear();

            if (!status.RcReachable)
            {
                status.IsTransferring = false;
                status.TransferCount = null;
                return;
            }

            var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (coreOk)
            {
                foreach (var item in core.ActiveTransferring)
                {
                    status.Items.Add(new TransferItem
                    {
                        Name = item.Name,
                        Direction = item.IsUpload ? TransferDirection.Upload : TransferDirection.Download,
                        PercentageOrNull = item.PercentageOrNull,
                        IsQueuedOnly = false,
                    });
                    seenNames.Add(item.Name);
                }
            }

            bool vfsTransferring = false;
            if (vfsQueue != null)
            {
                foreach (var q in vfsQueue)
                {
                    vfsTransferring = true;
                    if (seenNames.Contains(q.Name)) continue; // gia' presente via core/stats, evita il doppione
                    status.Items.Add(new TransferItem
                    {
                        Name = q.Name,
                        Direction = TransferDirection.Upload, // vfs/queue e' per definizione upload dalla cache al remoto
                        PercentageOrNull = null,               // l'API non fornisce una percentuale
                        IsQueuedOnly = !q.Uploading,
                    });
                    seenNames.Add(q.Name);
                }
            }

            // Se vfs/queue non risponde (o e' vuoto) ma vfs/stats segnala comunque upload
            // in corso (caso limite: risposta di vfs/queue persa ma vfs/stats no), contalo
            // comunque come attivita' anche se non abbiamo i nomi dei singoli file.
            int vfsFallbackCount = 0;
            if (!vfsTransferring && vfsOk && vfsStats.PendingCount > 0)
            {
                vfsFallbackCount = vfsStats.PendingCount;
                vfsTransferring = true;
            }

            status.IsTransferring = status.Items.Count > 0 || vfsTransferring;
            status.TransferCount = status.Items.Count > 0 ? status.Items.Count
                : (vfsTransferring ? vfsFallbackCount : 0);
        }

        private static string BuildExpandKey(MountTransferStatus status)
        {
            return status.Remote + "\u0001" + status.MountPoint + "\u0001" + status.Pid;
        }

        private void RenderStatuses(List<MountTransferStatus> statuses, string detectionError)
        {
            _lastStatuses = statuses;
            _lastDetectionError = detectionError;

            _grid.SuspendLayout();
            _grid.Rows.Clear();

            foreach (var status in statuses)
            {
                var key = BuildExpandKey(status);
                bool hasChildren = status.Items.Count > 0;
                bool expandedFlag;
                bool expanded = hasChildren && _expandState.TryGetValue(key, out expandedFlag) && expandedFlag;

                int parentIndex = _grid.Rows.Add();
                var parentRow = _grid.Rows[parentIndex];
                parentRow.Tag = new RowInfo { IsParent = true, ExpandKey = key, HasChildren = hasChildren };
                parentRow.DefaultCellStyle.Font = new Font(_grid.Font, FontStyle.Bold);

                parentRow.Cells[_colExpand.Index].Value = hasChildren ? (expanded ? "▼" : "▶") : "";
                parentRow.Cells[_colName.Index].Value = status.Remote;
                parentRow.Cells[_colMountPoint.Index].Value = status.MountPoint;

                if (!status.RcReachable)
                {
                    parentRow.Cells[_colTransferring.Index].Value = "?";
                    parentRow.Cells[_colCount.Index].Value = "-";
                }
                else
                {
                    parentRow.Cells[_colTransferring.Index].Value = status.IsTransferring ? Lang.Get("common.yes") : Lang.Get("common.no");
                    parentRow.Cells[_colCount.Index].Value = status.TransferCount.HasValue ? status.TransferCount.Value.ToString() : "-";
                }

                if (expanded)
                {
                    foreach (var item in status.Items)
                    {
                        int childIndex = _grid.Rows.Add();
                        var childRow = _grid.Rows[childIndex];
                        childRow.Tag = new RowInfo { IsParent = false };
                        childRow.DefaultCellStyle.ForeColor = SystemColors.GrayText;

                        string arrow = item.Direction == TransferDirection.Upload ? "↑"
                            : item.Direction == TransferDirection.Download ? "↓"
                            : "?";
                        string suffix = item.IsQueuedOnly ? "  " + Lang.Get("transfers.queued") : "";
                        childRow.Cells[_colName.Index].Value = "      " + arrow + "  " + item.Name + suffix;
                        childRow.Cells[_colCount.Index].Value = item.PercentageOrNull.HasValue
                            ? item.PercentageOrNull.Value + "%"
                            : (item.IsQueuedOnly ? Lang.Get("transfers.queued") : "");
                    }
                }
            }

            _grid.ResumeLayout();

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            if (detectionError != null)
            {
                _statusLabel.Text = Lang.Get("transfers.detectionerror", timestamp, detectionError);
            }
            else
            {
                _statusLabel.Text = statuses.Count == 0
                    ? Lang.Get("transfers.noinstances", timestamp)
                    : Lang.Get("transfers.instancesfound", statuses.Count, timestamp);
            }
        }
    }
}
