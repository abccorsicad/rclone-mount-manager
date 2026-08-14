// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Text.RegularExpressions;

namespace RcloneMountManager
{
    /// <summary>
    /// Regole reali di rclone per il nome di un remote (da fspath.CheckConfigName
    /// nel codice sorgente di rclone): solo lettere, cifre, underscore, spazio,
    /// punto e trattino; non puo' essere vuoto ne' iniziare con un trattino.
    /// rclone non documenta un limite massimo di lunghezza: MaxLength qui e' un
    /// tetto prudenziale nostro, non una regola ufficiale di rclone.
    /// </summary>
    public static class RcloneNameValidator
    {
        private static readonly Regex AllowedChars = new Regex(@"^[\w\s.-]+$");

        public const int MaxLength = 100;

        public static bool IsValid(string name, out string error)
        {
            if (string.IsNullOrEmpty(name))
            {
                error = "Non può essere vuoto.";
                return false;
            }
            if (name.Length > MaxLength)
            {
                error = "Troppo lungo (massimo " + MaxLength + " caratteri).";
                return false;
            }
            if (name.StartsWith("-"))
            {
                error = "Non può iniziare con un trattino (-).";
                return false;
            }
            if (!AllowedChars.IsMatch(name))
            {
                error = "Caratteri non ammessi: solo lettere, cifre, underscore (_), spazio, punto (.) e trattino (-).";
                return false;
            }
            error = "";
            return true;
        }
    }
}
