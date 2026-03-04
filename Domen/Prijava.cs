using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Prijava
    {
        public Ucesnik Ucesnik { get; set; }
        public Predavanje Predavanje { get; set; }
        public Karta Karta { get; set; }
        public DateTime Datum { get; set; }
    }
}
