using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IPakovanjeServis
    { 
        Ambalaza SpakujParfeme(string vrstaParfema, int kolicina, int kolicinaUml);
        bool PosaljiAmbalazuUSkladiste(Guid id, string vrstaParfema, int kolicina, int kolicinaUml);
    }
}
