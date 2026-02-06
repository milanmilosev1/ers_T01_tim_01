using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class Parfem
    {
        public Guid Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public TipParfema TipParfema { get; set; }
        public int NetoKolicina { get; set; }
        public string SerijskiBroj { get; set; } = string.Empty;
        public Guid IdBiljke { get; set; }
        public DateOnly RokTrajanja { get; set; }

        public Parfem()
        {
            Id = Guid.Empty;
            Naziv = string.Empty;
            TipParfema = TipParfema.UNDEFINED;
            NetoKolicina = 0;
            SerijskiBroj = string.Empty;
            IdBiljke = Guid.Empty;
            RokTrajanja = new DateOnly();
        }


        public static string Header()
        {
            return $@"   |  {"Naziv",-22} | {"Tip parfema",-12} | {"Neto kolicina",-20} | {"Serijski broj",-25} | {"Id biljke",-36} | {"Rok trajanja",-22} |" +
                   "\n------------------------------------------------------------------------------------------------------------------------------------------------------------";
        }
        public override string ToString()
        {
            return $@"   | {Naziv,-22} | {TipParfema,-12} | {NetoKolicina,-20} | {SerijskiBroj,-25} | {IdBiljke,-36} | {RokTrajanja,-22} |";
        }
    }
}
