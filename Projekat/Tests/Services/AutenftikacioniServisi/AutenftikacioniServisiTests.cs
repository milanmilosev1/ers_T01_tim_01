using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
 // ⬅⬅⬅ BITNO

namespace Tests.Services.AutentifikacioniServisi
{
    [TestFixture]
    public class AutentifikacioniServisTests
    {
        private Mock<IKorisniciRepozitorijum> _korisniciRepo;
        private Mock<ILoggerServis> _logger;
        private AutentifikacioniServis _servis; 

        [SetUp]
        public void Setup()
        {
            _korisniciRepo = new Mock<IKorisniciRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _servis = new AutentifikacioniServis(
                _korisniciRepo.Object,
                _logger.Object
            );
        }

        // ================= PRIJAVA – TAČNI PODACI =================
        [Test]
        public void Prijava_TacniPodaci_VracaTrue()
        {
            var korisnik = new Korisnik("maja", "123", "Maja Majic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("maja"))
                .Returns(korisnik);

            var rezultat = _servis.Prijava("maja", "123");

            Assert.That(rezultat.uspesnaAutentifikacija, Is.True);
            Assert.That(rezultat.prijavljen, Is.Not.Null);
        }

        // ================= PRIJAVA – NETACNI PODACI =================
        [Test]
        public void Prijava_NetacniPodaci_VracaFalse()
        {
            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera"))
                .Returns(new Korisnik());

            var rezultat = _servis.Prijava("pera", "123");

            Assert.That(rezultat.uspesnaAutentifikacija, Is.False);
            Assert.That(rezultat.prijavljen.KorisnickoIme, Is.Empty);
        }

        // ================= REGISTRACIJA – MOŽE =================
        [Test]
        public void Registracija_KorisnickoImeNePostoji_VracaTrue()
        {
            var novi = new Korisnik("novi", "123", "Novi Korisnik", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("novi"))
                .Returns(new Korisnik());

            var rezultat = _servis.Registracija(novi);

            Assert.That(rezultat, Is.True);

            _korisniciRepo.Verify(
                x => x.DodajKorisnika(novi),
                Times.Once
            );
        }

        // ================= REGISTRACIJA – NE MOŽE =================
        [Test]
        public void Registracija_KorisnickoImePostoji_VracaFalse()
        {
            var postojeci = new Korisnik("admin", "123", "Admin", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("admin"))
                .Returns(postojeci);

            var novi = new Korisnik("admin", "999", "Fake", TipKorisnika.Prodavac);

            var rezultat = _servis.Registracija(novi);

            Assert.That(rezultat, Is.False);

            _korisniciRepo.Verify(
                x => x.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }
    }
}