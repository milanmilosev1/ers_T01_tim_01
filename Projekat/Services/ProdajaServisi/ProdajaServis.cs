using Domain.Enumeracije;
using Domain.Helperi;
using Domain.Modeli;
using Domain.PomocneMetode.Parfemi;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis(IParfemRepozitorijum repoParfema,
        ILoggerServis logger,
        IFiskalniRacunRepozitorijum repoRacuna,
        ISkladistenjeServis skladistenjeServis,
        IBiljkaRepozitorijum biljkaRepozitorijum) : IProdajaServis
    {
        private readonly ILoggerServis _logger = logger;
        private readonly IParfemRepozitorijum _repoParfema = repoParfema;
        private readonly IFiskalniRacunRepozitorijum _repoRacuna = repoRacuna;
        private readonly ISkladistenjeServis _skladistenjeServis = skladistenjeServis;
        private readonly IBiljkaRepozitorijum _biljkaRepozitorijum = biljkaRepozitorijum;

        public ICollection<string> PrikaziKatalogParfema()
        {
            var parfemi = NasumicniParfemHelper.naziviParfema;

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
            if (!ProdajaValidacija.ValidirajProdaju(parfem!, kolicina, out var poruka))
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, poruka);
                return new();
            }

            var biljka = _biljkaRepozitorijum.PronadjiPoId(parfem!.IdBiljke);
            if (biljka is null)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, "Biljka ne postoji");
                return new();
            }

            // tip parfema je biljka.OpstiNaziv
            var parfemi = IzvlacenjeParfema.IzvuciParfeme(biljka.OpstiNaziv, kolicina, parfem.NetoKolicina, _skladistenjeServis, _repoParfema);

            List<Guid> idParfema = [];
            idParfema.Add(parfem.Id);

            IzbrisiIzBaze.Izbrisi(kolicina, parfem, _repoParfema);

            var racun = new FiskalniRacun(Guid.NewGuid(), tip, placanje, idParfema, kolicina, UkupnaCena.IzracunajUkupnuCenu(parfem, kolicina), DateTime.Now);

            if (!_repoRacuna.Dodaj(racun))
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, "Greska pri cuvanju racuna!");
                return new();
            }

            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Kreiran fiskalni racun {racun.Id} za {parfemi.Count} parfema");

            return racun;
        }

        public List<FiskalniRacun> PrikazSvihRacuna()
        {
            var racuni = _repoRacuna.PronadjiSve().ToList();

            if (racuni.Count == 0)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Nema fiskalnih racuna za prikaz.");
                return [];
            }
            
            _logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Prikazano {racuni.Count} fiskalnih racuna.");
            return racuni;
        }
    }
}