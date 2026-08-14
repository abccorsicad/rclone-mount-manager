// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.IO;
using System.Windows.Forms;

namespace RcloneMountManager
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var settings = Settings.Load();
            string appDir = AppDomain.CurrentDomain.BaseDirectory;

            // Il file di lingua si carica per primo: tutte le finestre leggono
            // i loro testi da li', non c'e' testo scritto nel codice.
            string langPath = LanguageFiles.PathFor(appDir, settings.LanguageCode);
            Lang.Load(langPath, Lang.DefaultsFor(settings.LanguageCode));

            Application.Run(new MainForm(settings));
        }
    }
}
