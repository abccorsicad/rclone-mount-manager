// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>
    /// Tutti i testi mostrati all'utente (titoli, pulsanti, messaggi) vivono in
    /// un file di lingua esterno (lang-&lt;codice&gt;.json), non nel codice: per
    /// aggiungere una lingua nuova basta un altro file con le stesse chiavi,
    /// senza toccare il programma (vedi anche LanguageFiles.cs).
    /// Se una chiave manca dal file, Get() restituisce la chiave stessa: un
    /// errore di traduzione non deve mai far crashare la GUI.
    /// </summary>
    public static class Lang
    {
        private static Dictionary<string, string> _strings = new Dictionary<string, string>();

        /// <summary>
        /// Carica il file di lingua indicato. Se non esiste ancora, lo crea con
        /// i valori di "defaults". Se esiste ma gli mancano delle chiavi
        /// presenti in "defaults" (es. dopo un aggiornamento del programma),
        /// le aggiunge e risalva, senza toccare le chiavi gia' personalizzate.
        /// </summary>
        public static void Load(string path, Dictionary<string, string> defaults)
        {
            if (!File.Exists(path))
            {
                _strings = defaults;
                Save(path, _strings);
                return;
            }

            try
            {
                var serializer = new JavaScriptSerializer();
                var raw = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                _strings = new Dictionary<string, string>();
                if (raw != null)
                {
                    foreach (var kv in raw)
                        _strings[kv.Key] = kv.Value != null ? Convert.ToString(kv.Value) : "";
                }

                bool changed = false;
                foreach (var kv in defaults)
                {
                    if (!_strings.ContainsKey(kv.Key)) { _strings[kv.Key] = kv.Value; changed = true; }
                }
                if (changed) Save(path, _strings);
            }
            catch
            {
                _strings = defaults;
            }
        }

        /// <summary>
        /// Dizionario di ripiego incorporato nel programma, usato per creare un
        /// file lang-&lt;codice&gt;.json che non esiste ancora, o per completare le
        /// chiavi mancanti in uno gia' esistente (es. dopo un aggiornamento del
        /// programma che ha aggiunto nuovi testi). Un tempo ogni lingua aveva il
        /// proprio modulo .cs con questi valori; ora vive tutto nei file
        /// lang-*.json (l'unica fonte vera per le 7 lingue diverse dall'inglese),
        /// e resta un solo modulo .cs incorporato — l'inglese, usato anche per le
        /// finestre del primo avvio prima che una lingua sia stata scelta — come
        /// ultima rete di sicurezza se anche i file json mancassero del tutto.
        /// </summary>
        public static Dictionary<string, string> DefaultsFor(string code)
        {
            return EnglishStrings.Build();
        }

        public static void Save(string path, Dictionary<string, string> strings)
        {
            var serializer = new JavaScriptSerializer();
            var data = new Dictionary<string, object>();
            foreach (var kv in strings) data[kv.Key] = kv.Value;
            File.WriteAllText(path, serializer.Serialize(data));
        }

        public static string Get(string key)
        {
            string value;
            return _strings.TryGetValue(key, out value) ? value : key;
        }

        /// <summary>Come Get, ma applica string.Format con gli argomenti passati (per i messaggi con parti variabili).</summary>
        public static string Get(string key, params object[] args)
        {
            string template = Get(key);
            try { return string.Format(template, args); }
            catch { return template; }
        }
    }
}
