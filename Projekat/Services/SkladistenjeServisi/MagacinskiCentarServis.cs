using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Services.PakovanjeServisi;

namespace Services.SkladistenjeServisi
{
    public class MagacinskiCentarServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        IPakovanjeServis pakovanjeServis) : ISkladistenjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly IPakovanjeServis _pakovanjeServis = pakovanjeServis;

        public List<Ambalaza> PosaljiAmbalaze(int brojZahtjevanihAmbalaza)
        {
            var dostupne = _ambalazaRepozitorijum.PronadjiSve()
                .Where(a => a.IdSkladista == Konstante.IdMagacinskogCentra &&
                            a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                .Take(Konstante.MaxAmbalazaMagacinskogCentra)
                .ToList();

            if (dostupne.Count == 0)
            {
                _pakovanjeServis.PosaljiAmbalazuUSkladiste(Konstante.IdMagacinskogCentra);

                dostupne = _ambalazaRepozitorijum.PronadjiSve()
                    .Where(a => a.IdSkladista == Konstante.IdDistributivnogCentra &&
                                a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                    .Take(1)
                    .ToList();
            }

            if (dostupne.Count == 0)
                return new List<Ambalaza>();

            foreach (var amb in dostupne)
            {
                amb.StatusPosiljke = StatusPosiljke.POSLATA;
                _ambalazaRepozitorijum.Izmeni(amb);
            }

            Thread.Sleep(Konstante.MagacinskiCentarCooldown);

            return dostupne;
        }
    }
}
