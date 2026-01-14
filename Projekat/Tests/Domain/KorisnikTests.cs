using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class KorisnikTests
    {
        // TODO: Implement unit tests for the Korisnik class
        [Test]
        [TestCase("neca", "123", "Nemanja Vuksa")]
        [TestCase("miki", "123", "Milan Milosev")]
        [TestCase("cizi", "123", "Igor Cizik")]
        public void KonstruktorOkej(string korisnickoIme, string lozinka, string imePrezime)
        {
            // Kreiranje potrebnih promenljivih za test
            Korisnik korisnik = new(korisnickoIme, lozinka, imePrezime, TipKorisnika.Prodavac);

            // Provera da li je ocekivani rezultat jednak rezultatu testa
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(korisnickoIme));
            Assert.That(korisnik.Lozinka, Is.EqualTo(lozinka));
            Assert.That(korisnik.ImePrezime, Is.EqualTo(imePrezime));
        }

    }
}
