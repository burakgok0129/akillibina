using System;

namespace Akıllı.Interfaces // Güncellendi
{
    // Cihazların veya sensörlerin veritabanına kayıt standardını belirler
    // Interface'ler (Arayüzler) sadece kural koyar, işi yapmaz. İşi, bu arayüzü kullanan sınıflar yapar.
    public interface IVeritabaniIslemleri
    {
        void VeritabaninaKaydet();
    }
}