using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Predavanje
    {
        public Predavanje()
        {
            StavkeAgende = new List<StavkaAgende>();
        }
        public int Id { get; set; }
        public string Naziv { get; set; }
        public DateTime Datum { get; set; }
        public TimeSpan Vreme { get; set; }
        public Sala Sala { get; set; }
        public int? UkupnoTrajanje { get; set; }
        public List<StavkaAgende> StavkeAgende { get; set; }
    }
}
