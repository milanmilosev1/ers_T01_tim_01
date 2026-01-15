using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.SkladistenjeServisi
{

    public class DistributivniCentarServis(IAmbalazaRepozitorijum ambalazaRepozitorijum) : ISkladistenjeServis
    {
        private readonly IAmbalazaRepozitorijum _ambalazaRepozitorijum = ambalazaRepozitorijum;
        
        public List<Ambalaza> PosaljiAmbalaze()
        {
            var ambalaze = _ambalazaRepozitorijum.PronadjiSve()
                .Where(a => a.IdSkladista == Konstante.IdDistributivnogCentra
                   && a.StatusPosiljke == StatusPosiljke.SPAKOVANA)
                .Take(Konstante.MaxAmbalazaDistributivnogCentra)
                .ToList();

            foreach (var ambalaza in ambalaze)
            {
                ambalaza.StatusPosiljke = StatusPosiljke.POSLATA;
                _ambalazaRepozitorijum.Izmeni(ambalaza);
            }

            Thread.Sleep(Konstante.DistributivniCentarCooldown);

            return ambalaze;
        }
    }
}
