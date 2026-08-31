// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RcloneMountManager
{
    /// <summary>
    /// Un solo valore nella chiave Run dell'utente corrente basta per far
    /// partire il programma al login: e' il programma stesso, all'avvio, a
    /// decidere quali mount montare automaticamente in base al flag
    /// AutoStartAtLogin di ciascuna voce (non serve una voce di registro per
    /// ogni mount). La chiave viene aggiunta se ALMENO un mount ha il flag
    /// attivo, rimossa se nessuno ce l'ha piu'.
    ///
    /// Il comando registrato include l'argomento "--autostart": serve al
    /// programma stesso per distinguere "avviato da Windows al login" da
    /// "avviato manualmente dall'utente" (doppio clic, collegamento...) — il
    /// montaggio automatico dei mount flaggati deve scattare SOLO nel primo
    /// caso, mai quando si apre semplicemente il programma a mano.
    /// </summary>
    public static class AutoStartManager
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "RcloneMountManager";
        public const string AutoStartArgument = "--autostart";

        public static void SetEnabled(bool enabled)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return;

                    if (enabled)
                    {
                        key.SetValue(ValueName, "\"" + Application.ExecutablePath + "\" " + AutoStartArgument);
                    }
                    else if (key.GetValue(ValueName) != null)
                    {
                        key.DeleteValue(ValueName);
                    }
                }
            }
            catch
            {
                // L'avvio automatico e' una comodita' extra: un problema qui non deve mai
                // impedire il salvataggio del mount che l'ha richiesto.
            }
        }
    }
}
