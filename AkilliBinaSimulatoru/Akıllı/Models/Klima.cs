using System;
using Akıllı.Patterns; // DÜZELTİLDİ

namespace Akıllı.Models
{
    // State Pattern'in merkezindeki "Context" (Bağlam) sınıfı
    public class Klima
    {
        // Klimanın o an hangi durumda (Bekleme, Isıtma, Soğutma) olduğunu tutan değişken
        public IHVACState MevcutDurum { get; set; }

        public Klima()
        {
            // Klima ilk açıldığında doğrudan "Bekleme (Tasarruf)" modunda başlasın
            MevcutDurum = new BeklemeDurumu();
        }

        // Sensörlerden veri geldikçe bu metodu çağıracağız
        public void SistemiGuncelle(double sicaklik, bool odadaBiriVarMi)
        {
            // Karar verme işini (if-else bloklarını) kendi içinde yapma! 
            // İşi, o anki durum sınıfına (State) devret. 
            MevcutDurum.DurumuKontrolEt(this, sicaklik, odadaBiriVarMi);
        }

        // Form ekranına bilgi yazdırmak için basit bir metot
        public string DurumBilgisiGetir()
        {
            // Mevcut durumu metin olarak geri döndürür (Örn: "BeklemeDurumu")
            return MevcutDurum.GetType().Name;
        }
    }
}