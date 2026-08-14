// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>Versione, URL di download e dati di licenza di un componente esterno (rclone o WinFsp).</summary>
    public class ComponentLinks
    {
        public string Version = "";
        public string DownloadUrl = "";
        public string LicenseType = "";
        public string LicenseUrl = "";
    }

    public class LinksData
    {
        public ComponentLinks Rclone = new ComponentLinks();
        public ComponentLinks WinFsp = new ComponentLinks();
    }

    /// <summary>
    /// Legge/scrive links.json: tutti i link (download e licenze) di rclone e
    /// WinFsp vivono qui, non nel codice. Aggiornare a una versione nuova
    /// significa modificare questo file, non ricompilare il programma.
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
                Version = GetStr(obj, "version"),
                DownloadUrl = GetStr(obj, "download_url"),
                LicenseType = GetStr(obj, "license_type"),
                LicenseUrl = GetStr(obj, "license_url"),
            };
        }

        private static Dictionary<string, object> ComponentToDict(ComponentLinks c)
        {
            return new Dictionary<string, object>
            {
                { "version", c.Version },
                { "download_url", c.DownloadUrl },
                { "license_type", c.LicenseType },
                { "license_url", c.LicenseUrl },
            };
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToString(d[key]) : "";
        }

        /// <summary>
        /// Valori di partenza scritti al primo avvio (versioni verificate al
        /// momento della stesura di questo file). Da aggiornare a mano in
        /// links.json quando escono nuove versioni.
        /// </summary>
        private static LinksData BuildDefaults()
        {
            return new LinksData
            {
                Rclone = new ComponentLinks
                {
                    Version = "1.75.0",
                    DownloadUrl = "https://downloads.rclone.org/v1.75.0/rclone-v1.75.0-windows-amd64.zip",
                    LicenseType = "MIT",
                    LicenseUrl = "https://raw.githubusercontent.com/rclone/rclone/master/COPYING",
                },
                WinFsp = new ComponentLinks
                {
                    Version = "2.1",
                    DownloadUrl = "https://github.com/winfsp/winfsp/releases/download/v2.1/winfsp-2.1.25156.msi",
                    LicenseType = "GPLv3 / FLOSS Exception",
                    LicenseUrl = "https://raw.githubusercontent.com/winfsp/winfsp/master/License.txt",
                },
            };
        }
    }
}
