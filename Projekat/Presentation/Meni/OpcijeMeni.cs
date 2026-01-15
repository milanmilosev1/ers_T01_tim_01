using Domain.Modeli;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class OpcijeMeni(IProizvodnjaServis proizvodnjaServis,
        IProdajaServis prodajaServis)
    {
        private readonly IProizvodnjaServis _proizvodnjaServis = proizvodnjaServis;
        private readonly IProdajaServis _prodajaServis = prodajaServis;

        public void PrikaziMeni()
        {
            bool kraj = false;
            while (!kraj)
            {
                Console.WriteLine("\n============================================ Meni ===========================================");
                Console.WriteLine("\n1. Prodaja parfema\n2. Pregled prodatih parfema\n3. Pregled trenutnog stanja biljaka\n4. Odjava");

                string? broj = Console.ReadLine();

                if (!int.TryParse(broj, out int opcija))
                {
                    Console.WriteLine("\nMorate uneti broj.");
                }

                if (opcija < 1 || opcija > 3)
                {
                    Console.WriteLine("Izabrali ste opciju koja nije dostupna. Trenutno su dostupne opcije izmedju 1 - 5.");
                }

                switch (opcija)
                {
                    case 1:
                        Console.WriteLine("\nPokrenuta prodaja, trenutno ne radi nista");
                        break;

                    case 2:
                        var dostupni = _prodajaServis.PrikaziKatalogParfema();
                        if(dostupni.Count == 0)
                        {
                            Console.WriteLine("Nema parfema za prikazivanje");
                            break;
                        }
                        
                        Console.WriteLine(Parfem.Header());
                        int brojac = 0;
                        foreach (var item in dostupni)
                        {
                            Console.WriteLine($"{++brojac}. " + item.ToString());
                        }
                        break;

                    case 3:
                        PregledStanjaBiljaka();
                        break;
                    case 4:
                        Console.WriteLine("\nOdjavili ste se");
                        return;
                }
            }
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
