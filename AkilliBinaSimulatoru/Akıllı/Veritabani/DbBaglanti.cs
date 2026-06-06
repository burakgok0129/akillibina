using System;
using System.Data.SqlClient;

namespace Akıllı.Veritabani
{
    // SINGLETON PATTERN: Veritabanı bağlantısının program boyunca sadece 1 kez oluşturulmasını sağlar.
    // Belleği yormaz, çok profesyonel bir yaklaşımdır.
    public class DbBaglanti
    {
        private static DbBaglanti _ornek;

        // DİKKAT: Initial Catalog kısmını "AkilliBina" olarak güncelledik.
        private string baglantiCumlesi = @"Data Source=.;Initial Catalog=AkilliBina;Integrated Security=True;";

        // Kurucu metodu private yapıyoruz ki dışarıdan "new DbBaglanti()" diye rastgele üretilemesin.
        private DbBaglanti() { }

        // Sisteme tek giriş noktası
        public static DbBaglanti OrnekGetir()
        {
            if (_ornek == null)
            {
                _ornek = new DbBaglanti();
            }
            return _ornek;
        }

        // Dışarıya SqlConnection (Bağlantı Borusu) veren metot
        public SqlConnection BaglantiyiAc()
        {
            SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }
    }
}