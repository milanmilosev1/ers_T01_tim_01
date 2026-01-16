using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        IParfemRepozitorijum parfemRepozitorijum,
        ILoggerServis loggerServis,
        IPreradaServis preradaServis) : IPakovanjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;
        private readonly IPreradaServis _preradaServis = preradaServis;

        public bool PosaljiAmbalazuUSkladiste(Guid id)
        {
            var ambalaza = _ambalazaRepozitorijum.PronadjiSve()
                .FirstOrDefault(x => x.StatusPosiljke == StatusPosiljke.SPAKOVANA);

            if (ambalaza is null)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema spakovanih ambalaza");
                return false;
            }
            if (ambalaza.IdSkladista == id)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, $"Ambalaza {ambalaza.Id} se vec nalazi u skladistu");
                return false;
            }

            ambalaza.StatusPosiljke = StatusPosiljke.POSLATA;
            ambalaza.IdSkladista = id;
            return true;
        }

        public bool SpakujParfeme(string vrstaParfema, int kolicina, int kolicinaUml)
        {
            var parfemi = DohvatiIliProizvediParfeme(vrstaParfema, kolicina, kolicinaUml);

            if (parfemi.Count < kolicina)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nije moguce obezbediti trazenu kolicinu parfema");
                return false;
            }

            var zaPakovanje = parfemi.Take(kolicina).ToList();
            Ambalaza ambalaza = new()
            {
                Id = Guid.NewGuid(),
                StatusPosiljke = StatusPosiljke.SPAKOVANA,
                IDParfemaLista = []
            };

            foreach (var parfem in zaPakovanje)
            {
                ambalaza.IDParfemaLista.Add(parfem.Id);
            }

            _ambalazaRepozitorijum.Dodaj(ambalaza);
            return true;
        }

        private List<Parfem> DohvatiIliProizvediParfeme(string vrstaParfema, int kolicina, int kolicinaUml)
        {
            var dostupniParfemi = _preradaServis.PreuzmiGotoveParfeme().ToList() ?? [];

            if (dostupniParfemi.Count < kolicina)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema dovoljno parfema ovog tipa, zapocinjem preradu");
                _preradaServis.ZapocniPreradu(vrstaParfema, kolicina, kolicinaUml);
                dostupniParfemi = _preradaServis.PreuzmiGotoveParfeme().ToList() ?? [];
            }

            return dostupniParfemi;
        }

    }
}
