using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.SkladistenjeServisi
{
    public class DistributivniCentarServis(IAmbalazaRepozitorijum ambalazaRepozitorijum,
        IPakovanjeServis pakovanjeServis) : ISkladistenjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        private readonly IPakovanjeServis _pakovanjeServis = pakovanjeServis;

        public List<Ambalaza> PosaljiAmbalaze(string vrstaParfema, int kolicina, int kolicinaUml)
        {
            int maxZaSlanje = Math.Min(kolicina, Konstante.MaxAmbalazaDistributivnogCentra);

            var dostupne = _ambalazaRepozitorijum.PronadjiSve()
                .Where(a => a.IdSkladista == Konstante.IdDistributivnogCentra && a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                .Take(maxZaSlanje)
                .ToList() ?? [];

            if (dostupne.Count == 0)
            {
                _pakovanjeServis.PosaljiAmbalazuUSkladiste(Konstante.IdDistributivnogCentra, vrstaParfema, kolicina, kolicinaUml);

                dostupne = _ambalazaRepozitorijum.PronadjiSve()
                    .Where(a => a.IdSkladista == Konstante.IdMagacinskogCentra && a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                    .Take(maxZaSlanje)
                    .ToList();
            }

            if (dostupne.Count == 0)
                return [];

            foreach (var amb in dostupne)
            {
                amb.StatusPosiljke = StatusPosiljke.POSLATA;
                _ambalazaRepozitorijum.Izmeni(amb);
            }

            Thread.Sleep(dostupne.Count * Konstante.DistributivniCentarCooldown);

            return dostupne;
        }
    }
}
