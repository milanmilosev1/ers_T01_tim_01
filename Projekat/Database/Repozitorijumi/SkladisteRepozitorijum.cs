using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class SkladisteRepozitorijum(IBazaPodataka bazaPodataka) : ISkladisteRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;
        public bool Dodaj(Skladiste skladiste)
        {
            if (PronadjiPoId(skladiste.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Skladista.Add(skladiste);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public bool Izmeni(Skladiste izmenjenoSkladiste)
        {
            var pronadjeno = PronadjiPoId(izmenjenoSkladiste.Id);
            if (pronadjeno is null)
            {
                return false;
            }
            pronadjeno.Naziv = izmenjenoSkladiste.Naziv;
            pronadjeno.Lokacija = izmenjenoSkladiste.Lokacija;
            pronadjeno.MaksimalniBroj = izmenjenoSkladiste.MaksimalniBroj;
            _bazaPodataka.SacuvajPromene();
            return true;
        }
        public bool Ukloni(Skladiste skladiste)
        {
            if (PronadjiPoId(skladiste.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Skladista.Remove(skladiste);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public Skladiste? PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.Skladista
                .FirstOrDefault(x => x.Id == id);
        }

        public ICollection<Skladiste> PronadjiSve()
        {
            return _bazaPodataka.Tabele.Skladista
                .ToList();
        }

    }
}
