using Database.BazaPodataka;
using Database.Repozitorijumi;
using Domain.BazaPodataka;
using Domain.Factory;
using Domain.Helperi;
using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Presentation.Authentifikacija;
using Presentation.Meni;
using Services.AutenftikacioniServisi;
using Services.FiskalniRacunFactory;
using Services.LoggerServisi;
using Services.PakovanjeServisi;
using Services.PreradaServisi;
using Services.ProdajaServisi;
using Services.ProizvodnjaServisi;
using Services.SkladistenjeServisi;

namespace Loger_Bloger
{
    public class Program
    {
        public static void Main()
        { 
            

            //Baza
            IBazaPodataka bazaPodataka = new JsonBazaPodataka();
            
            //Repozitorijumi
            IKorisniciRepozitorijum korisniciRepo = new KorisniciRepozitorijum(bazaPodataka);
            IBiljkaRepozitorijum biljkaRepozitorijum = new BiljkaRepozitorijum(bazaPodataka);
            IParfemRepozitorijum parfemRepozitorijum = new ParfemRepozitorijum(bazaPodataka);
            IFiskalniRacunRepozitorijum racunRepozitorijum = new FiskalniRacunRepozitorijum(bazaPodataka);
            IAmbalazaRepozitorijum ambalazaRepozitorijum = new AmbalazaRepozitorijum(bazaPodataka);
            
            ILoggerServis loggerServis = new FileLoggerServis();

            //Factory
            IFiskalniRacunFactory fiskalniRacunFactory = new FiskalniRacunFactory();

            //Helperi
            IProizvodnjaServis proizvodnjaServis = new ProizvodnjaServis(biljkaRepozitorijum, loggerServis);
            IPreradaServis preradaServis = new PreradaServis(biljkaRepozitorijum, parfemRepozitorijum, proizvodnjaServis, loggerServis);
            IPakovanjeServis pakovanjeServis = new PakovanjeServis(ambalazaRepozitorijum, parfemRepozitorijum, loggerServis, preradaServis);
            ISkladistenjeServis skladistenjeServis;
            IProdajaValidacija prodajaValidacija = new ProdajaValidacija();
            IUkupnaCena ukupnaCena = new UkupnaCena();
            IProdajaValidacija validacija = new ProdajaValidacija();
            IAutentifikacijaServis autentifikacijaServis = new AutentifikacijaServis(korisniciRepo);

            //Servisi
            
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

            if (prijavljenKorisnik.Uloga == Domain.Enumeracije.TipKorisnika.MenadzerProdaje)
            {
                skladistenjeServis = new DistributivniCentarServis(ambalazaRepozitorijum, pakovanjeServis);
            }
            else
            {
                skladistenjeServis = new MagacinskiCentarServis(ambalazaRepozitorijum, pakovanjeServis);
            }

            IIzvlacenjeParfema izvlacenjeParfema = new IzvlacenjeParfema(skladistenjeServis, loggerServis);
            IProdajaServis prodajaServis = new ProdajaServis(parfemRepozitorijum, loggerServis, validacija, izvlacenjeParfema, ukupnaCena, racunRepozitorijum, fiskalniRacunFactory, skladistenjeServis, biljkaRepozitorijum);


            OpcijeMeni meni = new(proizvodnjaServis, prodajaServis, prijavljenKorisnik);
            meni.PrikaziMeni();
        }
    }
}
