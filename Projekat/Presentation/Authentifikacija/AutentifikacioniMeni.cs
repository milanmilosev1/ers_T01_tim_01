using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;

namespace Presentation.Authentifikacija
{
    public class AutentifikacioniMeni
    {
        private readonly IAutentifikacijaServis autentifikacijaServis;

        public AutentifikacioniMeni(IAutentifikacijaServis autentifikacijaServis)
        {
            this.autentifikacijaServis = autentifikacijaServis;
        }

        public bool TryLogin(out Korisnik korisnik)
        {
            korisnik = null;

            Console.WriteLine("\n=== PRIJAVA ===");

            Console.Write("Korisničko ime: ");
            string korisnickoIme = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Lozinka: ");
            string lozinka = Console.ReadLine()?.Trim() ?? "";

            var (uspesnaPrijava, prijavljen) =
                autentifikacijaServis.Prijava(korisnickoIme, lozinka);

            if (!uspesnaPrijava)
            {
                Console.WriteLine("Pogrešno korisničko ime ili lozinka.");
                return false;
            }

            korisnik = prijavljen;
            return true;
        }

        
        public void Registracija()
        {
            Console.WriteLine("\n=== REGISTRACIJA ===");

            Console.Write("Korisničko ime: ");
            string korisnickoIme = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Lozinka: ");
            string lozinka = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Ime i prezime: ");
            string imePrezime = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Uloga (0 - Prodavac, 1 - Menadžer): ");
            TipKorisnika uloga =
                (TipKorisnika)int.Parse(Console.ReadLine() ?? "0");

            Korisnik novi = new Korisnik(
                korisnickoIme,
                lozinka,
                imePrezime,
                uloga
            );

            bool uspesno = autentifikacijaServis.Registracija(novi);

            if (uspesno)
                Console.WriteLine("Registracija uspešna. Možete se prijaviti.");
            else
                Console.WriteLine("Korisničko ime već postoji.");
        }
    }
}
