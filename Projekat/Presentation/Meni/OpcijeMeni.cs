using Domain.Modeli;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class OpcijeMeni(IProizvodnjaServis proizvodnjaServis,
        IProdajaServis prodajaServis)
    {
        private readonly IProizvodnjaServis _proizvodnjaServis = proizvodnjaServis;
        private readonly IProdajaServis _prodajaServis = prodajaServis;

        private static int UcitajOpciju(int min, int max)
        {
            while (true)
            {
                var input = Console.ReadLine();

                if (!int.TryParse(input, out int opcija))
                {
                    Console.WriteLine("Morate uneti broj.");
                    continue;
                }

                if (opcija < min || opcija > max)
                {
                    Console.WriteLine($"Izaberite opciju između {min} i {max}.");
                    continue;
                }

                return opcija;
            }
        }

        private static void PrikaziListu<T>(IEnumerable<T> lista, Func<T, string> format)
        {
            int i = 1;
            foreach (var item in lista)
            {
                Console.WriteLine($"{i++}. {format(item)}");
            }
        }

        public void PrikaziMeni()
        {
            while (true)
            {
                Console.WriteLine("\n================ MENI ================");
                Console.WriteLine("1. Prodaja parfema");
                Console.WriteLine("2. Pregled kataloga parfema");
                Console.WriteLine("3. Pregled trenutnog stanja biljaka");
                Console.WriteLine("4. Odjava");

                int opcija = UcitajOpciju(1, 4);

                switch (opcija)
                {
                    case 1:
                        PokreniProdaju();
                        break;

                    case 2:
                        PrikaziKatalog();
                        break;

                    case 3:
                        PregledStanjaBiljaka();
                        break;

                    case 4:
                        Console.WriteLine("Odjavili ste se.");
                        return;
                }
            }
        }

        private void PrikaziKatalog()
        {
            var parfemi = _prodajaServis.PrikaziKatalogParfema();

            if (parfemi.Count == 0)
            {
                Console.WriteLine("Nema parfema za prikaz.");
                return;
            }

            Console.WriteLine(Parfem.Header());
            PrikaziListu(parfemi, p => p.ToString());
            
        }

        private void PokreniProdaju()
        {
            Console.WriteLine("Prodaja još nije implementirana.");
        }

        private void PregledStanjaBiljaka()
        {
            ICollection<Biljka> biljke = _proizvodnjaServis.PregledStanjaBiljaka();
            Console.WriteLine("============================================ PREGLED BILJAKA ===============================================\n");
            Console.WriteLine(Biljka.Header());
            foreach (var item in biljke)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("====================================================================================================================");
        }
    }
}
