using Domain.Repozitorijumi;

namespace Domain.PomocneMetode.Parfemi
{
    public static class StampajParfem
    {
        public static void StampajNumerisanuListu(
            ICollection<string> naziviParfema,
            IParfemRepozitorijum parfemRepozitorijum)
        {
            if (naziviParfema is null || naziviParfema.Count == 0)
            {
                Console.WriteLine("Lista je prazna.");
                return;
            }

            var sviParfemi = parfemRepozitorijum.PronadjiSve() ?? [];

            int i = 1;
            foreach (var naziv in naziviParfema)
            {
                int dostupno = sviParfemi.Count(p => p.Naziv == naziv);

                Console.WriteLine($"{i}. {naziv} (dostupno: {dostupno})");
                i++;
            }
        }
    }
}
