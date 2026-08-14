// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// L'icona del programma viene incorporata nell'eseguibile in fase di
    /// compilazione (/win32icon:app.ico in build.bat). A runtime la
    /// estraiamo da li' per usarla anche come icona di ogni finestra: una
    /// sola fonte, niente file .ico da distribuire a parte.
    /// </summary>
    public static class AppIcon
    {
        private static Icon _icon;
        private static bool _loaded;

        public static Icon Get()
        {
            if (!_loaded)
            {
                _loaded = true;
                try { _icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
                catch { _icon = null; }
            }
            return _icon;
        }

        /// <summary>Applica l'icona del programma a una finestra, se disponibile.</summary>
        public static void Apply(Form form)
        {
            var icon = Get();
            if (icon != null) form.Icon = icon;
        }
    }
}
