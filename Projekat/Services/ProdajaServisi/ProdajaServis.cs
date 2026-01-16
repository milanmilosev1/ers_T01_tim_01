using Domain.Enumeracije;
using Domain.Factory;
using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis : IProdajaServis
    {
        private readonly IParfemRepozitorijum _repoParfema;
        private readonly ILoggerServis _logger;
        private readonly IProdajaValidacija _validator;
        private readonly IIzvlacenjeParfema _extractor;
        private readonly IUkupnaCena _cena;
        private readonly IFiskalniRacunRepozitorijum _repoRacuna;
        private readonly IFiskalniRacunFactory _factory;

        public ProdajaServis(
            IParfemRepozitorijum repoParfema,
            ILoggerServis logger,
            IProdajaValidacija validator,
            IIzvlacenjeParfema extractor,
            IUkupnaCena cena,
            IFiskalniRacunRepozitorijum repoRacuna,
            IFiskalniRacunFactory factory)
        {
            _repoParfema = repoParfema;
            _logger = logger;
            _validator = validator;
            _extractor = extractor;
            _cena = cena;
            _repoRacuna = repoRacuna;
            _factory = factory;
        }

        public ICollection<Parfem> PrikaziKatalogParfema()
        {
            var parfemi = _repoParfema.PronadjiSve();

            if (parfemi is null || parfemi.Count == 0)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.WARNING,
                    "Katalog parfema je prazan.");
                return [];
            }

            _logger.EvidentirajDogadjaj(TipEvidencije.INFO,
                "Katalog parfema uspešno prikazan.");

            return parfemi;
        }

        public FiskalniRacun ProdajParfem(Guid parfemId, int kolicina, TipProdaje tip, NacinPlacanja placanje)
        {
            var parfem = _repoParfema.PronadjiPoId(parfemId);

            if (!_validator.ValidirajProdaju(parfem, kolicina, out var poruka))
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, poruka);
                return null;
            }

            var parfemi = _extractor.IzvuciParfeme(parfemId, kolicina);

            if (parfemi.Count < kolicina)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR,
                    $"Nema dovoljno parfema (treba {kolicina}, dostupno {parfemi.Count})");
                return null;
            }

            parfemi = parfemi.Take(kolicina).ToList();

            var racun = _factory.Kreiraj(parfemi, kolicina, tip, placanje);

            racun.Iznos = _cena.IzracunajUkupnuCenu(parfem, kolicina);

            _repoRacuna.Dodaj(racun);

            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Kreiran fiskalni račun {racun.Id}");

            return racun;
        }

        public List<FiskalniRacun> PrikazSvihRacuna()
        {
            var racuni = _repoRacuna.PronadjiSve().ToList();

            if (racuni.Count == 0)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.WARNING,
                    "Nema fiskalnih računa za prikaz.");
            }
            else
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.INFO,
                    $"Prikazano {racuni.Count} fiskalnih računa.");
            }

            return racuni;
        }
    }
}