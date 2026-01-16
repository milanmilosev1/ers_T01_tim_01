using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IPreradaServis
    {
        ICollection<Parfem> ZapocniPreradu(string vrstaParfema, int brojBocica, int kolicinaUml);
        IEnumerable<Parfem> PreuzmiGotoveParfeme();
    }
}
