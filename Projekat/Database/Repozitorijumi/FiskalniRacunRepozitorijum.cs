using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class FiskalniRacunRepozitorijum(IBazaPodataka bazaPodataka) : IFiskalniRacunRepozitorijum
    {
        private readonly IBazaPodataka _bazaPodataka = bazaPodataka;
        public bool Dodaj(FiskalniRacun fiskalniRacun)
        {
            if (PronadjiPoId(fiskalniRacun.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.FiskalniRacuni.Add(fiskalniRacun);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public bool Izmeni(FiskalniRacun izmenjenFiskalniRacun)
        {
            var pronadjen = PronadjiPoId(izmenjenFiskalniRacun.Id);
            if (pronadjen is null)
            {
                return false;
            }
            pronadjen.TipProdaje = izmenjenFiskalniRacun.TipProdaje;
            pronadjen.NacinPlacanja = izmenjenFiskalniRacun.NacinPlacanja;
            pronadjen.IdParfema = izmenjenFiskalniRacun.IdParfema;
            pronadjen.KolicinaParfema = izmenjenFiskalniRacun.KolicinaParfema;
            pronadjen.Iznos = izmenjenFiskalniRacun.Iznos;
            _bazaPodataka.SacuvajPromene();
            return true;
        }
        
        public bool Ukloni(FiskalniRacun fiskalniRacun)
        {
            if (PronadjiPoId(fiskalniRacun.Id) is null)
            {
                return false;
            }
            _bazaPodataka.Tabele.FiskalniRacuni.Remove(fiskalniRacun);
            _bazaPodataka.SacuvajPromene();
            return true;
        }

        public FiskalniRacun? PronadjiPoId(Guid id)
        {
            return _bazaPodataka.Tabele.FiskalniRacuni
                .FirstOrDefault(x => x.Id == id);
        }

        public ICollection<FiskalniRacun> PronadjiSve()
        {
            return _bazaPodataka.Tabele.FiskalniRacuni
                .ToList();
        }

    }
}
    