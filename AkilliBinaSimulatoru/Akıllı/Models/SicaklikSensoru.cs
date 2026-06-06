using System;

namespace Akıllı.Models
{
    // Kalıtım (Inheritance): SicaklikSensoru, Sensor sınıfından miras alır
    public class SicaklikSensoru : Sensor
    {
        public SicaklikSensoru(int id, string konum) : base(id, konum)
        {
            // Artık Random nesnesine ihtiyacımız yok, sildik.
        }

        // KULLANICI ETKİLEŞİMİ: Formdan gelen manuel değeri ayarlamak için yeni metot
        public void DegerAyarla(double yeniDeger)
        {
            _guncelDeger = yeniDeger;
        }

        // Temel sınıftaki (Sensor) zorunlu metot. 
        // Artık rastgele değer üretmeyeceği için içini boş bırakıyoruz.
        public override void VeriOku()
        {
            // Değeri formdan TrackBar ile gönderdiğimiz için burada işlem yapmıyoruz.
        }
    }
}