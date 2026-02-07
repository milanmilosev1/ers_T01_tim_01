using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Domain.PomocneMetode.Parfemi
{
    public static class IzbrisiIzBaze
    {
        public static void Izbrisi(int kolicina, Parfem parfem, IParfemRepozitorijum parfemRepozitorijum)
        {
            for(int i = 0; i < kolicina; i++)
            {
                var uklonjen = parfemRepozitorijum.PronadjiPoNazivu(parfem.Naziv);
                if (uklonjen is null) return;
                parfemRepozitorijum.Ukloni(uklonjen);
            }
        }
    }
}
