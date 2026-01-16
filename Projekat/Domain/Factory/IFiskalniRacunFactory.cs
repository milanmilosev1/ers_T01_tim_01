using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Factory
{
    public interface IFiskalniRacunFactory
    {
        FiskalniRacun Kreiraj(List<Guid> parfemi, int kolicina, TipProdaje tip, NacinPlacanja placanje);
    }
}
