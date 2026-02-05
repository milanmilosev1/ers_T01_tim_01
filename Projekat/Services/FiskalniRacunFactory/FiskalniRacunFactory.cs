using Domain.Enumeracije;
using Domain.Factory;
using Domain.Modeli;

namespace Services.FiskalniRacunFactory
{
    public class FiskalniRacunFactory : IFiskalniRacunFactory
    {
        public FiskalniRacun Kreiraj(List<Guid> parfemi, int kolicina, TipProdaje tip, NacinPlacanja placanje)
        {
            return new FiskalniRacun
            {
                Id = Guid.NewGuid(),
                IdParfema = parfemi,
                KolicinaParfema = kolicina,
                TipProdaje = tip,
                NacinPlacanja = placanje,
                Iznos = 0,
                CreatedAt = DateTime.Now,
            };
        }
    }
}
