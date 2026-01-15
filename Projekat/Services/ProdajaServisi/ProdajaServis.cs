using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis(IParfemRepozitorijum parfemRepozitorijum,
        ILoggerServis loggerServis) : IProdajaServis
    {
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;

        public ICollection<Parfem> PrikaziKatalogParfema()
        {
            var parfemi = _parfemRepozitorijum.PronadjiSve();
            if(parfemi.Count == 0)
            {
                _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.ERROR, "Nema parfema za prikazivanje");
                return [];
            }
            _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.INFO, "Prikazani parfemi");
            return parfemi;
        }
    }
}
