// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>Risultato di "vfs/stats" per un mount: quanto c'e' in coda, e dove
    /// rclone tiene la sua cache disco per quel mount (utile per ripulirla dopo).</summary>
    public class VfsStatsInfo
    {
        public int PendingCount;
        public string CachePath;
        public string CacheMetaPath;
    }

    /// <summary>Un elemento della coda di caricamento (da "vfs/queue"), documentato in
    /// vfs/rc.go: nessuna percentuale di avanzamento e' disponibile in questa API.</summary>
    public class VfsQueueItem
    {
        public string Name;
        public long Id;
        public long Size;
        public int Tries;
        public bool Uploading;
    }

    /// <summary>
    /// Un elemento dell'array "transferring" di "core/stats", cosi' come definito nel
    /// codice sorgente reale di rclone (fs/accounting/transfer.go, struct TransferSnapshot:
    /// Name, Size, Bytes, Checked, What, StartedAt, CompletedAt, Error, Group, SrcFs, DstFs
    /// — confermato leggendo il sorgente su GitHub, non solo la documentazione RC). A
    /// differenza di vfs/stats e vfs/queue (specifici della cache VFS), core/stats e'
    /// GLOBALE al processo rclone: cattura anche i trasferimenti di mount con
    /// --vfs-cache-mode off/--direct-io, che scrivono comunque in modo sequenziale verso
    /// il cloud (verificato con un test reale su un mount direct-io).
    ///
    /// Il campo decisivo per capire se e' ancora in corso e' "completed_at" (time.Time
    /// Go): un trasferimento che rclone ha gia' concluso (tr.Done() lo imposta a
    /// time.Now()) resta comunque nell'elenco "transferring" per un po' — rimosso solo
    /// piu' tardi da PruneTransfers() — quindi la sola presenza nell'array NON basta per
    /// dire "in corso": va controllato se completed_at e' ancora il valore zero di Go
    /// ("0001-01-01T00:00:00Z", mai impostato) oppure una data reale (gia' concluso).
    ///
    /// Direzione (upload/download): dedotta da "dstFs", confermato leggendo tre punti del
    /// sorgente rclone che chiamano NewTransfer/operations.Copy: una LETTURA dal mount
    /// (sia direct-io che popolamento della cache VFS, vfs/read.go e
    /// vfs/vfscache/downloaders/downloaders.go) chiama NewTransfer(src, nil) — nessuna
    /// destinazione, quindi dstFs resta vuoto; una SCRITTURA in upload dalla cache VFS al
    /// remoto (vfs/vfscache/item.go, metodo _store) chiama invece operations.Copy(ctx,
    /// fremote, ..., cacheObj) — un vero srcFs+dstFs, quindi dstFs e' valorizzato. Per
    /// questo: dstFs presente = upload, dstFs assente = download.
    /// </summary>
    public class CoreTransferItem
    {
        public string Name;
        public long Bytes;
        public long Size;
        public string CompletedAt;
        public string DstFs;

        /// <summary>true se rclone non ha ancora impostato completed_at, cioe' il
        /// trasferimento e' genuinamente ancora in corso.</summary>
        public bool IsActive
        {
            get { return string.IsNullOrEmpty(CompletedAt) || CompletedAt.StartsWith("0001-01-01", StringComparison.Ordinal); }
        }

        public bool IsUpload { get { return !string.IsNullOrEmpty(DstFs); } }

        public int? PercentageOrNull
        {
            get { return Size > 0 ? (int?)(Bytes * 100L / Size) : (int?)null; }
        }
    }

    /// <summary>Esito di "core/stats": null se la richiesta e' fallita/andata in timeout
    /// (stesso stile di GetVfsStats/GetQueue), altrimenti l'elenco COMPLETO (compresi i
    /// gia' conclusi: usare ActiveTransferring per i soli genuinamente in corso).</summary>
    public class CoreStatsInfo
    {
        public List<CoreTransferItem> Transferring = new List<CoreTransferItem>();

        public List<CoreTransferItem> ActiveTransferring
        {
            get { return Transferring.FindAll(t => t.IsActive); }
        }
    }

    /// <summary>
    /// Comunica con l'endpoint di controllo remoto (--rc) di UN singolo processo
    /// rclone mount (un processo per mount, come deciso: non un demone unico che
    /// gestisce piu' mount). Ogni mount con la cache VFS attiva viene avviato con
    /// il proprio "--rc --rc-addr 127.0.0.1:&lt;porta&gt;", vincolato al solo loopback.
    ///
    /// Non si usa per i mount con VfsCacheMode "off" (--rc non viene nemmeno
    /// attivato per loro): rclone stesso documenta che l'informazione sulla coda
    /// esiste solo quando la cache disco e' attiva.
    /// </summary>
    public static class RcloneRcClient
    {
        /// <summary>Timeout volutamente breve: una richiesta lenta o bloccata non deve mai
        /// far percepire l'intero programma come "impallato" durante un aggiornamento elenco.</summary>
        private const int TimeoutMilliseconds = 600;

        /// <summary>Trova una porta TCP libera sul loopback, da passare a "--rc-addr".</summary>
        public static int FindFreePort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }

        /// <summary>
        /// Legge da "vfs/stats" sia il conteggio dei file in coda/in caricamento
        /// sia i percorsi della cache disco di quel mount (diskCache.path e
        /// diskCache.pathMeta, documentati nel codice sorgente di rclone stesso:
        /// vfs/rc.go). Ritorna null se la richiesta fallisce o va in timeout (rc
        /// non ancora pronto, porta non piu' valida, mount non avviato da questo
        /// programma...): il chiamante deve trattarlo come "non disponibile".
        /// </summary>
        public static VfsStatsInfo GetVfsStats(int rcPort)
        {
            var data = PostRc(rcPort, "vfs/stats");
            if (data == null) return null; // richiesta fallita/andata in timeout: non disponibile
            if (!data.ContainsKey("diskCache")) return new VfsStatsInfo(); // richiesta riuscita, ma nessuna cache attiva

            var diskCache = data["diskCache"] as Dictionary<string, object>;
            if (diskCache == null) return new VfsStatsInfo();

            int queued = GetInt(diskCache, "uploadsQueued");
            int inProgress = GetInt(diskCache, "uploadsInProgress");

            return new VfsStatsInfo
            {
                PendingCount = queued + inProgress,
                CachePath = StripExtendedPathPrefix(GetStr(diskCache, "path")),
                CacheMetaPath = StripExtendedPathPrefix(GetStr(diskCache, "pathMeta")),
            };
        }

        /// <summary>
        /// rclone (scritto in Go) aggiunge di sua iniziativa il prefisso Windows dei
        /// "percorsi estesi" (\\?\, per bypassare il limite storico di 260 caratteri)
        /// ai percorsi che riporta. Le API classiche di System.IO in .NET Framework
        /// pero' non lo gestiscono in modo affidabile: Directory.Delete lo rifiuta con
        /// "caratteri non validi nel percorso" invece di riconoscerlo come prefisso
        /// speciale. Lo togliamo qui, alla fonte, prima che il percorso venga usato.
        /// </summary>
        private static string StripExtendedPathPrefix(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;

            const string extendedUncPrefix = @"\\?\UNC\";
            if (path.StartsWith(extendedUncPrefix, StringComparison.OrdinalIgnoreCase))
                return @"\\" + path.Substring(extendedUncPrefix.Length);

            const string extendedPrefix = @"\\?\";
            if (path.StartsWith(extendedPrefix, StringComparison.Ordinal))
                return path.Substring(extendedPrefix.Length);

            return path;
        }

        /// <summary>
        /// Legge l'elenco dettagliato dei file in coda/in caricamento da "vfs/queue"
        /// (nome, dimensione, tentativi, se in caricamento proprio ora). Non include
        /// una percentuale di avanzamento: quell'informazione non esiste in questa
        /// API di rclone (verificato nel codice sorgente, vfs/rc.go). Ritorna null se
        /// la richiesta fallisce o va in timeout, una lista vuota se non c'e' nulla
        /// in coda in questo momento (i due casi sono distinti apposta).
        /// </summary>
        public static List<VfsQueueItem> GetQueue(int rcPort)
        {
            var data = PostRc(rcPort, "vfs/queue");
            if (data == null) return null;
            if (!data.ContainsKey("queue")) return new List<VfsQueueItem>();

            var rawList = data["queue"] as ArrayList;
            var result = new List<VfsQueueItem>();
            if (rawList == null) return result;

            foreach (var raw in rawList)
            {
                var item = raw as Dictionary<string, object>;
                if (item == null) continue;
                result.Add(new VfsQueueItem
                {
                    Name = GetStr(item, "name"),
                    Id = GetLong(item, "id"),
                    Size = GetLong(item, "size"),
                    Tries = GetInt(item, "tries"),
                    Uploading = GetBool(item, "uploading"),
                });
            }
            return result;
        }

        /// <summary>
        /// Legge "core/stats" e il suo array "transferring". Endpoint GLOBALE al
        /// processo rclone, a differenza di vfs/stats e vfs/queue: funziona anche
        /// per i mount con cache "off"/--direct-io, che senza cache non hanno
        /// altrimenti alcun modo di segnalare un trasferimento attivo. Ritorna
        /// null se la richiesta fallisce/va in timeout (stesso stile degli altri
        /// due metodi), un elenco vuoto se non c'e' nulla in transito ora.
        /// </summary>
        public static CoreStatsInfo GetCoreStats(int rcPort)
        {
            var data = PostRc(rcPort, "core/stats");
            if (data == null) return null;

            var result = new CoreStatsInfo();
            if (!data.ContainsKey("transferring") || data["transferring"] == null) return result;

            var rawList = data["transferring"] as ArrayList;
            if (rawList == null) return result;

            foreach (var raw in rawList)
            {
                var item = raw as Dictionary<string, object>;
                if (item == null) continue;
                result.Transferring.Add(new CoreTransferItem
                {
                    Name = GetStr(item, "name"),
                    Bytes = GetLong(item, "bytes"),
                    Size = GetLong(item, "size"),
                    CompletedAt = GetStr(item, "completed_at"),
                    DstFs = GetStr(item, "dstFs"),
                });
            }
            return result;
        }

        /// <summary>POST generico verso l'endpoint --rc, con corpo JSON vuoto: usato sia da
        /// GetVfsStats che da GetQueue. Ritorna null se fallisce/va in timeout.</summary>
        private static Dictionary<string, object> PostRc(int rcPort, string rcCommand)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + rcPort + "/" + rcCommand);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Timeout = TimeoutMilliseconds;
                request.ReadWriteTimeout = TimeoutMilliseconds;

                byte[] body = Encoding.UTF8.GetBytes("{}");
                request.ContentLength = body.Length;
                using (var stream = request.GetRequestStream())
                    stream.Write(body, 0, body.Length);

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = reader.ReadToEnd();
                    var serializer = new JavaScriptSerializer();
                    return serializer.Deserialize<Dictionary<string, object>>(json);
                }
            }
            catch
            {
                return null;
            }
        }

        private static long GetLong(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToInt64(d[key]) : 0;
        }

        private static bool GetBool(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null && Convert.ToBoolean(d[key]);
        }

        private static int GetInt(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToInt32(d[key]) : 0;
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToString(d[key]) : "";
        }
    }
}
