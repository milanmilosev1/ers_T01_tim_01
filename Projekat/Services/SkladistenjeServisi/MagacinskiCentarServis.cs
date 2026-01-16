using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.SkladistenjeServisi
{
    public class MagacinskiCentarServis(IAmbalazaRepozitorijum ambalazaRepozitorijum) : ISkladistenjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;

        public List<Ambalaza> PosaljiAmbalaze(int brojZahtjevanihAmbalaza)
        {
            var dostupne = _ambalazaRepozitorijum.PronadjiSve()
                .Where(a => a.IdSkladista == Konstante.IdMagacinskogCentra &&
                            a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                .Take(Konstante.MaxAmbalazaMagacinskogCentra)
                .ToList();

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
