using Domain.Modeli;
using Domain.Servisi;
using Domain.Repozitorijumi;
using Domain.BazaPodataka;
using Database.BazaPodataka;
using Database.Repozitorijumi;
using Services.AutenftikacioniServisi;
using Presentation.Authentifikacija;
using Presentation.Meni;
using Services.ProizvodnjaServisi;
using Services.LoggerServisi;
using Services.ProdajaServisi;

namespace Loger_Bloger
{
    public class Program
    {
        public static void Main()
        {
            ILoggerServis loggerServis = new FileLoggerServis();
            IBazaPodataka bazaPodataka = new JsonBazaPodataka();
            IKorisniciRepozitorijum korisniciRepo = new KorisniciRepozitorijum(bazaPodataka);
            IAutentifikacijaServis autentifikacijaServis = new AutentifikacijaServis(korisniciRepo);
            IBiljkaRepozitorijum biljkaRepozitorijum = new BiljkaRepozitorijum(bazaPodataka);
            IParfemRepozitorijum parfemRepozitorijum = new ParfemRepozitorijum(bazaPodataka);
            IFiskalniRacunRepozitorijum racunRepozitorijum = new FiskalniRacunRepozitorijum(bazaPodataka);
            //resiti posle implementacije sktadistenje servisa
            //ISkladistenjeServis skladistenjeServis = new SladistenjeServis();
            IProizvodnjaServis proizvodnjaServis = new ProizvodnjaServis(biljkaRepozitorijum, loggerServis);
            //IProdajaServis prodajaServis = new ProdajaServis(parfemRepozitorijum, loggerServis, racunRepozitorijum,skladistenjeServis);
            AutentifikacioniMeni authMeni = new(autentifikacijaServis);
            Korisnik prijavljenKorisnik = new();
            bool zavrsiProgram = false;

            while (!zavrsiProgram)
            {
                Console.WriteLine("\n===== PARFIMERIJA =====");
                Console.WriteLine("1. Registracija");
                Console.WriteLine("2. Prijava");
                Console.WriteLine("0. Izlaz");
                Console.Write("Izbor: ");

                string? izbor = Console.ReadLine();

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

            OpcijeMeni meni = new(proizvodnjaServis, prodajaServis);
            meni.PrikaziMeni();
        }
    }
}
