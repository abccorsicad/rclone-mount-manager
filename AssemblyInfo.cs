// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Reflection;
using System.Runtime.InteropServices;

// Queste informazioni compaiono nella scheda "Dettagli" delle proprietà del
// file in Esplora risorse (nome prodotto, versione file, copyright...).
// AssemblyVersion/AssemblyFileVersion vengono riscritte automaticamente dal
// workflow GitHub Actions ad ogni release, facendole corrispondere al tag
// pubblicato (es. tag v1.2.0 -> versione "1.2.0.0"): il valore qui sotto
// conta solo per una compilazione locale con build.bat, dove nessuna
// sostituzione automatica ha luogo.

[assembly: AssemblyTitle("Rclone Mount Manager")]
[assembly: AssemblyDescription("GUI per montare spazi cloud e server remoti come dischi locali, tramite rclone e WinFsp")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("ABC Corsi")]
[assembly: AssemblyProduct("Rclone Mount Manager")]
[assembly: AssemblyCopyright("Copyright © 2026 Matteo Trasi - ABC Corsi")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

[assembly: ComVisible(false)]

[assembly: AssemblyVersion("1.1.2.0")]
[assembly: AssemblyFileVersion("1.1.2.0")]
