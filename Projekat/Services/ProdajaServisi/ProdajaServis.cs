using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Domain.Konstante;

namespace Services.ProdajaServisi
{
    public class ProdajaServis(IParfemRepozitorijum parfemRepozitorijum,
        ILoggerServis loggerServis, IFiskalniRacunRepozitorijum racunRepozitorijum, 
        ISkladistenjeServis skladistenjeServis) : IProdajaServis

    {
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;
        private readonly IFiskalniRacunRepozitorijum _racunRepozitorijum = racunRepozitorijum;
        private readonly ISkladistenjeServis _skladistenjeServis = skladistenjeServis;
        public ICollection<Parfem> PrikaziKatalogParfema()
        {
            var parfemi = _parfemRepozitorijum.PronadjiSve();
            if(parfemi.Count == 0)
            {
                _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.ERROR, "Nema parfema za prikazivanje");
                return [];
            }
            _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.INFO, "Prikazani parfemi");
            return parfemi;
        }

        public List<FiskalniRacun> PrikazSvihRacuna()
        {
            return (List<FiskalniRacun>)_racunRepozitorijum.PronadjiSve();
        }

        public FiskalniRacun ProdajParfem(Guid parfemId, int kolicina, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja)
        {
            Parfem parfem = _parfemRepozitorijum.PronadjiPoId(parfemId);

            List<Ambalaza> ambalaze = _skladistenjeServis.PosaljiAmbalaze();

            //dodaj neki while koji ce pozivati PosaljiAmbalaze dogod je kolicina -= ambalaze.Count > 0

            
            List<Guid> isporuceniParfemiId = ambalaze
            .SelectMany(a => a.IDParfemaLista)
            .Where(id => id == parfemId)
            .Take(kolicina)
            .ToList();

            var ukupnaCena = 0;

            for(int i=0; i<isporuceniParfemiId.Count; i++)
            {
                if (parfem.NetoKolicina == 150)
                {
                   ukupnaCena += Konstante.CenaManjegPakovanja;
                }else if(parfem.NetoKolicina == 250)
                {
                    ukupnaCena += Konstante.CenaVecegPakovanja;
                }
            }

            FiskalniRacun racun = new FiskalniRacun
            {
                Id = Guid.NewGuid(),
                TipProdaje = tipProdaje,
                NacinPlacanja = nacinPlacanja,
                IdParfema = isporuceniParfemiId,
                KolicinaParfema = kolicina,
                Iznos = ukupnaCena
            };

            _racunRepozitorijum.Dodaj(racun);

            return racun;
        }
    }
}
