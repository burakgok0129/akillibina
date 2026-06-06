using System;

namespace Akıllı.Models
{
    public class IsikSensoru : Sensor
    {
        public IsikSensoru(int id, string konum) : base(id, konum)
        {
            // Random nesnesi silindi.
        }

        public void DegerAyarla(double yeniDeger)
        {
            _guncelDeger = yeniDeger;
        }

        public override void VeriOku()
        {
            // İçini boş bıraktık çünkü değeri formdan TrackBar ile alıyoruz.
        }
    }
}