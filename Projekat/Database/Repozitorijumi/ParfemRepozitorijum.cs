using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Database.Repozitorijumi
{
    public class ParfemRepozitorijum(IBazaPodataka bazaPodataka, ILoggerServis logger) : IParfemRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;
        private readonly ILoggerServis _logger = logger;

        public bool Dodaj(Parfem parfem)
        {
            if(PronadjiPoId(parfem.Id) is not null)
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, "NIJE PRONADJEN PARFEM OVDE PUCA");
                return false;
            }
            _bazaPodataka.Tabele.Parfemi.Add(parfem);
            if (!_bazaPodataka.SacuvajPromene())
            {
                _logger.EvidentirajDogadjaj(TipEvidencije.ERROR, "BAZA JEBE");
                return false;
            }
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
            return _bazaPodataka.SacuvajPromene();
        }
        public bool Ukloni(Parfem parfem)
        {
            if (PronadjiPoId(parfem.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.Parfemi.Remove(parfem);
            return _bazaPodataka.SacuvajPromene();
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

        public Parfem? PronadjiPoNazivu(string naziv)
        {
            return _bazaPodataka.Tabele.Parfemi
                .FirstOrDefault(x => x.Naziv == naziv) ?? new();
        }
    }
}
    