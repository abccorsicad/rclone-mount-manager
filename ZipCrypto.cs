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
    /// Crea e legge file .zip con uno o piu' file protetti da password, usando
    /// la cifratura "tradizionale" PKWARE (ZipCrypto) descritta nello standard
    /// ZIP: e' l'unico modo per ottenere uno zip con password senza librerie
    /// esterne (.NET Framework non la supporta nativamente). Non e' una
    /// cifratura forte per gli standard moderni, ma e' quella che i normali
    /// strumenti zip capiscono e chiedono la password per aprire.
    /// </summary>
    public static class ZipCrypto
    {
        private static readonly uint[] CrcTable = BuildCrcTable();

        private class WrittenEntry
        {
            public byte[] NameBytes;
            public uint Crc;
            public int DataLength;
            public long LocalHeaderOffset;
            public ushort DosTime;
            public ushort DosDate;
        }

        public static void CreateEncryptedZip(string zipPath, string entryName, byte[] content, string password)
        {
            CreateEncryptedZip(zipPath, new[] { new KeyValuePair<string, byte[]>(entryName, content) }, password);
        }

        /// <summary>
        /// Crea uno zip con piu' voci separate (ognuna cifrata indipendentemente
        /// con la stessa password), cosi' chi apre lo zip vede i file originali
        /// distinti invece di un unico blob.
        /// </summary>
        public static void CreateEncryptedZip(string zipPath, IEnumerable<KeyValuePair<string, byte[]>> entries, string password)
        {
            ushort dosTime, dosDate;
            ToDosDateTime(DateTime.Now, out dosTime, out dosDate);

            var written = new List<WrittenEntry>();

            using (var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
            using (var w = new BinaryWriter(fs))
            {
                foreach (var entry in entries)
                {
                    byte[] nameBytes = Encoding.UTF8.GetBytes(entry.Key);
                    byte[] content = entry.Value;
                    uint crc = Crc32(content);
                    byte[] encryptedData = EncryptData(content, password, crc);

                    long localHeaderOffset = fs.Position;

                    // --- Local file header ---
                    w.Write((uint)0x04034b50);
                    w.Write((ushort)20);   // version needed
                    w.Write((ushort)0x0001); // general purpose flag: bit 0 = crittografato
                    w.Write((ushort)0);    // compression method: 0 = store (nessuna compressione)
                    w.Write(dosTime);
                    w.Write(dosDate);
                    w.Write(crc);
                    w.Write((uint)encryptedData.Length); // compressed size (= 12 header + dati, con store)
                    w.Write((uint)content.Length);        // uncompressed size
                    w.Write((ushort)nameBytes.Length);
                    w.Write((ushort)0);    // extra field length
                    w.Write(nameBytes);
                    w.Write(encryptedData);

                    written.Add(new WrittenEntry
                    {
                        NameBytes = nameBytes,
                        Crc = crc,
                        DataLength = encryptedData.Length,
                        LocalHeaderOffset = localHeaderOffset,
                        DosTime = dosTime,
                        DosDate = dosDate,
                    });
                }

                long centralDirOffset = fs.Position;

                foreach (var e in written)
                {
                    // --- Central directory file header ---
                    w.Write((uint)0x02014b50);
                    w.Write((ushort)20);   // version made by
                    w.Write((ushort)20);   // version needed
                    w.Write((ushort)0x0001);
                    w.Write((ushort)0);
                    w.Write(e.DosTime);
                    w.Write(e.DosDate);
                    w.Write(e.Crc);
                    w.Write((uint)e.DataLength);
                    w.Write((uint)(e.DataLength - 12));
                    w.Write((ushort)e.NameBytes.Length);
                    w.Write((ushort)0);    // extra field length
                    w.Write((ushort)0);    // comment length
                    w.Write((ushort)0);    // disk number start
                    w.Write((ushort)0);    // internal attributes
                    w.Write((uint)0);      // external attributes
                    w.Write((uint)e.LocalHeaderOffset);
                    w.Write(e.NameBytes);
                }

                long centralDirSize = fs.Position - centralDirOffset;

                // --- End of central directory record ---
                w.Write((uint)0x06054b50);
                w.Write((ushort)0);    // numero di questo disco
                w.Write((ushort)0);    // disco dove inizia la central directory
                w.Write((ushort)written.Count);
                w.Write((ushort)written.Count);
                w.Write((uint)centralDirSize);
                w.Write((uint)centralDirOffset);
                w.Write((ushort)0);    // lunghezza commento
            }
        }

        /// <summary>
        /// Legge tutte le voci di uno zip protetto da password creato con
        /// CreateEncryptedZip. Lancia un'eccezione con messaggio comprensibile
        /// se la password e' sbagliata o il file non e' valido.
        /// </summary>
        public static Dictionary<string, byte[]> ReadEncryptedZip(string zipPath, string password)
        {
            var result = new Dictionary<string, byte[]>();

            using (var fs = new FileStream(zipPath, FileMode.Open, FileAccess.Read))
            using (var r = new BinaryReader(fs))
            {
                while (true)
                {
                    uint signature = r.ReadUInt32();
                    if (signature == 0x02014b50) break; // inizio della central directory: fine delle voci
                    if (signature != 0x04034b50)
                        throw new InvalidOperationException("Il file non è uno zip valido o è danneggiato.");

                    r.ReadUInt16(); // version needed
                    ushort flags = r.ReadUInt16();
                    ushort method = r.ReadUInt16();
                    r.ReadUInt16(); // time
                    r.ReadUInt16(); // date
                    uint crc = r.ReadUInt32();
                    uint compressedSize = r.ReadUInt32();
                    uint uncompressedSize = r.ReadUInt32();
                    ushort nameLen = r.ReadUInt16();
                    ushort extraLen = r.ReadUInt16();
                    string name = Encoding.UTF8.GetString(r.ReadBytes(nameLen));
                    r.ReadBytes(extraLen);

                    if ((flags & 0x0001) == 0)
                        throw new InvalidOperationException("Il file zip non è protetto da password.");
                    if (method != 0)
                        throw new InvalidOperationException("Formato zip non supportato (atteso senza compressione).");

                    byte[] encrypted = r.ReadBytes((int)compressedSize);
                    byte checkByte;
                    byte[] plain = DecryptData(encrypted, password, out checkByte);

                    byte expectedCheckByte = (byte)((crc >> 24) & 0xFF);
                    if (checkByte != expectedCheckByte)
                        throw new InvalidOperationException("Password errata.");
                    if (plain.Length != uncompressedSize || Crc32(plain) != crc)
                        throw new InvalidOperationException("Password errata o file danneggiato.");

                    result[name] = plain;
                }
            }
            return result;
        }


        // ---------------------------------------------------------------
        // Cifratura/decifratura ZipCrypto (algoritmo PKWARE tradizionale)
        // ---------------------------------------------------------------

        private static byte[] EncryptData(byte[] plain, string password, uint crc)
        {
            uint key0, key1, key2;
            InitKeys(password, out key0, out key1, out key2);

            var header = new byte[12];
            new Random().NextBytes(header);
            header[11] = (byte)((crc >> 24) & 0xFF); // byte di controllo standard (non-streaming)

            var output = new byte[12 + plain.Length];
            for (int i = 0; i < 12; i++)
            {
                byte b = header[i];
                output[i] = (byte)(b ^ DecryptByte(key2));
                UpdateKeys(b, ref key0, ref key1, ref key2);
            }
            for (int i = 0; i < plain.Length; i++)
            {
                byte b = plain[i];
                output[12 + i] = (byte)(b ^ DecryptByte(key2));
                UpdateKeys(b, ref key0, ref key1, ref key2);
            }
            return output;
        }

        private static byte[] DecryptData(byte[] encrypted, string password, out byte checkByte)
        {
            uint key0, key1, key2;
            InitKeys(password, out key0, out key1, out key2);

            byte lastHeaderByte = 0;
            for (int i = 0; i < 12; i++)
            {
                byte c = encrypted[i];
                byte b = (byte)(c ^ DecryptByte(key2));
                UpdateKeys(b, ref key0, ref key1, ref key2);
                lastHeaderByte = b;
            }
            checkByte = lastHeaderByte;

            var plain = new byte[encrypted.Length - 12];
            for (int i = 0; i < plain.Length; i++)
            {
                byte c = encrypted[12 + i];
                byte b = (byte)(c ^ DecryptByte(key2));
                UpdateKeys(b, ref key0, ref key1, ref key2);
                plain[i] = b;
            }
            return plain;
        }

        private static void InitKeys(string password, out uint key0, out uint key1, out uint key2)
        {
            key0 = 0x12345678;
            key1 = 0x23456789;
            key2 = 0x34567890;
            byte[] pwdBytes = Encoding.UTF8.GetBytes(password);
            for (int i = 0; i < pwdBytes.Length; i++)
                UpdateKeys(pwdBytes[i], ref key0, ref key1, ref key2);
        }

        private static void UpdateKeys(byte b, ref uint key0, ref uint key1, ref uint key2)
        {
            key0 = Crc32Update(key0, b);
            key1 = key1 + (key0 & 0xFF);
            key1 = key1 * 134775813 + 1;
            key2 = Crc32Update(key2, (byte)(key1 >> 24));
        }

        private static byte DecryptByte(uint key2)
        {
            ushort temp = (ushort)((key2 | 2) & 0xFFFF);
            return (byte)((temp * (temp ^ 1)) >> 8);
        }

        // ---------------------------------------------------------------
        // CRC-32 (usato sia per l'header zip sia dentro l'algoritmo ZipCrypto)
        // ---------------------------------------------------------------

        private static uint[] BuildCrcTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint c = i;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? (0xEDB88320 ^ (c >> 1)) : (c >> 1);
                table[i] = c;
            }
            return table;
        }

        private static uint Crc32Update(uint crc, byte b)
        {
            return (crc >> 8) ^ CrcTable[(crc ^ b) & 0xFF];
        }

        private static uint Crc32(byte[] data)
        {
            uint crc = 0xFFFFFFFF;
            foreach (byte b in data)
                crc = Crc32Update(crc, b);
            return crc ^ 0xFFFFFFFF;
        }

        private static void ToDosDateTime(DateTime dt, out ushort dosTime, out ushort dosDate)
        {
            dosTime = (ushort)(((dt.Hour & 0x1F) << 11) | ((dt.Minute & 0x3F) << 5) | ((dt.Second / 2) & 0x1F));
            dosDate = (ushort)((((dt.Year - 1980) & 0x7F) << 9) | ((dt.Month & 0xF) << 5) | (dt.Day & 0x1F));
        }
    }
}
