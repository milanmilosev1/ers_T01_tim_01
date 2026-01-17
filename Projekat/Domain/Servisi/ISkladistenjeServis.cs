using Domain.Modeli;

namespace Domain.Servisi
{
    public interface ISkladistenjeServis
    {
        List<Ambalaza> PosaljiAmbalaze(string vrstaParfema, int kolicina, int kolicinaUml);
    }
}
