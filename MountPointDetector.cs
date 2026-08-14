// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace RcloneMountManager
{
    /// <summary>
    /// Verifica concreta (non basata sul solo processo) che un mount sia
    /// comparso su disco: per una lettera, che risulti pronta; per una
    /// cartella NTFS, che sia diventata un reparse point (e' cosi' che
    /// WinFsp la monta).
    /// </summary>
    public static class MountPointDetector
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern uint GetFileAttributes(string lpFileName);

        private const uint FILE_ATTRIBUTE_REPARSE_POINT = 0x400;
        private const uint INVALID_FILE_ATTRIBUTES = 0xFFFFFFFF;

        public static bool IsMounted(MountEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.MountPoint)) return false;

            try
            {
                if (MountPointKind.IsDriveLetter(entry.MountPoint))
                {
                    string root = entry.MountPoint.EndsWith(":") ? entry.MountPoint + "\\" : entry.MountPoint;
                    var drive = new DriveInfo(root);
                    return drive.IsReady;
                }

                return IsReparsePoint(entry.MountPoint);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsReparsePoint(string path)
        {
            uint attrs = GetFileAttributes(path);
            if (attrs == INVALID_FILE_ATTRIBUTES) return false;
            return (attrs & FILE_ATTRIBUTE_REPARSE_POINT) != 0;
        }
    }
}
