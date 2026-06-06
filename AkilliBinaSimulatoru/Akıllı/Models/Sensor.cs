using System;
using Akıllı.Interfaces; // DÜZELTİLDİ

namespace Akıllı.Models
{
    // 1. Soyutlama (Abstraction): 'abstract' kelimesi ile bu sınıftan doğrudan nesne üretilmesini engelliyoruz.
    // Sadece diğer sensörlere "şablon" (miras) olmak için var.
    public abstract class Sensor : IVeritabaniIslemleri
    {
        // 2. Kapsülleme (Encapsulation): Değişkenleri gizliyoruz (private), erişimi kontrollü Property'ler ile sağlıyoruz.
        private int _sensorId;
        private string _konum;
        protected double _guncelDeger; // Miras alan alt sınıflar (Sıcaklık, Işık) erişebilsin diye protected yaptık

        // Yeni öğrenenler için daha sade Property yazımı:
        public int SensorId
        {
            get { return _sensorId; }
            set { _sensorId = value; }
        }

        public string Konum
        {
            get { return _konum; }
            set { _konum = value; }
        }

        // Sadece okunabilir (Read-Only) property
        public double GuncelDeger
        {
            get { return _guncelDeger; }
        }

        // Kurucu Metot (Constructor): Sınıf ilk çağrıldığında çalışır
        public Sensor(int id, string konum)
        {
            SensorId = id;
            Konum = konum;
        }

        // 3. Çok Biçimlilik (Polymorphism) için hazırlık: 
        // Alt sınıfların kendi mantığına göre ezmesini (override) istediğimiz metot.
        public abstract void VeriOku();

        // Interface'den gelen zorunlu metot (Şimdilik Console'a yazdırıyor, ileride SQL'e bağlayacağız)
        public void VeritabaninaKaydet()
        {
            Console.WriteLine($"{Konum} konumundaki {SensorId} ID'li sensör verisi SQL'e eklendi. Değer: {GuncelDeger}");
        }
    }
}