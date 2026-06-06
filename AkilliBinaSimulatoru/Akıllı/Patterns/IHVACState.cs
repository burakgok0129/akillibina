namespace Akıllı.Patterns // Güncellendi
{
    // HVAC (Klima/İklimlendirme) durumları için arayüz
    // Arayüzler sınıf değildir, sadece kural belirler. İçine kod yazılmaz.
    public interface IHVACState
    {
        // Tüm durum sınıfları bu metodu içermek zorunda!
        // Parametreler: Klimanın kendisi, ortam sıcaklığı ve odanın doluluk durumu
        void DurumuKontrolEt(Models.Klima klima, double ortamSicakligi, bool odadaBiriVarMi);
    }
}