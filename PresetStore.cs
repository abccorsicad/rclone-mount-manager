// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>
    /// Una preimpostazione di opzioni rclone. Non ha uno schema fisso di campi:
    /// ogni preset porta semplicemente il proprio elenco di opzioni ("Options"),
    /// gia' nella forma "--flag valore" o "--flag" pronta per la riga di comando.
    /// Provider diversi possono avere insiemi di opzioni completamente diversi
    /// tra loro (uno puo' avere --tpslimit, un altro --drive-chunk-size, un altro
    /// ancora nessuno dei due): non c'e' nessun campo comune imposto a tutti.
    /// </summary>
    public class MountPreset
    {
        public string Name;
        public List<string> Options;       // elenco di opzioni gia' pronte per la riga di comando
        public string Notes;               // fonte/motivazione, per trasparenza su cosa e' verificato e cosa no
    }

    public static class PresetStore
    {
        private const int SchemaVersion = 3;

        /// <summary>Nome del preset "Scrittura diretta": e' quello selezionato di default
        /// per i mount nuovi (e' il primo della lista generica).</summary>
        public const string DirectWritePresetName = "Scrittura diretta";

        public static List<MountPreset> LoadOrCreateDefaults(string jsonPath)
        {
            if (!File.Exists(jsonPath))
            {
                var defaults = BuildDefaults();
                Save(jsonPath, defaults);
                return defaults;
            }

            string text = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(text))
            {
                var defaults = BuildDefaults();
                Save(jsonPath, defaults);
                return defaults;
            }

            var serializer = new JavaScriptSerializer();
            var data = serializer.Deserialize<Dictionary<string, object>>(text);

            // Il formato precedente (schema con campi fissi VfsCacheMode/BufferSize/...)
            // non e' compatibile con questo modello a elenco libero di opzioni: non ha
            // senso convertirlo campo per campo, si riparte pulito con i nuovi default.
            int version = data != null && data.ContainsKey("version") ? Convert.ToInt32(data["version"]) : 0;
            if (data == null || version < SchemaVersion || !data.ContainsKey("presets"))
            {
                var defaults = BuildDefaults();
                Save(jsonPath, defaults);
                return defaults;
            }

            var rawList = (ArrayList)data["presets"];
            var presets = new List<MountPreset>();
            foreach (var raw in rawList)
            {
                var p = (Dictionary<string, object>)raw;
                presets.Add(new MountPreset
                {
                    Name = GetStr(p, "Name"),
                    Options = GetStrList(p, "Options"),
                    Notes = GetStr(p, "Notes"),
                });
            }
            if (presets.Count == 0) return BuildDefaults();

            return presets;
        }

        public static void Save(string jsonPath, List<MountPreset> presets)
        {
            var serializer = new JavaScriptSerializer();
            var data = new Dictionary<string, object>
            {
                { "version", SchemaVersion },
                { "presets", presets }
            };
            File.WriteAllText(jsonPath, serializer.Serialize(data));
        }

        /// <summary>
        /// Preset generici (validi per qualunque provider) piu' quelli specifici
        /// per provider verificati con l'utente. Ogni "Notes" dichiara onestamente
        /// il livello di verifica dietro alle opzioni scelte.
        /// </summary>
        public static List<MountPreset> BuildDefaults()
        {
            var list = new List<MountPreset>
            {
                new MountPreset
                {
                    Name = DirectWritePresetName,
                    Options = new List<string>
                    {
                        "--vfs-cache-mode off",
                        "--direct-io",
                        "--buffer-size 0",
                        "--dir-cache-time 3s",
                    },
                    Notes = "Verificato in pratica: --dir-cache-time basso e' necessario perche' l'elenco delle cartelle ha una cache separata da quella dei contenuti (--vfs-cache-mode/--direct-io non la riguardano).",
                },
                new MountPreset
                {
                    Name = "Parametri di default",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode writes",
                        "--buffer-size 16M",
                        "--vfs-read-chunk-size 128M",
                        "--vfs-cache-max-size off",
                    },
                    Notes = "",
                },
                new MountPreset
                {
                    Name = "Minimo uso RAM",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode off",
                        "--buffer-size 0",
                        "--vfs-read-chunk-size 32M",
                        "--vfs-read-chunk-size-limit 1G",
                        "--dir-cache-time 1m",
                    },
                    Notes = "Dir-cache-time abbassato a 1 minuto (invece del default 5m) per scelta di buon senso, non da una fonte esterna specifica.",
                },
                new MountPreset
                {
                    Name = "Minimo uso disco",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode writes",
                        "--buffer-size 16M",
                        "--vfs-read-chunk-size 32M",
                        "--vfs-cache-max-size 2G",
                        "--vfs-cache-max-age 5m",
                    },
                    Notes = "",
                },
            };
            list.AddRange(BuildProviderPresets());
            return list;
        }

        /// <summary>
        /// Preset "con un taglio" pensato per un provider specifico (nome e opzioni
        /// scelti per quello), ma mostrati in elenco insieme a tutti gli altri, senza
        /// alcun filtro per tipo di cloud: l'utente puo' scegliere liberamente anche
        /// un preset pensato per un altro provider, se lo desidera. Ogni "Notes"
        /// dichiara onestamente il livello di verifica dietro alle opzioni scelte:
        /// alcuni sono documentati ufficialmente da rclone, altri sono consensi
        /// ricorrenti di utenti reali (non documentazione ufficiale), altri ancora
        /// sono scelte ragionevoli fatte da qui in assenza di una fonte migliore.
        /// </summary>
        private static List<MountPreset> BuildProviderPresets()
        {
            return new List<MountPreset>
            {
                new MountPreset
                {
                    Name = "OneDrive — ottimizzato",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode writes",
                        "--buffer-size 16M",
                        "--vfs-read-chunk-size 128M",
                        "--dir-cache-time 5m",
                        "--tpslimit 3",
                        "--tpslimit-burst 0",
                    },
                    Notes = "--tpslimit: OneDrive applica un throttling aggressivo e non documentato numericamente da Microsoft; 3/0 e' il valore riportato come sicuro da un utente dopo circa un mese di uso reale (fonte: forum rclone), non una cifra ufficiale.",
                },
                new MountPreset
                {
                    Name = "Google Drive — ottimizzato",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode writes",
                        "--buffer-size 32M",
                        "--vfs-read-chunk-size 128M",
                        "--dir-cache-time 1h",
                        "--drive-chunk-size 16M",
                        "--poll-interval 1m",
                    },
                    Notes = "Google Drive e' limitato ufficialmente a circa 2 file al secondo (fonte: rclone.org/drive). --poll-interval e' usato con successo in piu' configurazioni reali trovate, ma non ho trovato conferma ufficiale esplicita del supporto (a differenza della non-compatibilita' certa di SFTP/WebDAV).",
                },
                new MountPreset
                {
                    Name = "Dropbox — ottimizzato",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode writes",
                        "--buffer-size 32M",
                        "--vfs-read-chunk-size 128M",
                        "--dir-cache-time 10m",
                        "--tpslimit 8",
                        "--tpslimit-burst 8",
                        "--poll-interval 30s",
                    },
                    Notes = "--tpslimit e --poll-interval confermati efficaci da piu' segnalazioni reali di utenti Dropbox (non documentazione ufficiale rclone, ma riscontri concordanti).",
                },
                new MountPreset
                {
                    Name = "FTP — aggiornamento rapido cartelle",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode off",
                        "--direct-io",
                        "--buffer-size 0",
                        "--dir-cache-time 2s",
                    },
                    Notes = "Verificato in pratica in questa conversazione: FTP non ha un'API per notificare cambiamenti, quindi --poll-interval non aiuta (probabile ma non confermato al 100% che non sia supportato); l'unica leva reale e' un --dir-cache-time basso.",
                },
                new MountPreset
                {
                    Name = "SFTP — aggiornamento rapido cartelle",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode off",
                        "--direct-io",
                        "--buffer-size 0",
                        "--dir-cache-time 2s",
                    },
                    Notes = "Confermato con un vero output di 'rclone backend features' condiviso da un utente: SFTP non supporta il polling delle modifiche (ChangeNotify: false). L'unica leva reale e' un --dir-cache-time basso.",
                },
                new MountPreset
                {
                    Name = "Mega — bilanciato",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode full",
                        "--buffer-size 16M",
                        "--vfs-read-chunk-size 16M",
                        "--vfs-cache-max-size 5G",
                        "--vfs-cache-max-age 2h",
                        "--dir-cache-time 10m",
                        "--transfers 2",
                    },
                    Notes = "Basato su un preset diffuso online, ma corretto: includeva anche '--checkers 2', che la documentazione ufficiale di rclone conferma non avere alcun effetto su un mount VFS (--checkers vale solo per sync/copy) — rimosso.",
                },
                new MountPreset
                {
                    Name = "WebDAV — aggiornamento rapido cartelle",
                    Options = new List<string>
                    {
                        "--vfs-cache-mode off",
                        "--direct-io",
                        "--buffer-size 0",
                        "--dir-cache-time 5s",
                    },
                    Notes = "Confermato con un vero output di 'rclone backend features' condiviso da un utente: WebDAV non supporta il polling delle modifiche. 5s (invece di 2s come FTP/SFTP) e' una scelta prudente per server WebDAV piu' lenti, non un valore verificato specificamente.",
                },
            };
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToString(d[key]) : "";
        }

        private static bool GetBool(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null && Convert.ToBoolean(d[key]);
        }

        private static List<string> GetStrList(Dictionary<string, object> d, string key)
        {
            var result = new List<string>();
            if (!d.ContainsKey(key) || d[key] == null) return result;
            var rawList = d[key] as ArrayList;
            if (rawList == null) return result;
            foreach (var item in rawList)
                if (item != null) result.Add(Convert.ToString(item));
            return result;
        }
    }
}
