namespace Domen
{
    public class Karta
    {
        public int Id { get; set; }
        public VrstaKarte VrstaKarte { get; set; }
        public decimal Cena { get; set; }

        public override string ToString()
        {
             if(VrstaKarte == VrstaKarte.Standardna)
                return $"Стандардна - {Cena:N2}";
            if (VrstaKarte == VrstaKarte.Paket)
                return $"Пакет - {Cena:N2}";
            else return $"{VrstaKarte} - {Cena:N2}";


        }
    }
}
