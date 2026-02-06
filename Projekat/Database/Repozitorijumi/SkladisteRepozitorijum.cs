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
            if (PronadjiPoId(skladiste.Id) is not null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Skladista.Add(skladiste);
            return _bazaPodataka.SacuvajPromene();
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
            return _bazaPodataka.SacuvajPromene();
        }
        public bool Ukloni(Skladiste skladiste)
        {
            if (PronadjiPoId(skladiste.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Skladista.Remove(skladiste);
            return _bazaPodataka.SacuvajPromene();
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
