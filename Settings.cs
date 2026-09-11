// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    public class Settings
    {
        public string RcloneExePath = "rclone.exe"; // assume nel PATH se non diversamente indicato
        public string MountsJsonPath = "mounts.json";
        public string PresetsJsonPath = "presets.json";
        public string RcloneConfigPath = "rclone-mount-manager.conf"; // file di config rclone dedicato a questo programma
        public string StartupDownloadLinksJsonPath = "startupDownloadLinks.json"; // URL di download di rclone e WinFsp, se mancano
        public string LanguageCode = "it"; // codice del file lang-<codice>.json in uso
        public bool FirstRunCompleted = false; // se falso, al prossimo avvio compaiono disclaimer + scelta lingua

        private static string SettingsFilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json"); }
        }

        public static Settings Load()
        {
            string path = SettingsFilePath;
            if (!File.Exists(path)) return new Settings();
            try
            {
                var serializer = new JavaScriptSerializer();
                var data = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                var s = new Settings();
                if (data.ContainsKey("RcloneExePath")) s.RcloneExePath = Convert.ToString(data["RcloneExePath"]);
                if (data.ContainsKey("MountsJsonPath")) s.MountsJsonPath = Convert.ToString(data["MountsJsonPath"]);
                if (data.ContainsKey("PresetsJsonPath")) s.PresetsJsonPath = Convert.ToString(data["PresetsJsonPath"]);
                if (data.ContainsKey("RcloneConfigPath")) s.RcloneConfigPath = Convert.ToString(data["RcloneConfigPath"]);
                if (data.ContainsKey("StartupDownloadLinksJsonPath")) s.StartupDownloadLinksJsonPath = Convert.ToString(data["StartupDownloadLinksJsonPath"]);
                if (data.ContainsKey("LanguageCode")) s.LanguageCode = Convert.ToString(data["LanguageCode"]);
                if (data.ContainsKey("FirstRunCompleted")) s.FirstRunCompleted = Convert.ToBoolean(data["FirstRunCompleted"]);
                return s;
            }
            catch
            {
                return new Settings();
            }
        }

        public void Save()
        {
            var serializer = new JavaScriptSerializer();
            var data = new Dictionary<string, object>
            {
                { "RcloneExePath", RcloneExePath },
                { "MountsJsonPath", MountsJsonPath },
                { "PresetsJsonPath", PresetsJsonPath },
                { "RcloneConfigPath", RcloneConfigPath },
                { "StartupDownloadLinksJsonPath", StartupDownloadLinksJsonPath },
                { "LanguageCode", LanguageCode },
                { "FirstRunCompleted", FirstRunCompleted },
            };
            File.WriteAllText(SettingsFilePath, serializer.Serialize(data));
        }

        /// <summary>Risolve MountsJsonPath in un percorso assoluto rispetto alla cartella del programma.</summary>
        public string ResolvedMountsJsonPath()
        {
            return Path.IsPathRooted(MountsJsonPath)
                ? MountsJsonPath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, MountsJsonPath);
        }

        /// <summary>Risolve PresetsJsonPath in un percorso assoluto rispetto alla cartella del programma.</summary>
        public string ResolvedPresetsJsonPath()
        {
            return Path.IsPathRooted(PresetsJsonPath)
                ? PresetsJsonPath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PresetsJsonPath);
        }

        /// <summary>Risolve RcloneConfigPath in un percorso assoluto rispetto alla cartella del programma.</summary>
        public string ResolvedRcloneConfigPath()
        {
            return Path.IsPathRooted(RcloneConfigPath)
                ? RcloneConfigPath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RcloneConfigPath);
        }

        /// <summary>Risolve StartupDownloadLinksJsonPath in un percorso assoluto rispetto alla cartella del programma.</summary>
        public string ResolvedStartupDownloadLinksJsonPath()
        {
            return Path.IsPathRooted(StartupDownloadLinksJsonPath)
                ? StartupDownloadLinksJsonPath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StartupDownloadLinksJsonPath);
        }
    }
}
