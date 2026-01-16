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
            Parfem trazeniParfem = _parfemRepozitorijum.PronadjiPoId(parfemId);

            if (trazeniParfem == null)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Pokušana prodaja nepostojećeg parfema.");
                
            }

            List<Guid> isporuceniParfemi = new List<Guid>();
            List<Ambalaza> preuzeteAmbalaze = new List<Ambalaza>();

            
            while (isporuceniParfemi.Count < kolicina)
            {
                var ambalaze = _skladistenjeServis.PosaljiAmbalaze();

                if (ambalaze == null || ambalaze.Count == 0)
                {
                    _loggerServis.EvidentirajDogadjaj(TipEvidencije.WARNING, "Nema dostupnih ambalaža u skladištu.");
                    break;
                }

                preuzeteAmbalaze.AddRange(ambalaze);

                //raspakivanje
                List<Guid> samoTrazeneBocice = new List<Guid>();

                foreach (var amb in ambalaze)
                {
                    foreach (var id in amb.IDParfemaLista)
                    {
                        if (id == parfemId)
                            samoTrazeneBocice.Add(id);
                    }
                }

                isporuceniParfemi.AddRange(samoTrazeneBocice);
            }

            
            if (isporuceniParfemi.Count < kolicina)
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR,$"Nema dovoljno parfema. Traženo: {kolicina}, dostupno: {isporuceniParfemi.Count}");
                
            }

            
            isporuceniParfemi = isporuceniParfemi.Take(kolicina).ToList();

            
            int ukupnaCena = 0;

            for (int i = 0; i < isporuceniParfemi.Count; i++)
            {
                if (trazeniParfem.NetoKolicina == 150)
                    ukupnaCena += Konstante.CenaManjegPakovanja;
                else if (trazeniParfem.NetoKolicina == 250)
                    ukupnaCena += Konstante.CenaVecegPakovanja;
            }

            
            FiskalniRacun racun = new FiskalniRacun
            {
                Id = Guid.NewGuid(),
                TipProdaje = tipProdaje,
                NacinPlacanja = nacinPlacanja,
                IdParfema = isporuceniParfemi,
                KolicinaParfema = kolicina,
                Iznos = ukupnaCena
            };

            _racunRepozitorijum.Dodaj(racun);

            _loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, $"Kreiran fiskalni račun {racun.Id}");

            return racun;
        }


    }
}
