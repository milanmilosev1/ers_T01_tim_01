using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class FiskalniRacun
    {
        public Guid Id { get; set; }
        public TipProdaje TipProdaje { get; set; }
        public NacinPlacanja NacinPlacanja { get; set; }
        public ICollection<Guid> IdParfema { get; set; } = [];
        public int KolicinaParfema { get; set; }
        public float Iznos { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return "Tip prodaje: " + TipProdaje.ToString() +
                "\nNacin placanja: " + NacinPlacanja.ToString() +
                "\nKolicina parfema: " + KolicinaParfema +
                "\n\nIznos: " + Iznos + "\n\n";
        }
    }
}
