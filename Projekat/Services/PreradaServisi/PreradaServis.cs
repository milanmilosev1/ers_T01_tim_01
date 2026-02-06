using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode.Biljke;
using Domain.PomocneMetode.Parfemi;
using Domain.PomocneMetode.Prerada;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PreradaServisi
{
    public class PreradaServis(
        IBiljkaRepozitorijum biljkaRepo,
        IParfemRepozitorijum parfemRepo,
        IProizvodnjaServis proizvodnjaServis,
        ILoggerServis loggerServis) : IPreradaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo = biljkaRepo;
        private readonly IParfemRepozitorijum _parfemRepo = parfemRepo;
        private readonly IProizvodnjaServis _proizvodnjaServis = proizvodnjaServis;
        private readonly ILoggerServis _loggerServis = loggerServis;

        public ICollection<Parfem> ZapocniPreradu(string vrstaParfema, int brojBocica, int netoKolicina)
        {
            if(!ValidacijaUnosa.Validiraj(vrstaParfema, brojBocica, netoKolicina))
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Greska prilikom validacije unosa! Proveri podatke!");
                return [];
            }
            int potrebneBiljke = IzracunajPotrebanBrojBiljaka.Izracunaj(brojBocica, netoKolicina);
            var biljke = PronadjiUbraneBiljke(potrebneBiljke);
            foreach (var item in biljke)
            {
                if (!BalansirajJacinuUlja(item))
                {
                    _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, $"Greska prilikom balansiranja jacine ulja! Biljka ID: {item.Id}");
                    continue;
                }
            }

            var parfemi = KreirajParfeme(biljke, vrstaParfema, brojBocica, netoKolicina);
            
            SacuvajParfeme(parfemi);
            return parfemi;
        }

        public IEnumerable<Parfem> PreuzmiGotoveParfeme()
        {
            return _parfemRepo.PronadjiSve();
        }

        private List<Biljka> PronadjiUbraneBiljke(int potrebne)
        {

            var sve = _biljkaRepo.PronadjiSve();

            var ubrano = sve.Where(b => b.StanjeBiljke == StanjeBiljke.UBRANA).ToList();


            while (ubrano.Count < potrebne)
            {
                bool uspesno = _proizvodnjaServis.PosadiBiljku();

                if (!uspesno)
                {
                    _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Greska u sadnji biljke — proizvodnja nije uspela.");
                    continue;
                }

                foreach (var item in sve.Where(x => x.StanjeBiljke == StanjeBiljke.POSADJENA))
                {
                    item.StanjeBiljke = StanjeBiljke.UBRANA;
                }

                sve = _biljkaRepo.PronadjiSve();
                ubrano = sve.Where(b => b.StanjeBiljke == StanjeBiljke.UBRANA).ToList() ?? [];
            }

            return ubrano.Take(potrebne).ToList() ?? [];
        }

        public bool BalansirajJacinuUlja(Biljka biljka)
        {
            float procenat = (float)(biljka.JacinaUlja - 4.0);
            return _proizvodnjaServis.PromeniJacinuUlja(biljka.Id, procenat);      
        }

        private List<Parfem> KreirajParfeme(List<Biljka> biljke, string vrstaParfema, int brojBocica, int netoKolicina)
        {
            var lista = new List<Parfem>();

            for (int i = 0; i < brojBocica; i++)
            {
                var biljka = biljke[i % biljke.Count];

                var parfem = NasumicniParfemHelper.GenerisiNasumicniParfem(biljka.Id);

                _loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, "Parfem uspesno kreiran");
                lista.Add(parfem);

                biljka.StanjeBiljke = StanjeBiljke.PRERADJENA;
                _biljkaRepo.Izmeni(biljka);
            }

            return lista;
        }

        private void SacuvajParfeme(List<Parfem> parfemi)
        {
            foreach (var p in parfemi)
            {
                if (!_parfemRepo.Dodaj(p)) _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "GRESKA!!");
            }
        }
    }
}
