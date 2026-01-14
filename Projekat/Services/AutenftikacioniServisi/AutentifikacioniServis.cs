using Domain.Modeli;
using Domain.Servisi;
using Domain.Repozitorijumi;

namespace Services.AutenftikacioniServisi
{
    public class AutentifikacijaServis : IAutentifikacijaServis
    {
        private readonly IKorisniciRepozitorijum _korisnikRepozitorijum;

        public AutentifikacijaServis(IKorisniciRepozitorijum korisnikRepozitorijum)
        {
            _korisnikRepozitorijum = korisnikRepozitorijum;
        }

        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {

            if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrWhiteSpace(lozinka))
                return (false, null);

            Korisnik korisnik =
                _korisnikRepozitorijum.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme);

            if (korisnik.KorisnickoIme == string.Empty)
                return (false, null);

            if (korisnik.Lozinka != lozinka)
                return (false, null);

            return (true, korisnik);
        }

        public bool Registracija(Korisnik korisnik)
        {
            if (korisnik is null) return false;

            if (string.IsNullOrWhiteSpace(korisnik.KorisnickoIme) || string.IsNullOrWhiteSpace(korisnik.Lozinka))
                return false;

            Korisnik postojeci =
                _korisnikRepozitorijum.PronadjiKorisnikaPoKorisnickomImenu(korisnik.KorisnickoIme);

            if (postojeci.KorisnickoIme != string.Empty)
                return false;

            _korisnikRepozitorijum.DodajKorisnika(korisnik);
            return true;
        }

    }
}
