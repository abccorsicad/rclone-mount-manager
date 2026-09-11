// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>Solo l'URL di download di un componente esterno (rclone o WinFsp).
    /// Versione, licenza e sito ufficiale NON vivono piu' qui: la finestra
    /// Informazioni li rileva e li mostra da sola, in modo dinamico (vedi
    /// AboutForm.cs/DependencyChecker.cs) — tenerli anche qui sarebbe stato un
    /// doppione mai aggiornato in un posto solo.</summary>
    public class ComponentLinks
    {
        public string DownloadUrl = "";
    }

    public class LinksData
    {
        public ComponentLinks Rclone = new ComponentLinks();
        public ComponentLinks WinFsp = new ComponentLinks();
    }

    /// <summary>
    /// Legge/scrive startupDownloadLinks.json: gli URL da cui scaricare rclone
    /// e WinFsp se mancano al primo avvio, non nel codice. Aggiornare a una
    /// versione nuova significa modificare questo file, non ricompilare il
    /// programma.
    /// </summary>
    public static class LinksConfig
    {
        public static LinksData LoadOrCreateDefaults(string path)
        {
            if (!File.Exists(path))
            {
                var defaults = BuildDefaults();
                Save(path, defaults);
                return defaults;
            }

            try
            {
                var serializer = new JavaScriptSerializer();
                var raw = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                if (raw == null) return BuildDefaults();

                return new LinksData
                {
                    Rclone = ParseComponent(raw, "rclone"),
                    WinFsp = ParseComponent(raw, "winfsp"),
                };
            }
            catch
            {
                return BuildDefaults();
            }
        }

        public static void Save(string path, LinksData data)
        {
            var serializer = new JavaScriptSerializer();
            var obj = new Dictionary<string, object>
            {
                { "rclone", ComponentToDict(data.Rclone) },
                { "winfsp", ComponentToDict(data.WinFsp) },
            };
            File.WriteAllText(path, serializer.Serialize(obj));
        }

        private static ComponentLinks ParseComponent(Dictionary<string, object> raw, string key)
        {
            if (!raw.ContainsKey(key)) return new ComponentLinks();
            var obj = raw[key] as Dictionary<string, object>;
            if (obj == null) return new ComponentLinks();

            return new ComponentLinks
            {
                DownloadUrl = GetStr(obj, "download_url"),
            };
        }

        private static Dictionary<string, object> ComponentToDict(ComponentLinks c)
        {
            return new Dictionary<string, object>
            {
                { "download_url", c.DownloadUrl },
            };
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToString(d[key]) : "";
        }

        /// <summary>
        /// Valori di partenza scritti al primo avvio (URL verificati al
        /// momento della stesura di questo file). Da aggiornare a mano in
        /// startupDownloadLinks.json quando escono nuove versioni.
        /// </summary>
        private static LinksData BuildDefaults()
        {
            return new LinksData
            {
                Rclone = new ComponentLinks
                {
                    DownloadUrl = "https://downloads.rclone.org/v1.75.0/rclone-v1.75.0-windows-amd64.zip",
                },
                WinFsp = new ComponentLinks
                {
                    DownloadUrl = "https://github.com/winfsp/winfsp/releases/download/v2.1/winfsp-2.1.25156.msi",
                },
            };
        }
    }
}
