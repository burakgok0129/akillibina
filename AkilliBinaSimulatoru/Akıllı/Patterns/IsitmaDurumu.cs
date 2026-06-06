using System;

namespace Akıllı.Patterns // Güncellendi
{
    // Klima odayı ısıtırken bu sınıf devrededir
    public class IsitmaDurumu : IHVACState
    {
        public void DurumuKontrolEt(Akıllı.Models.Klima klima, double ortamSicakligi, bool odadaBiriVarMi) // Güncellendi
        {
            // Oda boşalırsa VEYA sıcaklık ideal seviyeye (22 derece) ulaşırsa ısıtmayı durdur
            if (odadaBiriVarMi == false || ortamSicakligi >= 22)
            {
                // Tekrar tasarruf (bekleme) moduna dön
                klima.MevcutDurum = new BeklemeDurumu();
            }
        }
    }
}