using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Akıllı.UI
{
    /// <summary>
    /// Form1 ve LogForm için ortak renk paleti ve kontrol stilleri.
    /// </summary>
    public static class Tema
    {
        // Referans arka plan görseli paleti
        public static readonly Color ArkaplanKoyu = Color.FromArgb(11, 17, 26);
        public static readonly Color Arkaplan = Color.FromArgb(16, 24, 32);
        public static readonly Color Yuzey = Color.FromArgb(33, 38, 45);
        public static readonly Color YuzeyAcik = Color.FromArgb(48, 54, 61);
        public static readonly Color Kenarlik = Color.FromArgb(55, 62, 72);

        public static readonly Color CyanParlak = Color.FromArgb(128, 223, 255);
        public static readonly Color TealParlak = Color.FromArgb(77, 182, 172);
        public static readonly Color CyanKenarlik = Color.FromArgb(100, 180, 220);
        public static readonly Color KartSaydam = Color.FromArgb(165, 11, 17, 26);
        public static readonly Color TrackCizgi = Color.FromArgb(80, 100, 120);

        public static readonly Color Birincil = Color.FromArgb(128, 223, 255);
        public static readonly Color BirincilKoyu = Color.FromArgb(56, 189, 248);
        public static readonly Color Ikincil = Color.FromArgb(77, 182, 172);
        public static readonly Color Vurgu = Color.FromArgb(251, 146, 60);
        public static readonly Color Tehlike = Color.FromArgb(248, 113, 113);
        public static readonly Color Basari = Color.FromArgb(174, 213, 129);

        public static readonly Color Metin = Color.FromArgb(240, 248, 255);
        public static readonly Color MetinSoluk = Color.FromArgb(160, 180, 200);
        public static readonly Color MetinVurgu = Color.FromArgb(186, 230, 253);

        public static readonly Font FontAile = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font FontBaslik = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        public static readonly Font FontAltBaslik = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        public static readonly Font FontDurum = new Font("Segoe UI", 14F, FontStyle.Regular);
        public static readonly Font FontKucuk = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FontMono = new Font("Consolas", 10F, FontStyle.Regular);

        public enum ButonTuru
        {
            Birincil,
            Ikincil,
            Vurgu,
            Tehlike
        }

        public static void FormUygula(Form form)
        {
            form.BackColor = ArkaplanKoyu;
            form.ForeColor = Metin;
            form.Font = FontAile;
        }

        public static void ArkaPlanGorseliUygula(Form form)
        {
            string yol = Path.Combine(Application.StartupPath, "Resources", "Background.png");
            if (!File.Exists(yol))
                return;

            form.BackgroundImage = Image.FromFile(yol);
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public static SaydamKartPanel KartPanelOlustur(int x, int y, int genislik, int yukseklik)
        {
            var panel = new SaydamKartPanel
            {
                Location = new Point(x, y),
                Size = new Size(genislik, yukseklik)
            };
            CiftTamponlama(panel);
            return panel;
        }

        public static void SaydamBaslikPaneli(Panel panel)
        {
            panel.BackColor = Color.FromArgb(190, 11, 17, 26);
            panel.ForeColor = Metin;
        }

        public static void BaslikEtiketi(Label label, string metin)
        {
            label.Text = metin;
            label.ForeColor = Metin;
            label.Font = FontAltBaslik;
            label.BackColor = Color.Transparent;
        }

        public static void DurumEtiketi(Label label)
        {
            label.ForeColor = MetinVurgu;
            label.Font = FontDurum;
            label.BackColor = Color.Transparent;
        }

        public static void DegerEtiketi(Label label)
        {
            label.ForeColor = Birincil;
            label.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label.BackColor = Color.Transparent;
        }

        public static void ButonUygula(Button btn, ButonTuru tur)
        {
            Color kenar;
            Color hoverDolgu;
            switch (tur)
            {
                case ButonTuru.Ikincil:
                    kenar = TealParlak;
                    hoverDolgu = Color.FromArgb(120, 77, 182, 172);
                    break;
                case ButonTuru.Vurgu:
                    kenar = Vurgu;
                    hoverDolgu = Color.FromArgb(120, 251, 146, 60);
                    break;
                case ButonTuru.Tehlike:
                    kenar = Tehlike;
                    hoverDolgu = Color.FromArgb(120, 248, 113, 113);
                    break;
                default:
                    kenar = CyanParlak;
                    hoverDolgu = Color.FromArgb(140, 128, 223, 255);
                    break;
            }

            GhostButonUygula(btn, kenar, hoverDolgu, tur == ButonTuru.Birincil);
        }

        public static void GhostButonUygula(Button btn, Color kenarRenk, Color hoverDolgu, bool vurgulu = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = vurgulu ? 2 : 1;
            btn.FlatAppearance.BorderColor = kenarRenk;
            btn.ForeColor = Metin;
            btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = vurgulu ? Color.FromArgb(70, 20, 40, 55) : Color.FromArgb(45, 11, 17, 26);
            btn.FlatAppearance.MouseOverBackColor = hoverDolgu;
            btn.FlatAppearance.MouseDownBackColor = hoverDolgu;
        }

        public static void KaydiriciUygula(GlowTrackBar track)
        {
            track.BackColor = Color.Transparent;
        }

        public static void OnayKutusuUygula(CheckBox chk)
        {
            chk.ForeColor = Metin;
            chk.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chk.BackColor = Color.Transparent;
        }

        public static void PanelUygula(Panel panel)
        {
            panel.BackColor = Yuzey;
            panel.ForeColor = Metin;
            panel.Padding = new Padding(12, 8, 12, 8);
        }

        public static void ComboBoxUygula(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = YuzeyAcik;
            cmb.ForeColor = Metin;
            cmb.Font = FontAile;
        }

        public static void TarihSeciciUygula(DateTimePicker dtp)
        {
            dtp.CalendarForeColor = Metin;
            dtp.CalendarMonthBackground = YuzeyAcik;
            dtp.CalendarTitleBackColor = Yuzey;
            dtp.CalendarTitleForeColor = Metin;
            dtp.CalendarTrailingForeColor = MetinSoluk;
            dtp.BackColor = YuzeyAcik;
            dtp.ForeColor = Metin;
            dtp.Font = FontAile;
        }

        public static void ListeUygula(ListBox lst)
        {
            lst.BackColor = YuzeyAcik;
            lst.ForeColor = MetinSoluk;
            lst.BorderStyle = BorderStyle.None;
            lst.Font = FontMono;
            lst.IntegralHeight = false;
        }

        public static void FiltreEtiketi(Label lbl)
        {
            lbl.ForeColor = MetinSoluk;
            lbl.Font = FontKucuk;
            lbl.BackColor = Color.Transparent;
        }

        private static void CiftTamponlama(Control control)
        {
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, control, new object[] { true });
        }
    }
}
