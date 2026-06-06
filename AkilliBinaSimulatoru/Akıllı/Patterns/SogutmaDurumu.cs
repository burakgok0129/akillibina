using System;

namespace Akıllı.Patterns // Güncellendi
{
    // Klima odayı soğuturken bu sınıf devrededir
    public class SogutmaDurumu : IHVACState
    {
        public void DurumuKontrolEt(Akıllı.Models.Klima klima, double ortamSicakligi, bool odadaBiriVarMi) // Güncellendi
        {
            // Oda boşalırsa VEYA sıcaklık ideal seviyeye (24 dereceye) düşerse soğutmayı durdur
            if (odadaBiriVarMi == false || ortamSicakligi <= 24)
            {
                // Tekrar tasarruf (bekleme) moduna dön
                klima.MevcutDurum = new BeklemeDurumu();
            }
        }
    }
}