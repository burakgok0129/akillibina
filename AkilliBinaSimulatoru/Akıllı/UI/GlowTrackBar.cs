using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Akıllı.UI
{
    /// <summary>
    /// Referans görsele uyumlu cyan-teal kaydırıcı (TrackBar ile aynı Value/Scroll API).
    /// </summary>
    public class GlowTrackBar : UserControl
    {
        private int _value;
        private int _minimum;
        private int _maximum = 100;

        public new event EventHandler Scroll;

        public int Value
        {
            get => _value;
            set
            {
                int yeni = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_value == yeni) return;
                _value = yeni;
                Invalidate();
            }
        }

        public int Minimum
        {
            get => _minimum;
            set { _minimum = value; DegeriSinirla(); Invalidate(); }
        }

        public int Maximum
        {
            get => _maximum;
            set { _maximum = value; DegeriSinirla(); Invalidate(); }
        }

        public GlowTrackBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Height = 36;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        private void DegeriSinirla()
        {
            _value = Math.Max(_minimum, Math.Min(_maximum, _value));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padY = Height / 2;
            int padX = 8;
            int trackSol = padX;
            int trackSag = Width - padX;
            int trackGen = Math.Max(1, trackSag - trackSol);

            float oran = (_maximum == _minimum) ? 0f : (float)(_value - _minimum) / (_maximum - _minimum);
            int thumbX = trackSol + (int)(trackGen * oran);

            using (var trackFirca = new Pen(Tema.TrackCizgi, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(trackFirca, trackSol, padY, trackSag, padY);

            if (thumbX > trackSol)
            {
                var dolgu = new Rectangle(trackSol, padY - 2, thumbX - trackSol, 4);
                using (var grad = new LinearGradientBrush(dolgu, Tema.CyanParlak, Tema.TealParlak, 0f))
                    g.FillRectangle(grad, dolgu);
            }

            using (var parlama = new SolidBrush(Color.FromArgb(50, Tema.CyanParlak)))
                g.FillEllipse(parlama, thumbX - 14, padY - 14, 28, 28);

            using (var dis = new Pen(Tema.CyanParlak, 2f))
            using (var ic = new SolidBrush(Color.FromArgb(220, 11, 17, 26)))
            {
                g.FillEllipse(ic, thumbX - 9, padY - 9, 18, 18);
                g.DrawEllipse(dis, thumbX - 9, padY - 9, 18, 18);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            DegerGuncelle(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
                DegerGuncelle(e.X);
        }

        private void DegerGuncelle(int x)
        {
            int padX = 8;
            int trackGen = Math.Max(1, Width - padX * 2);
            float oran = (float)(x - padX) / trackGen;
            oran = Math.Max(0f, Math.Min(1f, oran));
            int yeni = _minimum + (int)Math.Round(oran * (_maximum - _minimum));
            if (yeni != _value)
            {
                _value = yeni;
                Invalidate();
                Scroll?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
