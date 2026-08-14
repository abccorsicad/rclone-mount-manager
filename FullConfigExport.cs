// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RcloneMountManager
{
    /// <summary>
    /// Esporta/importa insieme mounts.json e il rclone.conf dedicato a questo
    /// programma (vedi RcloneConfig.ConfigPath): sono gli unici due file che
    /// servono per far funzionare i mount su un altro PC. Restano due voci
    /// separate e originali dentro lo zip (non un unico blob), cosi' si
    /// possono ispezionare/estrarre singolarmente con un qualsiasi strumento
    /// zip. L'import sovrascrive entrambi i file cosi' come sono nel backup,
    /// senza passare da "rclone config create/update": e' una copia, non una
    /// ricostruzione, quindi non puo' far ripartire un login OAuth.
    /// </summary>
    public static class FullConfigExport
    {
        public const string MountsEntryName = "mounts.json";
        public const string RcloneConfEntryName = "rclone-mount-manager.conf";

        public static void ExportEncrypted(string mountsJsonPath, string rcloneConfigPath, string destinationZipPath, string password)
        {
            string mountsJson;
            if (File.Exists(mountsJsonPath))
            {
                // Ripara e riscrive mounts.json prima di esportarlo (stesso parsing
                // usato ovunque nel programma): cosi' l'export e' sempre pulito anche
                // se il file porta ancora campi vuoti da una versione precedente,
                // indipendentemente dal fatto che sia gia' passato o meno da un import.
                var mounts = MountStore.LoadEntries(mountsJsonPath);
                MountStore.SaveEntries(mountsJsonPath, mounts);
                mountsJson = File.ReadAllText(mountsJsonPath);
            }
            else
            {
                mountsJson = "{}";
            }
            string rcloneConf = File.Exists(rcloneConfigPath) ? File.ReadAllText(rcloneConfigPath) : "";

            var entries = new List<KeyValuePair<string, byte[]>>
            {
                new KeyValuePair<string, byte[]>(MountsEntryName, Encoding.UTF8.GetBytes(mountsJson)),
                new KeyValuePair<string, byte[]>(RcloneConfEntryName, Encoding.UTF8.GetBytes(rcloneConf)),
            };
            ZipCrypto.CreateEncryptedZip(destinationZipPath, entries, password);
        }

        /// <summary>
        /// Sovrascrive mounts.json e il rclone.conf dedicato con il contenuto del
        /// backup. Ritorna false se il backup non contiene un rclone.conf (per
        /// avvisare l'utente, senza cancellare quello attuale con uno vuoto).
        ///
        /// I mount importati passano dal parsing di MountStore (non da una copia
        /// grezza del testo): eventuali campi mancanti o vuoti (es. MountKind in
        /// backup fatti con una versione precedente del programma) vengono
        /// dedotti e il file viene riscritto gia' corretto, cosi' un successivo
        /// "Esporta" non si porta dietro lo stesso problema.
        /// </summary>
        public static bool ImportEncrypted(string sourceZipPath, string password, string mountsJsonPath, string rcloneConfigPath)
        {
            var entries = ZipCrypto.ReadEncryptedZip(sourceZipPath, password);

            if (!entries.ContainsKey(MountsEntryName))
                throw new InvalidOperationException("File non valido: manca \"" + MountsEntryName + "\".");

            string mountsJsonText = Encoding.UTF8.GetString(entries[MountsEntryName]);
            var mounts = MountStore.ParseEntriesJson(mountsJsonText);
            MountStore.SaveEntries(mountsJsonPath, mounts);

            bool hasConfig = entries.ContainsKey(RcloneConfEntryName) && entries[RcloneConfEntryName].Length > 0;
            if (hasConfig)
                File.WriteAllText(rcloneConfigPath, Encoding.UTF8.GetString(entries[RcloneConfEntryName]));

            return hasConfig;
        }
    }
}
