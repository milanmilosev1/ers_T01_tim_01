using Domain.Enumeracije;
using Domain.PomocneMetode.Prodaja;
using Domain.Servisi;

namespace Domain.Helperi
{
    public class IzvlacenjeParfema(ISkladistenjeServis skladiste, ILoggerServis logger) : IIzvlacenjeParfema
    {
        private readonly ISkladistenjeServis _skladiste = skladiste;
        private readonly ILoggerServis _logger = logger;

        public List<Guid> IzvuciParfeme(Guid parfemId, string vrstaParfema, int kolicina, int kolicinaUml)
        {
            List<Guid> prikupljeni = [];

            while (prikupljeni.Count < kolicina)
            {
                var ambalaze = _skladiste.PosaljiAmbalaze(vrstaParfema, kolicina, kolicinaUml);

                if (ambalaze.Count == 0)
                {
                    _logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Nema više ambalaža.");
                    break;
                }

                foreach (var amb in ambalaze)
                {
                    prikupljeni.AddRange(amb.IDParfemaLista.Where(id => id == parfemId));
                }
            }

            return prikupljeni;
        }
    }
}
