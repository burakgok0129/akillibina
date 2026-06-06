using System;
using Akıllı.Models; // DÜZELTİLDİ

namespace Akıllı.Patterns
{

    // Sistem tasarruf modundayken bu sınıf çalışır
    public class BeklemeDurumu : IHVACState
{
    public void DurumuKontrolEt(Akıllı.Models.Klima klima, double ortamSicakligi, bool odadaBiriVarMi) // Güncellendi
    {
        // Eğer odada biri varsa sıcaklığa bakarak karar ver
        if (odadaBiriVarMi == true)
        {
            if (ortamSicakligi > 25)
            {
                // Sıcaklık 25'ten büyükse soğutmaya geç
                klima.MevcutDurum = new SogutmaDurumu();
            }
            else if (ortamSicakligi < 20)
            {
                // Sıcaklık 20'den küçükse ısıtmaya geç
                klima.MevcutDurum = new IsitmaDurumu();
            }
        }
        // Odada kimse yoksa veya sıcaklık 20-25 arasındaysa bir şey yapma, beklemede kal.
    }
}
}