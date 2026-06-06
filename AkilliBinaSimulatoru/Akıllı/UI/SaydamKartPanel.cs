using System.Drawing;
using System.Windows.Forms;

namespace Akıllı.UI
{
    /// <summary>
    /// Form arka plan görseli üzerinde yarı saydam kart görünümü.
    /// </summary>
    public class SaydamKartPanel : Panel
    {
        public SaydamKartPanel()
        {
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.None;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var form = FindForm();
            if (form?.BackgroundImage != null)
            {
                Point ekran = PointToScreen(Point.Empty);
                Point formda = form.PointToClient(ekran);
                e.Graphics.DrawImage(
                    form.BackgroundImage,
                    new Rectangle(-formda.X, -formda.Y, form.ClientSize.Width, form.ClientSize.Height));
            }
            else
            {
                e.Graphics.Clear(Tema.ArkaplanKoyu);
            }

            using (var dolgu = new SolidBrush(Tema.KartSaydam))
            using (var cerceve = new Pen(Tema.CyanKenarlik, 1f))
            {
                e.Graphics.FillRectangle(dolgu, ClientRectangle);
                var ic = ClientRectangle;
                ic.Width -= 1;
                ic.Height -= 1;
                e.Graphics.DrawRectangle(cerceve, ic);
            }
        }
    }
}
