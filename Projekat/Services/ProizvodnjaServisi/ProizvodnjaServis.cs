using Domain.Modeli;
using Domain.PomocneMetode.Biljke;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProizvodnjaServisi
{
    public class ProizvodnjaServis(IBiljkaRepozitorijum biljkaRepozitorijum,
        ILoggerServis loggerServis) : IProizvodnjaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepozitorijum = biljkaRepozitorijum;
        private readonly ILoggerServis _loggerServis = loggerServis;

        public bool PosadiBiljku()
        {
            var biljka = NasumicnaBiljkaHelper.GenerisiNasumicnuBiljku();
            if (!_biljkaRepozitorijum.Dodaj(biljka))
            {
                _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.ERROR, "Neuspesno sadjenje biljke");
                return false;
            }

            biljka.StanjeBiljke = Domain.Enumeracije.StanjeBiljke.POSADJENA;
            _biljkaRepozitorijum.Izmeni(biljka);
            _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.INFO, $"Biljka ID: {biljka.Id}, Naziv {biljka.OpstiNaziv} uspesno posadjena");
            return true;
        }


        public bool PromeniJacinuUlja(Guid id, float procenat)
        {
            var biljka = _biljkaRepozitorijum.PronadjiPoId(id);

            if (biljka is null) return false;

            if (procenat <= 0) return false;

            //nema provere da li je jacina ulja > 5 ili < 1 jer se to nikad nece desiti (osim ako neko manuelno ne promeni)

            biljka.JacinaUlja *= procenat;
            _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.INFO, "Jacina ulja uspesno promenjena");
            return _biljkaRepozitorijum.Izmeni(biljka);
        }

        public bool UberiBiljku(Guid id)
        {
            var biljka = _biljkaRepozitorijum.PronadjiPoId(id);

            if (biljka is null) return false;

            biljka.StanjeBiljke = Domain.Enumeracije.StanjeBiljke.UBRANA;

            _loggerServis.EvidentirajDogadjaj(Domain.Enumeracije.TipEvidencije.INFO, "Biljka uspesno ubrana");
            return _biljkaRepozitorijum.Izmeni(biljka);
        }
        public ICollection<Biljka> PregledStanjaBiljaka()
        {
            return _biljkaRepozitorijum.PronadjiSve();
        }
    }
}
