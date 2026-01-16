using Domain.Enumeracije;

namespace Domain.Servisi
{
    public interface IPakovanjeServis
    { 
        bool SpakujParfeme(string vrstaParfema, int kolicina, int kolicinaUml);
        bool PosaljiAmbalazuUSkladiste(Guid id);
    }
}
