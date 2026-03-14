using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class PravnoLice : Ucesnik
    {
        public string PIB { get; set; }
        public string NazivFirme { get; set; }

        public override string ToString()
        {
            return NazivFirme;
        }
    }
}
