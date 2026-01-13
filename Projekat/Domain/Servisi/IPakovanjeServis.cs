using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IPakovanjeServis
    {
        bool SpakujParfeme(TipParfema tip,int kolicina);
        bool PosaljiAmbalazuUSkladiste(Guid id);
    }
}
