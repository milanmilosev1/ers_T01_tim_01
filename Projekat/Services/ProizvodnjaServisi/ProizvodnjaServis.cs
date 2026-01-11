using Domain.Modeli;
using Domain.PomocneMetode.Biljke;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProizvodnjaServisi
{
    public class ProizvodnjaServis(IBiljkaRepozitorijum biljkaRepozitorijum) : IProizvodnjaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepozitorijum = biljkaRepozitorijum;
        public bool PosadiBiljku()
        {
            return _biljkaRepozitorijum.Dodaj(NasumicnaBiljkaHelper.GenerisiNasumicnuBiljku());
        }


        public bool PromeniJacinuUlja(Guid id, float procenat)
        {
            Biljka? biljka = _biljkaRepozitorijum.PronadjiPoId(id);

            if (biljka is null) return false;

            if (procenat <= 0) return false;

            //nema provere da li je jacina ulja > 5 ili < 1 jer se to nikad nece desiti (osim ako neko manuelno ne promeni)
            
            biljka.JacinaUlja *= procenat;
            return _biljkaRepozitorijum.Izmeni(biljka);
        }

        public bool UberiBiljku(Guid id)
        {
            Biljka? biljka = _biljkaRepozitorijum.PronadjiPoId(id);

            if (biljka is null) return false;

            return _biljkaRepozitorijum.Ukloni(biljka);
        }
        public ICollection<Biljka> PregledStanjaBiljaka()
        {
            return _biljkaRepozitorijum.PronadjiSve();
        }
    }
}
