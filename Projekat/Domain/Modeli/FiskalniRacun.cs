using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class FiskalniRacun
    {
        public Guid Id { get; set; }
        public TipProdaje TipProdaje { get; set; }
        public NacinPlacanja NacinPlacanja { get; set; }
        public ICollection<Parfem> Parfemi { get; set; }
        public int KolicinaParfema { get; set; }
        public float Iznos { get; set; }
    }
}
