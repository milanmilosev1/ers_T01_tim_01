using Domain.Enumeracije;
using Domain.PomocneMetode.Prodaja;
using Domain.Servisi;

namespace Domain.Helperi
{
    public class IzvlacenjeParfema : IIzvlacenjeParfema
    {
        private readonly ISkladistenjeServis _skladiste;
        private readonly ILoggerServis _logger;

        public IzvlacenjeParfema(ISkladistenjeServis skladiste, ILoggerServis logger)
        {
            _skladiste = skladiste;
            _logger = logger;
        }
        public List<Guid> IzvuciParfeme(Guid parfemId, int kolicina)
        {
            List<Guid> prikupljeni = new();

            while (prikupljeni.Count < kolicina)
            {
                var ambalaze = _skladiste.PosaljiAmbalaze(1);

                if (ambalaze.Count == 0)
                {
                    _logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Nema više ambalaža.");
                    break;
                }

                foreach (var amb in ambalaze)
                {
                    prikupljeni.AddRange(
                        amb.IDParfemaLista.Where(id => id == parfemId)
                    );
                }
            }

            return prikupljeni;
        }
    }
}
