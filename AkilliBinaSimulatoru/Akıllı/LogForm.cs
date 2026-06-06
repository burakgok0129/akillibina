using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient; // YENİ: SQL işlemleri için gerekli
using Akıllı.Interfaces;
using Akıllı.Veritabani; // YENİ: DbBaglanti sınıfımıza ulaşmak için gerekli
using Akıllı.UI;

namespace Akıllı
{
    public partial class LogForm : Form, ILogGozlemci
    {
        public LogForm()
        {
            InitializeComponent();
            ArayuzuModernlestir();

            // YENİ EKLENDİ: Form açılır açılmaz veritabanına gidip son işlemleri çeker
            GecmisLoglariYukle();

            cmbFiltre.Items.Clear();
            cmbFiltre.Items.Add("Bugün");
            cmbFiltre.Items.Add("Bu Hafta");
            cmbFiltre.Items.Add("Bu Ay");
            cmbFiltre.Items.Add("Tüm Zamanlar");
            cmbFiltre.SelectedIndex = 0;
        }

        // --- OBSERVER: SAYFA AÇIKKEN GELEN YENİ VERİLERİ YAKALAR ---
        public void LogEklendi(string yeniLog)
        {
            if (lstLog != null)
            {
                lstLog.Items.Insert(0, yeniLog);
            }
        }

        private void FiltreliLogGetir()
        {
            if (lstLog == null) return;
            lstLog.Items.Clear();

            try
            {
                DateTime secilenTarih = dtpTarih != null ? dtpTarih.Value : DateTime.Now;
                string secilenFiltre = cmbFiltre?.SelectedItem?.ToString() ?? "Bugün";

                Akıllı.Veritabani.DbBaglanti baglantiSinifi = Akıllı.Veritabani.DbBaglanti.OrnekGetir();
                using (System.Data.SqlClient.SqlConnection baglanti = baglantiSinifi.BaglantiyiAc())
                {
                    string sorgu = "SELECT Tarih, Sicaklik, KlimaDurumu, AydinlatmaDurumu FROM SistemLoglari ";
                    string sart = "";

                    if (secilenFiltre == "Bugün")
                        sart = "WHERE CAST(Tarih as DATE) = CAST(@tarih as DATE) ";
                    else if (secilenFiltre == "Bu Hafta")
                        sart = "WHERE Tarih >= DATEADD(day, -7, @tarih) AND Tarih <= @tarih "; // Son 7 günü getirir
                    else if (secilenFiltre == "Bu Ay")
                        sart = "WHERE MONTH(Tarih) = MONTH(@tarih) AND YEAR(Tarih) = YEAR(@tarih) ";
                    else
                        sart = "";

                    sorgu += sart + " ORDER BY Tarih DESC";

                    using (System.Data.SqlClient.SqlCommand komut = new System.Data.SqlClient.SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@tarih", secilenTarih);
                        using (System.Data.SqlClient.SqlDataReader okuyucu = komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                string log = $"{Convert.ToDateTime(okuyucu["Tarih"]):dd.MM.yyyy HH:mm:ss} | Sıc: {okuyucu["Sicaklik"]}°C | Klima: {okuyucu["KlimaDurumu"]} | Işık: {okuyucu["AydinlatmaDurumu"]}";
                                lstLog.Items.Add(log);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- YENİ METOT: SAYFA AÇILMADAN ÖNCEKİ GEÇMİŞ VERİLERİ SQL'DEN ÇEKER ---
        private void GecmisLoglariYukle()
        {
            if (lstLog == null) return;
            lstLog.Items.Clear(); // Önce listeyi temizle

            try
            {
                DbBaglanti baglantiSinifi = DbBaglanti.OrnekGetir();
                using (SqlConnection baglanti = baglantiSinifi.BaglantiyiAc())
                {
                    // Veritabanındaki en güncel 100 kaydı (Tarihe göre azalan sırayla) çekiyoruz
                    string sorgu = "SELECT TOP 100 Tarih, Sicaklik, KlimaDurumu, AydinlatmaDurumu FROM SistemLoglari ORDER BY Tarih DESC";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        using (SqlDataReader okuyucu = komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                DateTime tarih = Convert.ToDateTime(okuyucu["Tarih"]);
                                double sic = Convert.ToDouble(okuyucu["Sicaklik"]);
                                string klm = okuyucu["KlimaDurumu"].ToString();
                                string ayd = okuyucu["AydinlatmaDurumu"].ToString();

                                string logMesaji = $"{tarih:dd.MM.yyyy HH:mm:ss} | Sıc: {sic}°C | Klima: {klm} | Işık: {ayd}";
                                // ListBox'ın en altına sırayla ekler (Sorgu zaten DESC olduğu için en yeniler üstte kalır)
                                lstLog.Items.Add(logMesaji);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                lstLog.Items.Add("SQL Hatası: Geçmiş loglar çekilemedi. Veritabanı bağlantınızı kontrol edin.");
            }
        }

        private void ArayuzuModernlestir()
        {
            Tema.FormUygula(this);
            this.Text = "Akıllı Bina — Canlı Log Akışı";
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;

            if (pnlFiltre != null)
                Tema.PanelUygula(pnlFiltre);

            if (label2 != null)
                Tema.BaslikEtiketi(label2, "Log Filtreleri");

            if (label1 != null) Tema.FiltreEtiketi(label1);
            if (label3 != null) Tema.FiltreEtiketi(label3);

            if (cmbFiltre != null)
                Tema.ComboBoxUygula(cmbFiltre);

            if (dtpTarih != null)
                Tema.TarihSeciciUygula(dtpTarih);

            if (btnKapat != null)
                Tema.ButonUygula(btnKapat, Tema.ButonTuru.Tehlike);

            if (lstLog != null)
                Tema.ListeUygula(lstLog);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            FiltreliLogGetir();
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltreliLogGetir();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}