using Domain.Enumeracije;

namespace Domain.Servisi
{
    public interface IPakovanjeServis
    {
        bool SpakujParfeme(TipParfema tip,int kolicina);
        bool PosaljiAmbalazuUSkladiste(Guid id);
    }
}
