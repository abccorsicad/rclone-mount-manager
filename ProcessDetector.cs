// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Collections.Generic;
using System.Management;

namespace RcloneMountManager
{
    public class RcloneProcessInfo
    {
        public int Pid;
        public string CommandLine;
    }

    /// <summary>
    /// Interroga i processi Windows realmente attivi (via WMI, perche' la classe
    /// Process di .NET non espone la riga di comando) per capire quali mount
    /// sono davvero montati in questo momento, indipendentemente dal fatto che
    /// siano stati avviati da questa istanza del programma o da una precedente.
    /// </summary>
    public static class ProcessDetector
    {
        public static List<RcloneProcessInfo> FindProcesses(string exeName)
        {
            var result = new List<RcloneProcessInfo>();
            if (string.IsNullOrEmpty(exeName)) return result;

            string safeName = exeName.Replace("'", "''");
            string query = "SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = '" + safeName + "'";

            using (var searcher = new ManagementObjectSearcher(query))
            using (var results = searcher.Get())
            {
                foreach (ManagementObject mo in results)
                {
                    result.Add(new RcloneProcessInfo
                    {
                        Pid = Convert.ToInt32(mo["ProcessId"]),
                        CommandLine = mo["CommandLine"] != null ? mo["CommandLine"].ToString() : "",
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// Trova, fra i processi rclone attivi, quello che sta montando questo
        /// specifico remote: la riga di comando deve contenere sia "nome:" che
        /// il punto di mount (entrambi, per evitare falsi positivi con nomi corti).
        /// </summary>
        public static int? FindMatchingPid(List<RcloneProcessInfo> processes, MountEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.RemoteName)) return null;
            string remoteToken = entry.RemoteName + ":";

            foreach (var p in processes)
            {
                if (string.IsNullOrEmpty(p.CommandLine)) continue;
                bool hasRemote = p.CommandLine.IndexOf(remoteToken, StringComparison.OrdinalIgnoreCase) >= 0;
                bool hasMountPoint = !string.IsNullOrEmpty(entry.MountPoint) &&
                    p.CommandLine.IndexOf(entry.MountPoint, StringComparison.OrdinalIgnoreCase) >= 0;
                if (hasRemote && hasMountPoint) return p.Pid;
            }
            return null;
        }
    }
}
