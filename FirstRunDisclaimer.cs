// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RcloneMountManager
{
    /// <summary>
    /// Disclaimer mostrato una sola volta, al primissimo avvio, prima di
    /// qualunque altra cosa (anche prima della scelta della lingua: a questo
    /// punto nessuna lingua e' ancora nota, quindi non si puo' usare Lang.Get
    /// per il suo testo). Sempre in inglese fisso, mai tradotto: e' un testo
    /// legale, non un testo dell'interfaccia. Il chiamante (Program.cs) decide
    /// cosa fare in base al DialogResult: OK prosegue, Annulla chiude subito
    /// tutto il programma, senza aprire nient'altro.
    /// </summary>
    public class FirstRunDisclaimer : Form
    {
        private const string DisclaimerText =
            "THE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR\r\n" +
            "IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,\r\n" +
            "FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE\r\n" +
            "AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER\r\n" +
            "LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,\r\n" +
            "OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN\r\n" +
            "THE SOFTWARE.";

        public FirstRunDisclaimer()
        {
            AppIcon.Apply(this);
            Text = "Disclaimer";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(560, 300);
            MinimumSize = new Size(420, 260);

            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = DisclaimerText,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9f),
                BackColor = SystemColors.Window,
            };

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                Height = 46,
            };
            // OK per primo: con FlowDirection.RightToLeft il PRIMO controllo
            // aggiunto finisce piu' a destra (comportamento contro-intuitivo di
            // WinForms, gia' visto altrove in questo programma) — cosi' OK resta
            // il piu' a destra di tutti, Annulla subito alla sua sinistra.
            var btnOk = new Button { Text = "OK", Width = 90, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Cancel", Width = 90, DialogResult = DialogResult.Cancel };
            bottomPanel.Controls.Add(btnOk);
            bottomPanel.Controls.Add(btnCancel);

            Controls.Add(txt);
            Controls.Add(bottomPanel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
