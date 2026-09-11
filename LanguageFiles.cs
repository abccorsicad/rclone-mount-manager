// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    public class LanguageInfo
    {
        public string Code;        // "it", "en", "de"... (dal nome file)
        public string FileName;    // "lang-it.json"
        public string DisplayName; // nome nella lingua stessa: "Italiano", "English", "Deutsch"...

        /// <summary>
        /// DisplayName e' un campo, non una proprieta' C#: ListBox.DisplayMember
        /// (che funziona per riflessione sulle PROPRIETA', non sui campi) non lo
        /// trova e ricade in silenzio su ToString(), mostrando il nome completo
        /// della classe invece del nome della lingua. Override esplicito per
        /// evitarlo, cosi' funziona anche senza impostare DisplayMember.
        /// </summary>
        public override string ToString()
        {
            return !string.IsNullOrEmpty(DisplayName) ? DisplayName : Code;
        }
    }

    /// <summary>
    /// Rileva quali lingue sono disponibili semplicemente guardando quali file
    /// lang-xx.json esistono nella cartella del programma: aggiungere una
    /// lingua nuova significa solo copiarci un file, senza toccare il codice.
    /// Il nome del file da' il codice lingua (stabile, usato per ricordare la
    /// scelta dell'utente); il nome mostrato nel menu viene letto dalla chiave
    /// "_meta.language_name" dentro al file stesso, cosi' funziona anche per
    /// lingue con alfabeti diversi senza che il programma li debba conoscere.
    /// </summary>
    public static class LanguageFiles
    {
        private const string Prefix = "lang-";
        private const string Suffix = ".json";
        public const string MetaNameKey = "_meta.language_name";

        public static List<LanguageInfo> Discover(string appDir)
        {
            var result = new List<LanguageInfo>();
            if (!Directory.Exists(appDir)) return result;

            foreach (var file in Directory.GetFiles(appDir, Prefix + "*" + Suffix))
            {
                string fileName = Path.GetFileName(file);
                if (fileName.Length <= Prefix.Length + Suffix.Length) continue;
                string code = fileName.Substring(Prefix.Length, fileName.Length - Prefix.Length - Suffix.Length);

                string displayName = ReadDisplayName(file);
                if (string.IsNullOrEmpty(displayName)) displayName = code;

                result.Add(new LanguageInfo { Code = code, FileName = fileName, DisplayName = displayName });
            }

            result.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        public static string PathFor(string appDir, string code)
        {
            return Path.Combine(appDir, Prefix + code + Suffix);
        }

        private static string ReadDisplayName(string path)
        {
            try
            {
                var serializer = new JavaScriptSerializer();
                var raw = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                if (raw != null && raw.ContainsKey(MetaNameKey) && raw[MetaNameKey] != null)
                    return Convert.ToString(raw[MetaNameKey]);
            }
            catch
            {
                // File non leggibile/non valido: va bene, mostreremo il codice come nome.
            }
            return null;
        }
    }
}
