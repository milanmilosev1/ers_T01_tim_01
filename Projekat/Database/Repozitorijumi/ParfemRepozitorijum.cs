using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class ParfemRepozitorijum(IBazaPodataka bazaPodataka) : IParfemRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;

        public bool Dodaj(Parfem parfem)
        {
            if(PronadjiPoId(parfem.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Parfemi.Add(parfem);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public bool Izmeni(Parfem izmenjenParfem)
        {
            var postojeci = PronadjiPoId(izmenjenParfem.Id);
            if (postojeci is null)
            {
                return false;
            }
            postojeci.Naziv = izmenjenParfem.Naziv;
            postojeci.TipParfema = izmenjenParfem.TipParfema;
            postojeci.NetoKolicina = izmenjenParfem.NetoKolicina;
            postojeci.SerijskiBroj = izmenjenParfem.SerijskiBroj;
            postojeci.IdBiljke = izmenjenParfem.IdBiljke;
            postojeci.RokTrajanja = izmenjenParfem.RokTrajanja;
            _bazaPodataka.SacuvajPromene();
            return true; 
        }
        public bool Ukloni(Parfem parfem)
        {
            if (PronadjiPoId(parfem.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Parfemi.Remove(parfem);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public Parfem? PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.Parfemi
                .FirstOrDefault(x => x.Id == id);
        }

        public Parfem? PronadjiPoSerijskomBroju(string serijskiBroj)
        {
            return _bazaPodataka.Tabele.Parfemi
                .FirstOrDefault(x => x.SerijskiBroj == serijskiBroj);
        }

        public ICollection<Parfem> PronadjiSve()
        {
            return _bazaPodataka.Tabele.Parfemi
                .ToList() ?? []; 
        }

        public IList<Parfem> PronadjiPoTipu(TipParfema tip)
        {
            return _bazaPodataka.Tabele.Parfemi
                .Where(x => x.TipParfema == tip)
                .ToList() ?? [];
        }
    }
}
    