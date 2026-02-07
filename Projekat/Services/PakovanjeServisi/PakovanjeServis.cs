using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        ILoggerServis loggerServis,
        IPreradaServis preradaServis) : IPakovanjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;
        private readonly IPreradaServis _preradaServis = preradaServis;

        public bool PosaljiAmbalazuUSkladiste(Guid id, string tipParfema, int kolicina, int kolicinaUml)
        {
            var ambalaza = _ambalazaRepozitorijum.PronadjiSve()
                .FirstOrDefault(x => x.StatusPosiljke == StatusPosiljke.SPAKOVANA);

            if (ambalaza is null)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema spakovanih ambalaza");
                ambalaza = SpakujParfeme(tipParfema, kolicina, kolicinaUml);
                ambalaza.IdSkladista = id;
            }
            
            return _ambalazaRepozitorijum.Izmeni(ambalaza);
        }

        public Ambalaza SpakujParfeme(string tipParfema, int kolicina, int kolicinaUml)
        {
            var parfemi = DohvatiIliProizvediParfeme(tipParfema, kolicina, kolicinaUml);

            var zaPakovanje = parfemi.Take(kolicina).ToList();
            Ambalaza ambalaza = new()
            {
                Id = Guid.NewGuid(),
                StatusPosiljke = StatusPosiljke.SPAKOVANA,
                IDParfemaLista = []
            };

            foreach (var parfem in zaPakovanje)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, $"Pakujem {zaPakovanje.Count} parfema");
                ambalaza.IDParfemaLista.Add(parfem.Id);
            }

            _loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, $"Spakovao {ambalaza.IDParfemaLista.Count} parfema");
            _ambalazaRepozitorijum.Dodaj(ambalaza);
            return ambalaza;
        }

        private List<Parfem> DohvatiIliProizvediParfeme(string tipParfema, int kolicina, int kolicinaUml)
        {
            var dostupniParfemi = _preradaServis.PreuzmiGotoveParfeme().ToList() ?? [];

            if (dostupniParfemi.Count < kolicina)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema dovoljno parfema ovog tipa, zapocinjem preradu");
                _preradaServis.ZapocniPreradu(tipParfema, kolicina, kolicinaUml);
                dostupniParfemi = _preradaServis.PreuzmiGotoveParfeme().ToList() ?? [];
            }

            return dostupniParfemi;
        }
    }
}
