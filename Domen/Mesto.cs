using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Mesto
    {
        public int Id { get; set; }
        public int PTT { get; set; }
        public string Naziv { get; set; }

        public override string ToString()
        {
            return $"{Naziv} - {PTT}";
        }
    }
}
