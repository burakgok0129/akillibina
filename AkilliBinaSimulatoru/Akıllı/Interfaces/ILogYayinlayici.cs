using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akıllı.Interfaces
{
    public interface ILogYayinlayici
    {
        void GozlemciEkle(ILogGozlemci gozlemci);
        void GozlemcilereHaberVer(string yeniLog);
    }
}
