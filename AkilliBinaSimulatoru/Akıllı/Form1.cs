using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using Akıllı.Models;
using Akıllı.Patterns;
using Akıllı.Veritabani;
using Akıllı.Interfaces;
using Akıllı.UI;

namespace Akıllı
{
    public partial class Form1 : Form, ILogYayinlayici
    {
        private Klima benimKlimam;
        private SicaklikSensoru sicaklikSensoru;
        private IsikSensoru isikSensoru;

        // Açık olan Log pencerelerini hafızada tutacak liste
        private List<ILogGozlemci> gozlemciler = new List<ILogGozlemci>();

        private Panel pnlKartSensorler;
        private Panel pnlKartVarlik;
        private Panel pnlKartDurum;
        private Label lblKartBaslikSensor;
        private Label lblKartBaslikDurum;

        private const int KenarBosluk = 40;
        private const int UstIcerik = 80;
        private const int SolKartGenislik = 640;
        private const int SagKartGenislik = 460;
        private const int KolonAraligi = 48;

        public Form1()
        {
            InitializeComponent();
            ArayuzuModernlestir();

            benimKlimam = new Klima();
            sicaklikSensoru = new SicaklikSensoru(1, "Oturma Odası");
            isikSensoru = new IsikSensoru(2, "Oturma Odası");

            this.trackSicaklik.Scroll += new System.EventHandler(this.trackSicaklik_Scroll);
            this.trackIsik.Scroll += new System.EventHandler(this.trackIsik_Scroll);
        }

        public void GozlemciEkle(ILogGozlemci gozlemci)
        {
            gozlemciler.Add(gozlemci);
        }

        public void GozlemcilereHaberVer(string yeniLog)
        {
            foreach (var gozlemci in gozlemciler)
            {
                gozlemci.LogEklendi(yeniLog);
            }
        }

        private void ArayuzuModernlestir()
        {
            Tema.FormUygula(this);
            Tema.ArkaPlanGorseliUygula(this);
            this.Text = "Akıllı Bina Simülatörü";

            UstBaslikEkle();
            YerlesimiKur();

            if (btnSimuleEt != null)
                Tema.ButonUygula(btnSimuleEt, Tema.ButonTuru.Birincil);

            if (btnRaporAl != null)
                Tema.ButonUygula(btnRaporAl, Tema.ButonTuru.Vurgu);

            if (btnLoglariGor != null)
                Tema.ButonUygula(btnLoglariGor, Tema.ButonTuru.Ikincil);

            if (trackSicaklik != null)
                Tema.KaydiriciUygula(trackSicaklik);

            if (trackIsik != null)
                Tema.KaydiriciUygula(trackIsik);

            if (chkOdadaBiriVarMi != null)
                Tema.OnayKutusuUygula(chkOdadaBiriVarMi);

            if (lblSecilenSicaklik != null)
            {
                Tema.DegerEtiketi(lblSecilenSicaklik);
                lblSecilenSicaklik.AutoSize = false;
            }

            if (lblSecilenIsik != null)
            {
                Tema.DegerEtiketi(lblSecilenIsik);
                lblSecilenIsik.AutoSize = false;
            }

            if (lblSicaklik != null) Tema.DurumEtiketi(lblSicaklik);
            if (lblIsik != null) Tema.DurumEtiketi(lblIsik);
            if (lblKlima != null) Tema.DurumEtiketi(lblKlima);
            if (lblAydinlatma != null) Tema.DurumEtiketi(lblAydinlatma);

            if (trackSicaklik != null && lblSecilenSicaklik != null)
                lblSecilenSicaklik.Text = $"Seçilen: {trackSicaklik.Value} °C";

            if (trackIsik != null && lblSecilenIsik != null)
                lblSecilenIsik.Text = $"Seçilen: % {trackIsik.Value}";
        }

        private void UstBaslikEkle()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(190, 11, 17, 26)
            };

            var lblBaslik = new Label
            {
                Text = "Akıllı Bina Simülatörü",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.FontBaslik,
                ForeColor = Tema.Metin,
                BackColor = Color.Transparent
            };

