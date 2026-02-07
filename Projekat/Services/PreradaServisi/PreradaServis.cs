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

        public ICollection<Parfem> ZapocniPreradu(string tipParfema, int brojBocica, int netoKolicina)
        {
            if(!ValidacijaUnosa.Validiraj(brojBocica, netoKolicina))
            {
                _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Greska prilikom validacije unosa! Proveri podatke!");
                return [];
            }
            int potrebneBiljke = IzracunajPotrebanBrojBiljaka.Izracunaj(brojBocica, netoKolicina);
            var biljke = PronadjiUbraneBiljke.Pronadji(potrebneBiljke, _biljkaRepo, _loggerServis, _proizvodnjaServis);
            foreach (var item in biljke)
            {
                if (!BalansirajJacinuUlja(item))
                {
                    _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, $"Greska prilikom balansiranja jacine ulja! Biljka ID: {item.Id}");
                    continue;
                }
            }

            var parfemi = KreirajParfem.Kreiraj(biljke, brojBocica, netoKolicina, _biljkaRepo, _loggerServis);
            
            SacuvajParfeme(parfemi);
            return parfemi;
        }

        public IEnumerable<Parfem> PreuzmiGotoveParfeme()
        {
            return _parfemRepo.PronadjiSve();
        }

        public bool BalansirajJacinuUlja(Biljka biljka)
        {
            float procenat = (float)(biljka.JacinaUlja - 4.0);
            return _proizvodnjaServis.PromeniJacinuUlja(biljka.Id, procenat);      
        }

        private void SacuvajParfeme(List<Parfem> parfemi)
        {
            foreach (var p in parfemi)
            {
                if (!_parfemRepo.Dodaj(p)) _loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, $"Greska u cuvanju parfema! ID parfema: {p.Id}");
            }
        }
    }
}
