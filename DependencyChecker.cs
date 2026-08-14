// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.ServiceProcess;

namespace RcloneMountManager
{
    public static class DependencyChecker
    {
        public static bool IsRcloneAvailable(string rcloneExePath)
        {
            try
            {
                var result = RcloneConfig.RunHidden(rcloneExePath, "version");
                return result.Success;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// WinFsp installa sempre il servizio Windows "WinFsp.Launcher": e' il modo
        /// piu' affidabile per rilevarlo senza dipendere da percorsi di installazione
        /// che sono cambiati piu' volte fra le versioni di WinFsp.
        /// </summary>
        public static bool IsWinFspInstalled()
        {
            try
            {
                foreach (var svc in ServiceController.GetServices())
                {
                    if (svc.ServiceName.Equals("WinFsp.Launcher", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch
            {
                // Se non riusciamo a interrogare i servizi, assumiamo che WinFsp non ci sia:
                // e' l'opzione piu' sicura (al peggio riproponiamo un'installazione gia' fatta).
            }
            return false;
        }
    }
}
