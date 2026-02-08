using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class KorisnikTests
    {
        [Test]
        [TestCase("bojana", "123", "Bojana Andic")]
        [TestCase("ana", "123", "Ana Lanic")]
        [TestCase("marko", "123", "Marko Lukic")]
        public void KonstruktorOkej(string korisnickoIme, string lozinka, string imePrezime)
        {
            Korisnik korisnik = new(korisnickoIme, lozinka, imePrezime, TipKorisnika.Prodavac);

           
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(korisnickoIme));
            Assert.That(korisnik.Lozinka, Is.EqualTo(lozinka));
            Assert.That(korisnik.ImePrezime, Is.EqualTo(imePrezime));
        }
    }
}
