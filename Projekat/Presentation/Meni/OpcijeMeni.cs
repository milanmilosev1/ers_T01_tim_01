using Domain.Modeli;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class OpcijeMeni(IProizvodnjaServis proizvodnjaServis,
        IProdajaServis prodajaServis,
        Korisnik korisnik)
    {
        private readonly IProizvodnjaServis _proizvodnjaServis = proizvodnjaServis;
        private readonly IProdajaServis _prodajaServis = prodajaServis;
        private readonly Korisnik _korisnik = korisnik;
        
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

        public void PrikaziMeni()
        {
            while (true)
            {
                Console.WriteLine("\n================ MENI ================");
                Console.WriteLine("1. Pregled kataloga parfema");
                Console.WriteLine("2. Pregled trenutnog stanja biljaka");

                if(_korisnik.Uloga == Domain.Enumeracije.TipKorisnika.MenadzerProdaje)
                {
                    Console.WriteLine("3. Pregled svih racuna");
                }
                Console.WriteLine("0. Odjava");

                int opcija = UcitajOpciju(0, 3);

                switch (opcija)
                {
                    case 1:
                        PrikaziKatalog();
                        break;

                    case 2:
                        PregledStanjaBiljaka();
                        break;

                    case 3:
                        if(_korisnik.Uloga != Domain.Enumeracije.TipKorisnika.MenadzerProdaje)
                        {
                            Console.WriteLine("Pogresan unos");
                            break;
                        }
                        PrikaziSveFiskalneRacune();
                        break;

                    case 0:
                        Console.WriteLine("Odjavili ste se.");
                        return;                
                }
            }
        }

        private void PrikaziSveFiskalneRacune()
        {
            var racuni = _prodajaServis.PrikazSvihRacuna();

            Console.WriteLine($"Broj racuna: {racuni.Count}");

            foreach (var item in racuni)
            {
                Console.WriteLine(item);
            }
        }

        private void PrikaziKatalog()
        {
            var parfemi = (List<Parfem>)_prodajaServis.PrikaziKatalogParfema();

            if (parfemi.Count == 0)
            {
                Console.WriteLine("Nema parfema za prikaz.");
                return;
            }


            Console.WriteLine(Parfem.Header());

            for (int i = 0; i < parfemi.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {parfemi[i]}");
            }

            Console.Write("Izaberite parfem: ");

            int izbor = UcitajOpciju(1, parfemi.Count);

            var parfem = parfemi[izbor - 1];

            if(izbor <= 0 || izbor > parfemi.Count)
            {
                Console.WriteLine("Uneli ste pogresan broj!");
                return;
            }
            Console.Write("Unesite kolicinu: ");
            int kolicina = UcitajOpciju(1, int.MaxValue);

            var fiskalniRacun = PokreniProdaju(parfem, kolicina);

            Console.WriteLine(fiskalniRacun);

        }

        private FiskalniRacun PokreniProdaju(Parfem parfem, int kolicina)
        {
            return _prodajaServis.ProdajParfem(parfem.Id, kolicina, Domain.Enumeracije.TipProdaje.MALOPRODAJA, Domain.Enumeracije.NacinPlacanja.GOTOVINA);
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
