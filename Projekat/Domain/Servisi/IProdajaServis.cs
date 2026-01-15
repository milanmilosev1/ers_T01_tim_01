using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IProdajaServis
    {
        ICollection<Parfem> PrikaziKatalogParfema();
        FiskalniRacun ProdajParfem(Guid parfemId,
                                   int kolicina,
                                   TipProdaje tipProdaje,
                                   NacinPlacanja nacinPlacanja);
        List<FiskalniRacun> PrikazSvihRacuna();
    }
}
