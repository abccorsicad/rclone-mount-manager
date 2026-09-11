// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Ridimensiona una finestra in base alla dimensione "preferita" vera del
    /// suo contenuto, invece di un ClientSize fisso indovinato a mano (che
    /// lascia spazio vuoto se il contenuto e' piu' piccolo del previsto, o lo
    /// taglia se e' piu' grande — es. per via delle 8 lingue, il cui testo
    /// varia parecchio in lunghezza). Il ridimensionamento avviene UNA VOLTA,
    /// al momento della chiamata (tipicamente subito dopo aver costruito tutti
    /// i controlli): da li' in poi la finestra resta libera come qualunque
    /// altra finestra Sizable, l'utente puo' ingrandirla o rimpicciolirla a
    /// piacere senza che scatti automaticamente di nuovo.
    /// </summary>
    public static class FormSizing
    {
        /// <summary>
        /// Imposta il ClientSize del form sulla dimensione preferita di "content"
        /// (tipicamente il pannello radice con AutoSize=true che contiene tutto
        /// il resto), piu' un margine aggiuntivo a scelta. Se "content" ha gia'
        /// un suo Padding interno, passare marginRight/marginBottom a 0 evita di
        /// sommare due margini; altrimenti un valore piccolo (8-16px) da' un po'
        /// di respiro. Non propone mai una finestra piu' grande dell'area di
        /// lavoro dello schermo corrente, per non nascerne una parzialmente
        /// fuori vista su schermi piccoli.
        /// </summary>
        public static void FitToContent(Form form, Control content, int marginRight = 0, int marginBottom = 0)
        {
            var preferred = content.PreferredSize;
            int width = preferred.Width + marginRight;
            int height = preferred.Height + marginBottom;

            var workArea = Screen.FromControl(form).WorkingArea;
            width = Math.Min(width, workArea.Width - 40);
            height = Math.Min(height, workArea.Height - 40);

            form.ClientSize = new Size(width, height);
        }
    }
}
