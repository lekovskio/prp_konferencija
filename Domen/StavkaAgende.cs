using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class StavkaAgende
    {
        public int IdPredavanja { get; set; }
        public int Rb { get; set; }
        public VrstaAgende VrstaAgende { get; set; }
        public int Trajanje { get; set; }
    }
}
