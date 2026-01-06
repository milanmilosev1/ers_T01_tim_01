namespace Presentation.Meni
{
    public class OpcijeMeni
    {

        public void PrikaziMeni()
        {
            Console.WriteLine("\n============================================ Meni ===========================================");

            bool kraj = false;
            while (!kraj)
            {
                // TODO: Prikaz opcija menija
                //Radjeno tako da pri odabiru zeljene sekcije zavrsi sa radom.
                Console.WriteLine("\nIzaberite deo koji Vas zanima.");
                Console.WriteLine("Broj 1. za 'Proizvodju'.");
                Console.WriteLine("Broj 2. za 'Preradu'.");
                Console.WriteLine("Broj 3. za 'Pakovanje'.");
                Console.WriteLine("Broj 4. za 'Skladistenje'.");
                Console.WriteLine("Broj 5. za 'Prodaja'.");
                Console.Write("Unesite broj:");

                string broj = Console.ReadLine();
               
                if(!int.TryParse(broj, out int opcija))
                {
                    Console.WriteLine("\nMorate uneti broj.");
                }

                if (opcija < 1 || opcija > 5)
                {
                    Console.WriteLine("Izabrali ste opciju koja nije dostupna. Trenutno su dostupne opcije izmedju 1 - 5.");
                }

                switch (opcija)
                {
                    case 1:          
                            Console.WriteLine("\nTrenutno ste u sekciji 'Proizvodnja'.");
                            return;

                    case 2:
                            Console.WriteLine("\nTrenutno ste u sekciji 'Prerada'.");
                            return;

                    case 3:                        
                            Console.WriteLine("\nTrenutno ste u sekciji 'Pakovanje'.");
                            return;

                    case 4:
                            Console.WriteLine("\nTrenutno ste u sekciji 'Skladistenje'.");
                            return;

                    case 5:
                            Console.WriteLine("\nTrenutno ste u sekciji 'Prodaja'.");
                            return;

                }


            }
        }
    }

}
