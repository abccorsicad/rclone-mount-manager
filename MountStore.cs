// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace RcloneMountManager
{
    /// <summary>
    /// Un remoto cosi' come definito in rclone (letto da "rclone config dump").
    /// E' la fonte di verita' per nome e tipo: non viene mai scritto da questo
    /// programma, solo letto.
    /// </summary>
    public class RcloneRemote
    {
        public string Name;
        public string Type;
    }

    /// <summary>
    /// Dati di un mount NON ricavabili da rclone (punto di mount, parametri di
    /// cache/RAM, avvio automatico, note...). Questi sono gli unici dati che il
    /// programma possiede davvero, persistiti in locale in mounts.json.
    /// Le credenziali NON sono mai incluse qui: restano solo in rclone.conf.
    /// </summary>
    public class MountEntry
    {
        public string RemoteName;          // deve corrispondere a un remote configurato in rclone
        public string DisplayName;
        public string CloudType;           // drive | onedrive | dropbox | webdav | sftp | ftp | s3 (informativo)
        public string MountKind;           // "drive" (lettera di unita') oppure "folder" (percorso NTFS)
        public string MountPoint;          // es. "O:" oppure "C:\mount\onedrive"
        public string PresetName;          // nome della preimpostazione parametri usata ("Personalizza" se manuale)
        public string VfsCacheMode;        // off | minimal | writes | full
        public bool NetworkMode;           // --network-mode (solo se MountKind = "drive")
        public string BufferSize;          // --buffer-size, es. "16M" oppure "0"
        public bool DirectIO;              // --direct-io: bypassa la cache delle pagine, lettura/scrittura diretta
        public string VfsReadChunkSize;    // --vfs-read-chunk-size, es. "32M"
        public string VfsReadChunkSizeLimit; // --vfs-read-chunk-size-limit, es. "1G"
        public string VfsCacheMaxSize;     // --vfs-cache-max-size, es. "2G" oppure "off"
        public string VfsCacheMaxAge;      // --vfs-cache-max-age, es. "5m"
        public string ExtraArgs;           // eventuali flag aggiuntivi liberi
        public bool AutoStartAtLogin;
        public string Notes;
        public bool Active;                // stato desiderato/ultimo noto, NON riflette il mount reale su disco
        public string CreatedAt;
        public string UpdatedAt;
    }

    /// <summary>
    /// Voce mostrata dalla GUI: unione fra il remote rclone (nome/tipo) e i dati
    /// extra memorizzati localmente. Entry e' null se il remote esiste in rclone
    /// ma non e' ancora stato configurato in questo programma.
    /// </summary>
    public class MountViewModel
    {
        public string RemoteName;
        public string RemoteType;          // "" se il remote non e' (piu') presente in rclone.conf
        public bool RemoteExists;
        public MountEntry Entry;
    }

    /// <summary>
    /// Modulo dati. Nessuna dipendenza da Windows Forms: puo' essere richiamato
    /// da una GUI, da uno script a riga di comando, o da un altro modulo.
    /// </summary>
    public static class MountStore
    {
        private const int SchemaVersion = 1;

        // ---------------------------------------------------------------
        // Lettura dei remote configurati in rclone (fonte di verita')
        // ---------------------------------------------------------------

        /// <summary>
        /// Esegue "rclone config dump" e restituisce l'elenco dei remote
        /// configurati in rclone.conf, con il relativo tipo.
        /// </summary>
        public static List<RcloneRemote> GetRcloneRemotes(string rcloneExePath)
        {
            string json = RunRclone(rcloneExePath, "config dump");

            var serializer = new JavaScriptSerializer();
            var dict = serializer.Deserialize<Dictionary<string, object>>(json);

            var result = new List<RcloneRemote>();
            if (dict == null) return result;

            foreach (var kv in dict)
            {
                var props = kv.Value as Dictionary<string, object>;
                string type = (props != null && props.ContainsKey("type"))
                    ? Convert.ToString(props["type"])
                    : "";
                result.Add(new RcloneRemote { Name = kv.Key, Type = type });
            }
            return result.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string RunRclone(string rcloneExePath, string arguments)
        {
            var result = RcloneConfig.RunHidden(rcloneExePath, arguments);
            if (!result.Success)
                throw new InvalidOperationException(
                    "rclone (" + arguments + ") ha restituito un errore: " + result.StdErr);
            return result.StdOut;
        }

        // ---------------------------------------------------------------
        // Persistenza locale (mounts.json) — solo i dati extra
        // ---------------------------------------------------------------

        public static List<MountEntry> LoadEntries(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return new List<MountEntry>();
            string text = File.ReadAllText(jsonPath);
            return ParseEntriesJson(text);
        }

        /// <summary>
        /// Nucleo del parsing di mounts.json, riusabile anche su un testo che
        /// non viene (ancora) da un file su disco — es. il contenuto di un
        /// backup appena importato — cosi' i campi mancanti/vuoti (come
        /// MountKind nei mount configurati con una versione precedente del
        /// programma) vengono dedotti SEMPRE, non solo quando si legge
        /// mounts.json direttamente.
        /// </summary>
        public static List<MountEntry> ParseEntriesJson(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<MountEntry>();

            var serializer = new JavaScriptSerializer();
            var data = serializer.Deserialize<Dictionary<string, object>>(text);
            if (data == null || !data.ContainsKey("mounts")) return new List<MountEntry>();

            var rawList = (ArrayList)data["mounts"];
            var entries = new List<MountEntry>();
            foreach (var raw in rawList)
            {
                var m = (Dictionary<string, object>)raw;
                string mountPoint = GetStr(m, "MountPoint");
                string mountKind = GetStr(m, "MountKind");

                // Mount configurati con una versione precedente del programma (prima
                // che questo campo esistesse) hanno MountKind vuoto: lo deduciamo
                // dalla forma del percorso invece di lasciarlo indeterminato, cosi'
                // anche loro si comportano correttamente ovunque nel programma.
                if (string.IsNullOrEmpty(mountKind))
                    mountKind = MountPointKind.IsDriveLetter(mountPoint) ? "drive" : "folder";

                entries.Add(new MountEntry
                {
                    RemoteName = GetStr(m, "RemoteName"),
                    DisplayName = GetStr(m, "DisplayName"),
                    CloudType = GetStr(m, "CloudType"),
                    MountKind = mountKind,
                    MountPoint = mountPoint,
                    PresetName = GetStr(m, "PresetName"),
                    VfsCacheMode = GetStr(m, "VfsCacheMode"),
                    NetworkMode = GetBool(m, "NetworkMode"),
                    DirectIO = GetBool(m, "DirectIO"),
                    BufferSize = GetStr(m, "BufferSize"),
                    VfsReadChunkSize = GetStr(m, "VfsReadChunkSize"),
                    VfsReadChunkSizeLimit = GetStr(m, "VfsReadChunkSizeLimit"),
                    VfsCacheMaxSize = GetStr(m, "VfsCacheMaxSize"),
                    VfsCacheMaxAge = GetStr(m, "VfsCacheMaxAge"),
                    ExtraArgs = GetStr(m, "ExtraArgs"),
                    AutoStartAtLogin = GetBool(m, "AutoStartAtLogin"),
                    Notes = GetStr(m, "Notes"),
                    Active = GetBool(m, "Active"),
                    CreatedAt = GetStr(m, "CreatedAt"),
                    UpdatedAt = GetStr(m, "UpdatedAt"),
                });
            }
            return entries;
        }

        public static void SaveEntries(string jsonPath, List<MountEntry> entries)
        {
            var serializer = new JavaScriptSerializer();
            var data = new Dictionary<string, object>
            {
                { "version", SchemaVersion },
                { "mounts", entries }
            };
            string json = serializer.Serialize(data);
            File.WriteAllText(jsonPath, json);
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null ? Convert.ToString(d[key]) : "";
        }

        private static bool GetBool(Dictionary<string, object> d, string key)
        {
            return d.ContainsKey(key) && d[key] != null && Convert.ToBoolean(d[key]);
        }

        // ---------------------------------------------------------------
        // API di alto livello — usata dalla GUI e da qualunque altro modulo
        // ---------------------------------------------------------------

        /// <summary>
        /// Unisce i remote letti da rclone con i dati extra salvati in locale.
        /// E' la funzione da chiamare per popolare l'elenco iniziale della GUI.
        /// </summary>
        public static List<MountViewModel> GetAll(string rcloneExePath, string jsonPath)
        {
            var remotes = GetRcloneRemotes(rcloneExePath);
            var entries = LoadEntries(jsonPath);
            var byName = entries.ToDictionary(e => e.RemoteName, e => e, StringComparer.OrdinalIgnoreCase);

            var result = new List<MountViewModel>();
            foreach (var r in remotes)
            {
                MountEntry entry;
                byName.TryGetValue(r.Name, out entry);
                result.Add(new MountViewModel { RemoteName = r.Name, RemoteType = r.Type, RemoteExists = true, Entry = entry });
            }

            // Entry locali che puntano a un remote non piu' presente in rclone.conf:
            // le mostriamo comunque, segnalate come orfane, invece di perderle in silenzio.
            var remoteNames = new HashSet<string>(remotes.Select(r => r.Name), StringComparer.OrdinalIgnoreCase);
            foreach (var e in entries)
            {
                if (!remoteNames.Contains(e.RemoteName))
                    result.Add(new MountViewModel { RemoteName = e.RemoteName, RemoteType = "", RemoteExists = false, Entry = e });
            }

            return result.OrderBy(m => m.RemoteName, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static void Save(string jsonPath, MountEntry entry)
        {
            var entries = LoadEntries(jsonPath);
            string now = DateTime.UtcNow.ToString("o");

            var existing = entries.FirstOrDefault(e =>
                e.RemoteName.Equals(entry.RemoteName, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                entry.CreatedAt = existing.CreatedAt;
                entries.Remove(existing);
            }
            else
            {
                entry.CreatedAt = now;
            }
            entry.UpdatedAt = now;
            entries.Add(entry);
            SaveEntries(jsonPath, entries);
        }

        public static void Delete(string jsonPath, string remoteName)
        {
            var entries = LoadEntries(jsonPath);
            entries.RemoveAll(e => e.RemoteName.Equals(remoteName, StringComparison.OrdinalIgnoreCase));
            SaveEntries(jsonPath, entries);
        }

        public static void SetActive(string jsonPath, string remoteName, bool active)
        {
            var entries = LoadEntries(jsonPath);
            var existing = entries.FirstOrDefault(e =>
                e.RemoteName.Equals(remoteName, StringComparison.OrdinalIgnoreCase));
            if (existing == null) return;
            existing.Active = active;
            existing.UpdatedAt = DateTime.UtcNow.ToString("o");
            SaveEntries(jsonPath, entries);
        }

        public static void Export(string jsonPath, string destinationPath)
        {
            File.Copy(jsonPath, destinationPath, true);
        }

        public static void Import(string sourcePath, string jsonPath)
        {
            // Passa dal parsing per validare il contenuto prima di sovrascrivere.
            var entries = LoadEntries(sourcePath);
            SaveEntries(jsonPath, entries);
        }
    }
}
