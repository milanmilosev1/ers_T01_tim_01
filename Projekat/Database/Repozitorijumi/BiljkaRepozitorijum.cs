using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class BiljkaRepozitorijum(IBazaPodataka bazaPodataka) : IBiljkaRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;
        
        public bool Dodaj(Biljka biljka)
        {
            if (PronadjiPoId(biljka.Id) is not null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Biljke.Add(biljka);
            return _bazaPodataka.SacuvajPromene();
        }

        public bool Izmeni(Biljka izmenjenaBiljka)
        {
            var postojeca = PronadjiPoId(izmenjenaBiljka.Id);
            if (postojeca is null)
            {
                return false;
            }
            postojeca.OpstiNaziv = izmenjenaBiljka.OpstiNaziv;
            postojeca.JacinaUlja = izmenjenaBiljka.JacinaUlja;
            postojeca.LatinskiNaziv = izmenjenaBiljka.LatinskiNaziv;
            postojeca.ZemljaOriginalnogPorekla = izmenjenaBiljka.ZemljaOriginalnogPorekla;
            postojeca.StanjeBiljke = izmenjenaBiljka.StanjeBiljke;
            _bazaPodataka.SacuvajPromene();
            return _bazaPodataka.SacuvajPromene();
        }

        public bool Ukloni(Biljka biljka)
        {
            Biljka? postojeca = PronadjiPoId(biljka.Id);

            if (postojeca is null)
            {
                return false;
            }

            _bazaPodataka.Tabele.Biljke.Remove(postojeca);
            return _bazaPodataka.SacuvajPromene();
        }

        public Biljka? PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.Biljke
                .FirstOrDefault(x => x.Id == id);
        }

        public ICollection<Biljka> PronadjiSve()
        {
            return _bazaPodataka.Tabele.Biljke
                .ToList();
        }

        public ICollection<Biljka> PronadjiSveUbrane()
        {
            return _bazaPodataka.Tabele.Biljke
                .Where(x => x.StanjeBiljke == Domain.Enumeracije.StanjeBiljke.UBRANA)
                .ToList();
        }

        public ICollection<Biljka> PronadjiSvePosadjene()
        {
            return _bazaPodataka.Tabele.Biljke
                .Where(x => x.StanjeBiljke == Domain.Enumeracije.StanjeBiljke.POSADJENA)
                .ToList();
        }
    }
}
