using Domain.Modeli;
using System.Collections.Generic;

namespace Domain.Servisi
{
    public interface IPreradaServis
    {
        ICollection<Parfem> ZapocniPreradu(string vrstaParfema, int brojBocica, int kolicinaUml);
        IEnumerable<Parfem> PreuzmiGotoveParfeme();
    }
}
