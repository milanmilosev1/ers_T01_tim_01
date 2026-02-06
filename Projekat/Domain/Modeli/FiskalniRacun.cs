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

        public FiskalniRacun()
        {
            Id = Guid.Empty;
            TipProdaje = TipProdaje.UNDEFINED;
            NacinPlacanja = NacinPlacanja.UNDEFINED;
            KolicinaParfema = 0;
            Iznos = 0;
            CreatedAt = DateTime.Now;
        }

        public FiskalniRacun(Guid id, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja, ICollection<Guid> idParfema, int kolicinaParfema, float iznos, DateTime createdAt)
        {
            Id = id;
            TipProdaje = tipProdaje;
            NacinPlacanja = nacinPlacanja;
            IdParfema = idParfema;
            KolicinaParfema = kolicinaParfema;
            Iznos = iznos;
            CreatedAt = createdAt;
        }

        public override string ToString()
        {
            return "Tip prodaje: " + TipProdaje.ToString() +
                "\nNacin placanja: " + NacinPlacanja.ToString() +
                "\nKolicina parfema: " + KolicinaParfema +
                "\n\nIznos: " + Iznos + "\n\n";
        }
    }
}
