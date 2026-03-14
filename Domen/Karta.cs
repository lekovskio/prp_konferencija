namespace Domen
{
    public class Karta
    {
        public int Id { get; set; }
        public VrstaKarte VrstaKarte { get; set; }
        public decimal Cena { get; set; }

        public override string ToString()
        {
            return $"{VrstaKarte} - {Cena:N2}";
        }
    }
}
