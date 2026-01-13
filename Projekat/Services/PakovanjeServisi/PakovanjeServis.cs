using Domain.Enumeracije;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        IParfemRepozitorijum parfemRepozitorijum) : IPakovanjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;

        //proveriti kasnije kada se implementira skladiste servis da li je dobro
        public bool PosaljiAmbalazuUSkladiste(Guid id)
        {
            var ambalaza = _ambalazaRepozitorijum.PronadjiSve()
                .FirstOrDefault(x => x.StatusPosiljke == StatusPosiljke.SPAKOVANA);

            if (ambalaza is null) return false;
            ambalaza.StatusPosiljke = StatusPosiljke.POSLATA;
            return true;
        }
        public bool SpakujParfeme(TipParfema tip, int kolicina)
        {
            var parfemi = _parfemRepozitorijum.PronadjiPoTipu(tip).ToList();

            if (parfemi.Count == 0) return false;
            if (parfemi.Count < kolicina) return false;

            foreach (var parfem in parfemi.Take(kolicina))
            {
                _ambalazaRepozitorijum.Dodaj(new()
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
