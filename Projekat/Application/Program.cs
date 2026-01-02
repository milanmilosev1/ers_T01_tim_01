using Domain.Modeli;
using Domain.Servisi;
using Domain.Repozitorijumi;
using Domain.BazaPodataka;

using Database.BazaPodataka;
using Database.Repozitorijumi;

using Services.AutenftikacioniServisi;
using Presentation.Authentifikacija;
using Presentation.Meni;

namespace Loger_Bloger
{
    public class Program
    {
        public static void Main()
        {
            
            IBazaPodataka bazaPodataka = new JsonBazaPodataka();

            
            IKorisniciRepozitorijum korisniciRepo =
                new KorisniciRepozitorijum(bazaPodataka);

           
            IAutentifikacijaServis autentifikacijaServis =
                new AutentifikacijaServis(korisniciRepo);

            
            AutentifikacioniMeni authMeni =
                new AutentifikacioniMeni(autentifikacijaServis);

            Korisnik prijavljenKorisnik = null;
            bool zavrsiProgram = false;

            while (!zavrsiProgram)
            {
                Console.WriteLine("\n===== PARFIMERIJA =====");
                Console.WriteLine("1. Registracija");
                Console.WriteLine("2. Prijava");
                Console.WriteLine("0. Izlaz");
                Console.Write("Izbor: ");

                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        authMeni.Registracija();
                        break;

                    case "2":
                        if (authMeni.TryLogin(out prijavljenKorisnik))
                        {
                            
                            zavrsiProgram = true;
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Nepoznata opcija.");
                        break;
                }
            }

            
            Console.WriteLine(
                $"\nDobrodošli {prijavljenKorisnik.ImePrezime} ({prijavljenKorisnik.Uloga})"
            );

            
            /*OpcijeMeni meni = new OpcijeMeni();
            meni.PrikaziMeni();*/
        }
    }
}
