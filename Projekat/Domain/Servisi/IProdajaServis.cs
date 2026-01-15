using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IProdajaServis
    {
        ICollection<Parfem> PrikaziKatalogParfema();
    }
}
