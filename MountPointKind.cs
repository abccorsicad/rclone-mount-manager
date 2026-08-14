// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

namespace RcloneMountManager
{
    /// <summary>
    /// Riconosce se un punto di mount e' una lettera di unita' (es. "O:" o
    /// "O:\") guardando la FORMA del percorso stesso, non il campo MountKind
    /// salvato: quel campo puo' essere vuoto per mount configurati con una
    /// versione precedente del programma (prima che il campo esistesse), e
    /// fidarsene ciecamente porta a controlli sbagliati (es. verificare la
    /// prontezza del disco C: invece che l'esistenza reale della cartella).
    /// </summary>
    public static class MountPointKind
    {
        public static bool IsDriveLetter(string mountPoint)
        {
            if (string.IsNullOrEmpty(mountPoint)) return false;
            string mp = mountPoint.Trim();
            return mp.Length >= 2 && mp.Length <= 3
                && char.IsLetter(mp[0]) && mp[1] == ':'
                && (mp.Length == 2 || mp[2] == '\\');
        }
    }
}
