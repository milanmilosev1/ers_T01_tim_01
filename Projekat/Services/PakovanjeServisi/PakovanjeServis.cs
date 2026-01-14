using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        IParfemRepozitorijum parfemRepozitorijum,
        ILoggerServis loggerServis) : IPakovanjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;

        //proveriti kasnije kada se implementira skladiste servis da li je dobro
        public bool PosaljiAmbalazuUSkladiste(Guid id)
        {
            var ambalaza = _ambalazaRepozitorijum.PronadjiSve()
                .FirstOrDefault(x => x.StatusPosiljke == StatusPosiljke.SPAKOVANA);

            if (ambalaza is null)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema spakovanih ambalaza");
                return false;
            }
            ambalaza.StatusPosiljke = StatusPosiljke.POSLATA;
            _loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, "Ambalaza uspesno spakovana");
            return true;
        }
        public bool SpakujParfeme(TipParfema tip, int kolicina)
        {
            var dostupniParfemi = _parfemRepozitorijum
                .PronadjiPoTipu(tip)
                .Where(p => !_ambalazaRepozitorijum.ParfemJeVecSpakovan(p.SerijskiBroj))
                .ToList();

            if (dostupniParfemi.Count == 0)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema dostupnih (nespakovanih) parfema ovog tipa");
                return false;
            }

            if (dostupniParfemi.Count < kolicina)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Nema dovoljno dostupnih parfema za pakovanje");
                return false;
            }

            foreach (var parfem in dostupniParfemi.Take(kolicina))
            {
                _ambalazaRepozitorijum.Dodaj(new Ambalaza
                {
                    Id = Guid.NewGuid(),
                    StatusPosiljke = StatusPosiljke.SPAKOVANA,
                    IDParfemaLista = [parfem.SerijskiBroj]
                });
            }

            return true;
        }
    }
}
