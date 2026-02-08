using Domain.Modeli;
using Domain.Repozitorijumi;
using Moq;
using NUnit.Framework;
using Services.AutenftikacioniServisi;

namespace Tests.Services.AutenftikacioniServisi
{
    [TestFixture]
    public class AutentifikacioniServisTests
    {
        private Mock<IKorisniciRepozitorijum> _korisniciRepoMock;
        private AutentifikacijaServis _servis;

        [SetUp]
        public void SetUp()
        {
            _korisniciRepoMock = new Mock<IKorisniciRepozitorijum>();
            _servis = new AutentifikacijaServis(_korisniciRepoMock.Object);
        }

        [Test]
        public void Prijava_VracaTrue_KadaSuPodaciTacni()
        {
            //Arrange
            var korisnik = new Korisnik
            {
                KorisnickoIme = "pera",
                Lozinka = "123"
            };

            _korisniciRepoMock
                .Setup(r => r.PronadjiKorisnikaPoKorisnickomImenu("pera"))
                .Returns(korisnik);

            //Act
            var (uspesno, rezultat) = _servis.Prijava("pera", "123");

            //Assert
            Assert.That(uspesno, Is.True);
            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.KorisnickoIme, Is.EqualTo("pera"));
        }

        [Test]
        public void Prijava_VracaFalse_KadaJeLozinkaNetacna()
        {
            // Arrange
            var korisnik = new Korisnik
            {
                KorisnickoIme = "pera",
                Lozinka = "123"
            };

            _korisniciRepoMock
                .Setup(r => r.PronadjiKorisnikaPoKorisnickomImenu("pera"))
                .Returns(korisnik);

            // Act
            var (uspesno, rezultat) = _servis.Prijava("pera", "pogresna");

            // Assert
            Assert.That(uspesno, Is.False);

            // "ne sme da vrati ulogovanog korisnika"
            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.KorisnickoIme, Is.Empty);
        }

        [Test]
        public void Registracija_VracaTrue_KadaUsernameNePostoji()
        {
            //Arrange
            var noviKorisnik = new Korisnik
            {
                KorisnickoIme = "marko",
                Lozinka = "123"
            };

            _korisniciRepoMock
                .Setup(r => r.PronadjiKorisnikaPoKorisnickomImenu("marko"))
                .Returns(new Korisnik { KorisnickoIme = string.Empty });

            //Act
            var rezultat = _servis.Registracija(noviKorisnik);

            //Assert
            Assert.That(rezultat, Is.True);
            _korisniciRepoMock.Verify(r => r.DodajKorisnika(noviKorisnik), Times.Once);
        }

        [Test]
        public void Registracija_VracaFalse_KadaUsernameVecPostoji()
        {
            var postojeci = new Korisnik
            {
                KorisnickoIme = "pera"
            };

            var novi = new Korisnik
            {
                KorisnickoIme = "pera",
                Lozinka = "123"
            };

            _korisniciRepoMock
                .Setup(r => r.PronadjiKorisnikaPoKorisnickomImenu("pera"))
                .Returns(postojeci);

            var rezultat = _servis.Registracija(novi);

            Assert.That(rezultat, Is.False);
            _korisniciRepoMock.Verify(
                r => r.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }
        [Test]
        public void Prijava_VracaFalse_KadaJeKorisnickoImeNull()
        {
            // Act
            var (uspesno, korisnik) = _servis.Prijava(null, "123");

            // Assert
            Assert.That(uspesno, Is.False);

            // umesto null, ocekujemo "praznog" korisnika
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            // repo nije pozvan
            _korisniciRepoMock.Verify(
                r => r.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()),
                Times.Never
            );
        }

        [Test]
        public void Prijava_VracaFalse_KadaJeLozinkaNull()
        {
            // Act
            var (uspesno, korisnik) = _servis.Prijava("pera", null);

            // Assert
            Assert.That(uspesno, Is.False);

            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _korisniciRepoMock.Verify(
                r => r.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()),
                Times.Never
            );
        }

        [Test]
        public void Prijava_VracaFalse_KadaSuParametriNull()
        {
            // Act
            var (uspesno, korisnik) = _servis.Prijava(null, null);

            // Assert
            Assert.That(uspesno, Is.False);

            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);
            Assert.That(korisnik.Lozinka, Is.Empty);

            _korisniciRepoMock.Verify(
                r => r.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()),
                Times.Never
            );
        }

        [Test]
        public void Registracija_VracaFalse_KadaJeKorisnikNull()
        {
            // Arrange

            // Act
            var rezultat = _servis.Registracija(null);

            // Assert
            Assert.That(rezultat, Is.False);

            _korisniciRepoMock.Verify(
                r => r.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()),
                Times.Never
            );

            _korisniciRepoMock.Verify(
                r => r.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }

        [Test]
        public void Registracija_VracaFalse_KadaJeKorisnickoImeNull()
        {
            // Arrange
            var korisnik = new Korisnik
            {
                KorisnickoIme = null,
                Lozinka = "123"
            };

            // Act
            var rezultat = _servis.Registracija(korisnik);

            // Assert
            Assert.That(rezultat, Is.False);

            _korisniciRepoMock.Verify(
                r => r.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }

        [Test]
        public void Registracija_VracaFalse_KadaJeLozinkaNull()
        {
            // Arrange
            var korisnik = new Korisnik
            {
                KorisnickoIme = "pera",
                Lozinka = null
            };

            // Act
            var rezultat = _servis.Registracija(korisnik);

            // Assert
            Assert.That(rezultat, Is.False);

            _korisniciRepoMock.Verify(
                r => r.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }
    }
}