            var lblAlt = new Label
            {
                Text = "Sensör simülasyonu · HVAC · Aydınlatma",
                Dock = DockStyle.Bottom,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.FontKucuk,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.Transparent
            };

            header.Height = 64;
            header.Controls.Add(lblAlt);
            header.Controls.Add(lblBaslik);
            Controls.Add(header);
            header.BringToFront();
        }

        private void YerlesimiKur()
        {
            pnlKartSensorler = Tema.KartPanelOlustur(0, 0, SolKartGenislik, 218);
            pnlKartVarlik = Tema.KartPanelOlustur(0, 0, SolKartGenislik, 76);
            pnlKartDurum = Tema.KartPanelOlustur(0, 0, SagKartGenislik, 300);

            lblKartBaslikSensor = KartBaslikOlustur("Sensör Girdileri");
            lblKartBaslikDurum = KartBaslikOlustur("Sistem Durumu");

            pnlKartSensorler.Controls.Add(lblKartBaslikSensor);
            pnlKartDurum.Controls.Add(lblKartBaslikDurum);

            pnlKartSensorler.Controls.Add(trackSicaklik);
            pnlKartSensorler.Controls.Add(lblSecilenSicaklik);
            pnlKartSensorler.Controls.Add(trackIsik);
            pnlKartSensorler.Controls.Add(lblSecilenIsik);

            pnlKartVarlik.Controls.Add(chkOdadaBiriVarMi);

            pnlKartDurum.Controls.Add(lblSicaklik);
            pnlKartDurum.Controls.Add(lblIsik);
            pnlKartDurum.Controls.Add(lblKlima);
            pnlKartDurum.Controls.Add(lblAydinlatma);

            Controls.Add(pnlKartSensorler);
            Controls.Add(pnlKartVarlik);
            Controls.Add(pnlKartDurum);

            Resize += Form1_Resize;
            YerlesimiGuncelle();
        }

        private static Label KartBaslikOlustur(string metin)
        {
            return new Label
            {
                Text = metin,
                AutoSize = false,
                Height = 22,
                ForeColor = Tema.MetinSoluk,
                Font = Tema.FontAltBaslik,
                BackColor = Color.Transparent
            };
        }

        private void YerlesimiGuncelle()
        {
            int toplamGenislik = SolKartGenislik + KolonAraligi + SagKartGenislik;
            int solX = Math.Max(KenarBosluk, (ClientSize.Width - toplamGenislik) / 2);
            int sagX = solX + SolKartGenislik + KolonAraligi;

            pnlKartSensorler.SetBounds(solX, UstIcerik, SolKartGenislik, 218);
            SensorKartiIcYerlesim();

            int varlikY = UstIcerik + 218 + 16;
            pnlKartVarlik.SetBounds(solX, varlikY, SolKartGenislik, 76);
            chkOdadaBiriVarMi.Location = new Point(20, 26);

            int simuleY = varlikY + 76 + 16;
            btnSimuleEt.SetBounds(solX, simuleY, SolKartGenislik, 52);

            pnlKartDurum.SetBounds(sagX, UstIcerik, SagKartGenislik, 300);
            DurumKartiIcYerlesim();

            int btnY = UstIcerik + 300 + 16;
            btnRaporAl.SetBounds(sagX + SagKartGenislik - 110, btnY, 100, 40);
            btnLoglariGor.SetBounds(sagX + SagKartGenislik - 220, btnY, 100, 40);

            pnlKartSensorler.SendToBack();
            pnlKartVarlik.SendToBack();
            pnlKartDurum.SendToBack();
        }

        private void SensorKartiIcYerlesim()
        {
            const int pad = 20;
            int degerGenislik = 140;
            int trackGenislik = SolKartGenislik - (pad * 2) - degerGenislik - 12;

            lblKartBaslikSensor.SetBounds(pad, 14, SolKartGenislik - pad * 2, 22);

            trackSicaklik.SetBounds(pad, 48, trackGenislik, 36);
            lblSecilenSicaklik.SetBounds(pad + trackGenislik + 12, 52, degerGenislik, 28);
            lblSecilenSicaklik.TextAlign = ContentAlignment.MiddleRight;

            trackIsik.SetBounds(pad, 118, trackGenislik, 36);
            lblSecilenIsik.SetBounds(pad + trackGenislik + 12, 122, degerGenislik, 28);
            lblSecilenIsik.TextAlign = ContentAlignment.MiddleRight;
        }

        private void DurumKartiIcYerlesim()
        {
            const int pad = 24;
            int satirYukseklik = 52;
            int etiketGenislik = SagKartGenislik - pad * 2;

            lblKartBaslikDurum.SetBounds(pad, 14, etiketGenislik, 22);

            lblSicaklik.SetBounds(pad, 48, etiketGenislik, satirYukseklik);
            lblIsik.SetBounds(pad, 48 + satirYukseklik, etiketGenislik, satirYukseklik);
            lblKlima.SetBounds(pad, 48 + satirYukseklik * 2, etiketGenislik, satirYukseklik);
            lblAydinlatma.SetBounds(pad, 48 + satirYukseklik * 3, etiketGenislik, satirYukseklik);

            foreach (var lbl in new[] { lblSicaklik, lblIsik, lblKlima, lblAydinlatma })
            {
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (pnlKartSensorler != null)
            {
                YerlesimiGuncelle();
                pnlKartSensorler.Invalidate();
                pnlKartVarlik.Invalidate();
                pnlKartDurum.Invalidate();
            }
        }

        private void SistemiCalistir()
        {
            sicaklikSensoru.DegerAyarla(trackSicaklik.Value);
            isikSensoru.DegerAyarla(trackIsik.Value);
            bool odadaBiriVarMi = chkOdadaBiriVarMi.Checked;

            benimKlimam.SistemiGuncelle(sicaklikSensoru.GuncelDeger, odadaBiriVarMi);

            string aydinlatmaDurumu = (isikSensoru.GuncelDeger < 50 && odadaBiriVarMi) ? "AÇIK" : "KAPALI";
            string klimaDurumMetni = benimKlimam.DurumBilgisiGetir();

            lblSicaklik.Text = $"Sıcaklık: {sicaklikSensoru.GuncelDeger} °C";
            lblIsik.Text = $"Işık Seviyesi: % {isikSensoru.GuncelDeger}";
            lblKlima.Text = $"Klima Durumu: {klimaDurumMetni}";

            if (klimaDurumMetni == "SogutmaDurumu") lblKlima.ForeColor = Tema.Birincil;
            else if (klimaDurumMetni == "IsitmaDurumu") lblKlima.ForeColor = Tema.Vurgu;
            else lblKlima.ForeColor = Tema.Basari;

            lblAydinlatma.Text = $"Aydınlatma: {aydinlatmaDurumu}";
            if (aydinlatmaDurumu == "AÇIK") lblAydinlatma.ForeColor = Color.FromArgb(250, 204, 21);
            else lblAydinlatma.ForeColor = Tema.MetinSoluk;

            // Form1'de tarih seçici olmadığı için direkt o anın saatini ve tarihini alıyoruz
            DateTime secilenTarih = DateTime.Now;

            VeritabaninaKaydet(sicaklikSensoru.GuncelDeger, klimaDurumMetni, aydinlatmaDurumu, secilenTarih);

            string yeniLogMesaji = $"{secilenTarih:dd.MM.yyyy HH:mm:ss} | Sıc: {sicaklikSensoru.GuncelDeger}°C | Klima: {klimaDurumMetni} | Işık: {aydinlatmaDurumu}";
            GozlemcilereHaberVer(yeniLogMesaji);
        }

        private void VeritabaninaKaydet(double sicaklik, string klimaDurum, string aydinlatmaDurum, DateTime kayitTarihi)
        {
            try
            {
                DbBaglanti baglantiSinifi = DbBaglanti.OrnekGetir();
                using (SqlConnection baglanti = baglantiSinifi.BaglantiyiAc())
                {
                    string sorgu = "INSERT INTO SistemLoglari (Tarih, Sicaklik, KlimaDurumu, AydinlatmaDurumu) VALUES (@tarih, @sicaklik, @klima, @aydinlatma)";
                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@tarih", kayitTarihi);
                        komut.Parameters.AddWithValue("@sicaklik", sicaklik);
                        komut.Parameters.AddWithValue("@klima", klimaDurum);
                        komut.Parameters.AddWithValue("@aydinlatma", aydinlatmaDurum);
                        komut.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                // ListBox sildiğimiz için hata durumunu mesaj kutusuna çevirdik
                MessageBox.Show("SQL Hatası: Veritabanı bağlantınızı kontrol edin.", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimuleEt_Click(object sender, EventArgs e)
        {
            SistemiCalistir();
        }

        // Ana sayfadan logları açan buton
        private void button1_Click(object sender, EventArgs e)
        {
            LogForm frmLog = new LogForm();
            GozlemciEkle(frmLog);
            frmLog.Show();
        }

        private void btnRaporAl_Click(object sender, EventArgs e)
        {
            try
            {
                // Ana sayfada filtre kalmadığı için Tüm Zamanlar raporu verecek
                string secilenFiltre = "Tüm Zamanlar";
                string tarihSart = "";

                DbBaglanti baglantiSinifi = DbBaglanti.OrnekGetir();
                int beklemeSayisi = 0;
                int toplamKayit = 0;
                int kapaliIsikSayisi = 0;

                using (SqlConnection baglanti = baglantiSinifi.BaglantiyiAc())
                {
                    string sqlToplam = $"SELECT COUNT(*) FROM SistemLoglari {tarihSart}";
                    SqlCommand cmdToplam = new SqlCommand(sqlToplam, baglanti);
                    toplamKayit = (int)cmdToplam.ExecuteScalar();

                    string sartiBirlestir = (tarihSart == "") ? "WHERE" : tarihSart + " AND";

                    string sqlBekleme = $"SELECT COUNT(*) FROM SistemLoglari {sartiBirlestir} KlimaDurumu = 'BeklemeDurumu'";
                    SqlCommand cmdBekleme = new SqlCommand(sqlBekleme, baglanti);
                    beklemeSayisi = (int)cmdBekleme.ExecuteScalar();

                    string sqlIsik = $"SELECT COUNT(*) FROM SistemLoglari {sartiBirlestir} AydinlatmaDurumu = 'KAPALI'";
                    SqlCommand cmdIsik = new SqlCommand(sqlIsik, baglanti);
                    kapaliIsikSayisi = (int)cmdIsik.ExecuteScalar();
                }

                if (toplamKayit == 0)
                {
                    MessageBox.Show($"{secilenFiltre} için henüz simülasyon kaydı yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double enerjiTasarrufOrani = ((double)beklemeSayisi / toplamKayit) * 100;
                double aydinlatmaTasarrufOrani = ((double)kapaliIsikSayisi / toplamKayit) * 100;
                double tahminiFaturaDususu = (beklemeSayisi * 12.5) + (kapaliIsikSayisi * 3.2);

                string raporMetni = $"📊 {secilenFiltre.ToUpper()} ENERJİ TASARRUF RAPORU 📊\n\n";
                raporMetni += $"Toplam Sistem Aktivitesi: {toplamKayit} kez\n";
                raporMetni += $"Klima Bekleme (Tasarruf) Durumu: {beklemeSayisi} kez ( %{enerjiTasarrufOrani.ToString("0.0")} Tasarruf )\n";
                raporMetni += $"Önlenen Gereksiz Aydınlatma: {kapaliIsikSayisi} kez ( %{aydinlatmaTasarrufOrani.ToString("0.0")} Tasarruf )\n\n";
                raporMetni += "--------------------------------------------------\n";
                raporMetni += $"🏆 BU DÖNEMKİ TAHMİNİ FATURA KAZANCINIZ: {tahminiFaturaDususu.ToString("0.00")} TL\n";

                MessageBox.Show(raporMetni, "Akıllı Bina - Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Veritabanına ulaşılamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void trackSicaklik_Scroll(object sender, EventArgs e)
        {
            if (lblSecilenSicaklik != null) lblSecilenSicaklik.Text = $"Seçilen: {trackSicaklik.Value} °C";
        }

        private void trackIsik_Scroll(object sender, EventArgs e)
        {
            if (lblSecilenIsik != null) lblSecilenIsik.Text = $"Seçilen: % {trackIsik.Value}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            YerlesimiGuncelle();
        }
    }
}