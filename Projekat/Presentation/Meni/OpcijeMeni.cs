using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode.Parfemi;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class OpcijeMeni(IProizvodnjaServis proizvodnjaServis,
        IProdajaServis prodajaServis,
        Korisnik korisnik,
        IParfemRepozitorijum parfemRepozitorijum)
    {
        private readonly IProizvodnjaServis _proizvodnjaServis = proizvodnjaServis;
        private readonly IParfemRepozitorijum _parfemRepozitorijum = parfemRepozitorijum;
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

                if(_korisnik.Uloga == TipKorisnika.MenadzerProdaje)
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
                        if(_korisnik.Uloga != TipKorisnika.MenadzerProdaje)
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
            var parfemi = (List<string>)_prodajaServis.PrikaziKatalogParfema();

            if (parfemi.Count == 0)
            {
                Console.WriteLine("\n\nNema parfema za prikaz.");
                return;
            }

            Console.WriteLine("\n\n");
            StampajParfem.StampajNumerisanuListu(parfemi, _parfemRepozitorijum);

            Console.Write("\nIzaberite parfem: ");

            int izbor = UcitajOpciju(1, parfemi.Count);

            var izabrani = parfemi[izbor - 1];

            var parfem = _parfemRepozitorijum.PronadjiPoNazivu(izabrani);
            if(parfem is null)
            {
                Console.WriteLine("Parfem nije pronadjen!");
                return;
            }

            Console.Write("\nUnesite kolicinu: ");
            int kolicina = UcitajOpciju(1, int.MaxValue);

            Console.Write("\nIzaberite tip prodaje (0. Maloprodaja, 1. Veleprodaja): ");
            int unosTip = UcitajOpciju(0, 1);
            TipProdaje tipProdaje;
            if (unosTip == 0) tipProdaje = TipProdaje.MALOPRODAJA;
            else tipProdaje = TipProdaje.VELOPRODAJA;

            Console.Write("\nIzaberite nacin placanja (0. Gotovina, 1. Uplata na racun, 2. Kartica): ");
            var nacinUnos = UcitajOpciju(0, 2);
            NacinPlacanja nacinPlacanja;

            if (nacinUnos == 0) nacinPlacanja = NacinPlacanja.GOTOVINA;
            else if (nacinUnos == 1) nacinPlacanja = NacinPlacanja.UPLATA_NA_RACUN;
            else nacinPlacanja = NacinPlacanja.KARTICA;

            var fiskalniRacun = PokreniProdaju(parfem, kolicina, tipProdaje, nacinPlacanja);

            Console.WriteLine(fiskalniRacun);
        }

        private FiskalniRacun PokreniProdaju(Parfem parfem, int kolicina, TipProdaje tipProdaje, NacinPlacanja nacin)
        {
            return _prodajaServis.ProdajParfem(parfem.Id, kolicina, tipProdaje, nacin);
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
