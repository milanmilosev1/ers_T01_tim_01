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
    }
}
