using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Domain.PomocneMetode.Biljke
{
    public static class PronadjiUbraneBiljke
    {
        public static List<Biljka> Pronadji(int potrebne, IBiljkaRepozitorijum biljkaRepozitorijum, ILoggerServis loggerServis, IProizvodnjaServis proizvodnjaServis)
        {

            var ubrane = biljkaRepozitorijum.PronadjiSveUbrane();

            while (ubrane.Count < potrebne)
            {
                bool uspesno = proizvodnjaServis.PosadiBiljku();

                if (!uspesno)
                {
                    loggerServis.EvidentirajDogadjaj(TipEvidencije.ERROR, "Greska u sadnji biljke — proizvodnja nije uspela.");
                    continue;
                }

                var sve = biljkaRepozitorijum.PronadjiSvePosadjene();

                foreach (var item in sve)
                {
                    item.StanjeBiljke = StanjeBiljke.UBRANA;
                }

                ubrane = biljkaRepozitorijum.PronadjiSveUbrane();
            }

            return ubrane.Take(potrebne).ToList() ?? [];
        }
    }
}
