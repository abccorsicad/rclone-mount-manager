// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RcloneMountManager
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var settings = Settings.Load();
            string appDir = AppDomain.CurrentDomain.BaseDirectory;

            // Al primissimo avvio, prima di qualunque altra cosa: disclaimer e
            // scelta della lingua, sempre in inglese fisso (nessuna lingua e'
            // ancora nota, quindi non si puo' usare Lang.Get per il loro testo).
            // Da li' in poi (anche ai riavvii successivi) si usa la lingua scelta.
            if (!settings.FirstRunCompleted)
            {
                using (var disclaimer = new FirstRunDisclaimer())
                {
                    if (disclaimer.ShowDialog() != DialogResult.OK)
                        return; // Annulla: il programma termina subito, senza aprire altro
                }

                using (var langChooser = new FirstRunChooseLang(appDir))
                {
                    if (langChooser.ShowDialog() != DialogResult.OK)
                        return; // nessuna lingua scelta: non ha senso continuare
                    settings.LanguageCode = langChooser.ChosenLanguageCode;
                }

                settings.FirstRunCompleted = true;
                settings.Save();
            }

            // Il file di lingua si carica per primo: tutte le finestre leggono
            // i loro testi da li', non c'e' testo scritto nel codice.
            string langPath = LanguageFiles.PathFor(appDir, settings.LanguageCode);
            Lang.Load(langPath, Lang.DefaultsFor(settings.LanguageCode));

            // Il montaggio automatico dei mount con "Avvio automatico al login"
            // deve scattare SOLO quando e' Windows a lanciare il programma al
            // login (comando registrato con questo argomento da
            // AutoStartManager), mai quando si apre il programma a mano.
            bool isAutoStart = args != null &&
                args.Any(a => string.Equals(a, AutoStartManager.AutoStartArgument, StringComparison.OrdinalIgnoreCase));

            Application.Run(new MainForm(settings, isAutoStart));
        }
    }
}
