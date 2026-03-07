using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Ucesnik
    {
        public int IdUcesnik { get; set; }
        public string Email { get; set; }
        public string Adresa { get; set; }
        public Mesto Mesto { get; set; }

    }
}
