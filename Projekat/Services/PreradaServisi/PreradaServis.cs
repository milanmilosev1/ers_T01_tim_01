using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services
{
    public class PreradaServis : IPreradaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly IProizvodnjaServis _proizvodnjaServis;

        public PreradaServis(
            IBiljkaRepozitorijum biljkaRepo,
            IParfemRepozitorijum parfemRepo,
            IProizvodnjaServis proizvodnjaServis)
        {
            _biljkaRepo = biljkaRepo;
            _parfemRepo = parfemRepo;
            _proizvodnjaServis = proizvodnjaServis;
        }

        public ICollection<Parfem> ZapocniPreradu(string vrstaParfema, int brojBocica, int netoKolicina)
        {
            ValidirajUnos(vrstaParfema, brojBocica, netoKolicina);

            int potrebneBiljke = IzracunajPotrebanBrojBiljaka(brojBocica, netoKolicina);

            var biljke = PronadjiUbraneBiljke(potrebneBiljke);

            BalansirajJacinuUlja(biljke);

            var parfemi = KreirajParfeme(biljke, vrstaParfema, brojBocica, netoKolicina);

            SacuvajParfeme(parfemi);

            return parfemi;
        }

        public IEnumerable<Parfem> PreuzmiGotoveParfeme()
        {
            return _parfemRepo.PronadjiSve();
        }

        private void ValidirajUnos(string vrstaParfema, int brojBocica, int netoKolicina)
        {
            if (string.IsNullOrWhiteSpace(vrstaParfema))
                throw new ArgumentException("Vrsta parfema je obavezna.");

            if (brojBocica <= 0)
                throw new ArgumentException("Broj bočica mora biti veći od 0.");

            if (netoKolicina <= 0)
                throw new ArgumentException("Količina mora biti veća od 0.");
        }

        private int IzracunajPotrebanBrojBiljaka(int brojBocica, int netoKolicina)
        {
            return (brojBocica * netoKolicina) / 50;
        }

        private List<Biljka> PronadjiUbraneBiljke(int potrebne)
        {
            
            var sve = _biljkaRepo.PronadjiSve().ToList();

            var ubrano = sve.Where(b => b.StanjeBiljke == StanjeBiljke.UBRANA).ToList();

            
            while (ubrano.Count < potrebne)
            {
                bool uspesno = _proizvodnjaServis.PosadiBiljku();

                if (!uspesno)
                    throw new Exception("Greška u sadnji biljke — proizvodnja nije uspela.");

                
                sve = _biljkaRepo.PronadjiSve().ToList();
                ubrano = sve.Where(b => b.StanjeBiljke == StanjeBiljke.UBRANA).ToList();
            }

            return ubrano.Take(potrebne).ToList();
        }

        private void BalansirajJacinuUlja(List<Biljka> biljke)
        {
            foreach (var biljka in biljke)
            {
                if (biljka.JacinaUlja > 4.0)
                {
                    float procenat = (float)(biljka.JacinaUlja - 4.0);

                    _proizvodnjaServis.PromeniJacinuUlja(biljka.Id, procenat);
                }
            }
        }

        private List<Parfem> KreirajParfeme(List<Biljka> biljke, string vrstaParfema, int brojBocica, int netoKolicina)
        {
            var lista = new List<Parfem>();

            for (int i = 0; i < brojBocica; i++)
            {
                var biljka = biljke[i % biljke.Count];

                var parfem = new Parfem
                {
                    Id = Guid.NewGuid(),
                    Naziv = vrstaParfema,
                    TipParfema = TipParfema.PARFEM,
                    NetoKolicina = netoKolicina,
                    SerijskiBroj = $"P-{Guid.NewGuid()}",
                    IdBiljke = biljka.Id,
                    RokTrajanja = DateOnly.FromDateTime(DateTime.Now.AddYears(3))
                };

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
                _parfemRepo.Dodaj(p);
            }
        }

        private string GenerickiSerijskiBroj()
        {
            throw new NotImplementedException();
        }
    }
}
