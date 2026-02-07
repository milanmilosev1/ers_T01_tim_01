using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Domain.PomocneMetode.Parfemi
{
    public static class KreirajParfem
    {
        public static List<Parfem> Kreiraj(List<Biljka> biljke, int brojBocica, int netoKolicina, IBiljkaRepozitorijum biljkaRepozitorijum, ILoggerServis loggerServis)
        {
            var lista = new List<Parfem>();

            for (int i = 0; i < brojBocica; i++)
            {
                var biljka = biljke[i % biljke.Count];

                var parfem = NasumicniParfemHelper.GenerisiNasumicniParfem(biljka.OpstiNaziv, biljka.Id);

                loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, "Parfem uspesno kreiran");
                lista.Add(parfem);

                biljka.StanjeBiljke = StanjeBiljke.PRERADJENA;
                biljkaRepozitorijum.Izmeni(biljka);
            }

            return lista;
        }
    }
}
