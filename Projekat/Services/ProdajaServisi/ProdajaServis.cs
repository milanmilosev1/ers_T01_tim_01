using System.Reflection.Metadata.Ecma335;
using Domain.Enumeracije;
using Domain.Factory;
using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis(IParfemRepozitorijum repoParfema,
        ILoggerServis logger,
        IProdajaValidacija validator,
        IIzvlacenjeParfema extractor,
        IUkupnaCena cena,
        IFiskalniRacunRepozitorijum repoRacuna,
        IFiskalniRacunFactory factory,
        ISkladistenjeServis skladistenjeServis,
        IBiljkaRepozitorijum biljkaRepozitorijum) : IProdajaServis
    {
        private readonly IParfemRepozitorijum _repoParfema = repoParfema;
        private readonly ILoggerServis _logger = logger;
        private readonly IProdajaValidacija _validator = validator;
        private readonly IIzvlacenjeParfema _extractor = extractor;
        private readonly IUkupnaCena _cena = cena;
        private readonly IFiskalniRacunRepozitorijum _repoRacuna = repoRacuna;
        private readonly IFiskalniRacunFactory _factory = factory;
        private readonly ISkladistenjeServis _skladistenjeServis = skladistenjeServis;
        private readonly IBiljkaRepozitorijum _biljkaRepozitorijum = biljkaRepozitorijum;

        public ICollection<Parfem> PrikaziKatalogParfema()
        {
            var parfemi = _repoParfema.PronadjiSve();

            if (parfemi is null || parfemi.Count == 0)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Katalog parfema je prazan.");
                return [];
            }

            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, "Katalog parfema uspešno prikazan.");
            return parfemi;
        }

        public FiskalniRacun ProdajParfem(Guid parfemId, int kolicina, TipProdaje tip, NacinPlacanja placanje)
        {
            var parfem = _repoParfema.PronadjiPoId(parfemId);

            if (!_validator.ValidirajProdaju(parfem, kolicina, out var poruka))
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, poruka);
                return new();
            }

            var biljka = _biljkaRepozitorijum.PronadjiPoId(parfem.IdBiljke);
            
            var parfemi = _extractor.IzvuciParfeme(parfemId, biljka.OpstiNaziv, kolicina, parfem.NetoKolicina);

            if (parfemi.Count < kolicina)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Traženo {kolicina}, poziva se slanje ambalaze");
                _skladistenjeServis.PosaljiAmbalaze(biljka.OpstiNaziv, kolicina - parfemi.Count, parfem.NetoKolicina);
            }

            int isporucenaKolicina = Math.Min(kolicina, parfemi.Count);
            parfemi = parfemi.Take(isporucenaKolicina).ToList();

            var racun = _factory.Kreiraj(parfemi, isporucenaKolicina, tip, placanje);
            racun.Iznos = _cena.IzracunajUkupnuCenu(parfem, isporucenaKolicina);
            _repoRacuna.Dodaj(racun);
            
            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Kreiran fiskalni račun {racun.Id} za {isporucenaKolicina} parfema");
            return racun;
        }

        public List<FiskalniRacun> PrikazSvihRacuna()
        {
            var racuni = _repoRacuna.PronadjiSve().ToList();

            if (racuni.Count == 0)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Nema fiskalnih računa za prikaz.");
                return [];
            }
            
            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Prikazano {racuni.Count} fiskalnih računa.");
            return racuni;
        }
    }
}