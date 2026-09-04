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
    /// Una preimpostazione dei parametri VFS di rclone. Le preimpostazioni di base
    /// vengono create al primo avvio in presets.json; il file puo' essere ampliato a
    /// mano (o da un futuro editor) con altre voci: l'elenco mostrato nella
    /// GUI e' sempre quello letto dal file, non una lista fissa nel codice.
    /// </summary>
    public class MountPreset
    {
        public string Name;
        public bool Editable;              // true solo per "Personalizza": gli altri sono valori fissi
        public string VfsCacheMode;        // off | minimal | writes | full
        public string BufferSize;          // es. "16M"
        public string VfsReadChunkSize;    // es. "128M"
        public string VfsReadChunkSizeLimit; // es. "1G" oppure "off"
        public string VfsCacheMaxSize;     // es. "1G" oppure "off"
        public string VfsCacheMaxAge;      // es. "5m" oppure "off"
        public bool DirectIO;              // --direct-io: bypassa la cache delle pagine, lettura/scrittura diretta
    }

    public static class PresetStore
    {
        private const int SchemaVersion = 1;

        /// <summary>Nome del preset "Scrittura diretta": usato sia per costruirlo sia
        /// per riconoscerlo in fase di migrazione (vedi LoadOrCreateDefaults).</summary>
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
            if (data == null || !data.ContainsKey("presets"))
                return BuildDefaults();

            var rawList = (ArrayList)data["presets"];
            var presets = new List<MountPreset>();
            foreach (var raw in rawList)
            {
                var p = (Dictionary<string, object>)raw;
                presets.Add(new MountPreset
                {
                    Name = GetStr(p, "Name"),
                    Editable = GetBool(p, "Editable"),
                    VfsCacheMode = GetStr(p, "VfsCacheMode"),
                    BufferSize = GetStr(p, "BufferSize"),
                    VfsReadChunkSize = GetStr(p, "VfsReadChunkSize"),
                    VfsReadChunkSizeLimit = GetStr(p, "VfsReadChunkSizeLimit"),
                    VfsCacheMaxSize = GetStr(p, "VfsCacheMaxSize"),
                    VfsCacheMaxAge = GetStr(p, "VfsCacheMaxAge"),
                    DirectIO = GetBool(p, "DirectIO"),
                });
            }
            if (presets.Count == 0) return BuildDefaults();

            // Migrazione: chi ha gia' un presets.json da prima che questo preset
            // esistesse non ce l'ha ancora. Lo inseriamo in testa (cosi' diventa il
            // preset scelto di default per i mount nuovi, come per un'installazione
            // pulita) e risalviamo, senza toccare le preimpostazioni gia' presenti.
            if (!presets.Any(p => p.Name == DirectWritePresetName))
            {
                presets.Insert(0, BuildDirectWritePreset());
                Save(jsonPath, presets);
            }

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
        /// "Scrittura diretta": --vfs-cache-mode off --direct-io --buffer-size 0.
        /// E' la prima della lista, quindi e' il preset scelto di default sia
        /// nella finestra Parametri avanzati sia per i mount configurati da zero.
        /// </summary>
        private static MountPreset BuildDirectWritePreset()
        {
            return new MountPreset
            {
                Name = DirectWritePresetName,
                Editable = false,
                VfsCacheMode = "off",
                BufferSize = "0",
                VfsReadChunkSize = "",
                VfsReadChunkSizeLimit = "",
                VfsCacheMaxSize = "",
                VfsCacheMaxAge = "",
                DirectIO = true,
            };
        }

        /// <summary>
        /// Le preimpostazioni di base: scrittura diretta (default), parametri di
        /// default, minimo uso RAM, minimo uso disco, personalizza (libera).
        /// </summary>
        public static List<MountPreset> BuildDefaults()
        {
            return new List<MountPreset>
            {
                BuildDirectWritePreset(),
                new MountPreset
                {
                    Name = "Parametri di default",
                    Editable = false,
                    VfsCacheMode = "writes",
                    BufferSize = "16M",
                    VfsReadChunkSize = "128M",
                    VfsReadChunkSizeLimit = "",
                    VfsCacheMaxSize = "off",
                    VfsCacheMaxAge = "",
                },
                new MountPreset
                {
                    // Azzera il buffer preventivo in RAM, disattiva la cache su disco:
                    // adatta a lettura pura, con letture a blocchi che crescono se il file e' grande.
                    Name = "Minimo uso RAM",
                    Editable = false,
                    VfsCacheMode = "off",
                    BufferSize = "0",
                    VfsReadChunkSize = "32M",
                    VfsReadChunkSizeLimit = "1G",
                    VfsCacheMaxSize = "",
                    VfsCacheMaxAge = "",
                },
                new MountPreset
                {
                    // Cache solo scritture/file attivi (non "full"), con un tetto di spazio
                    // e una scadenza breve per i file non piu' usati.
                    Name = "Minimo uso disco",
                    Editable = false,
                    VfsCacheMode = "writes",
                    BufferSize = "16M",
                    VfsReadChunkSize = "32M",
                    VfsReadChunkSizeLimit = "",
                    VfsCacheMaxSize = "2G",
                    VfsCacheMaxAge = "5m",
                },
                new MountPreset
                {
                    Name = "Personalizza",
                    Editable = true,
                    VfsCacheMode = "writes",
                    BufferSize = "16M",
                    VfsReadChunkSize = "128M",
                    VfsReadChunkSizeLimit = "",
                    VfsCacheMaxSize = "off",
                    VfsCacheMaxAge = "",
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
    }
}
