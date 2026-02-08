using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class ParfemTests
    {
        [Test]
        public void DefaultKonstruktor_PostavljaPodrazumevaneVrednosti()
        {
            // Act
            var parfem = new Parfem();

            // Assert
            Assert.That(parfem.Id, Is.EqualTo(Guid.Empty));
            Assert.That(parfem.Naziv, Is.EqualTo(string.Empty));
            Assert.That(parfem.TipParfema, Is.EqualTo(TipParfema.UNDEFINED));
            Assert.That(parfem.NetoKolicina, Is.EqualTo(0));
            Assert.That(parfem.SerijskiBroj, Is.EqualTo(string.Empty));
            Assert.That(parfem.IdBiljke, Is.EqualTo(Guid.Empty));
            Assert.That(parfem.RokTrajanja, Is.EqualTo(new DateOnly()));
        }

        [Test]
        public void ToString_VracaIspravanFormat()
        {
            // Arrange
            var parfem = new Parfem
            {
                Id = Guid.NewGuid(),
                Naziv = "Lavanda",
                TipParfema = TipParfema.PARFEM,
                NetoKolicina = 150,
                SerijskiBroj = "ABC123",
                IdBiljke = Guid.NewGuid(),
                RokTrajanja = new DateOnly(2025, 12, 31)
            };

            // Act
            var rezultat = parfem.ToString();

            // Assert
            Assert.That(rezultat, Does.Contain("Lavanda"));
            Assert.That(rezultat, Does.Contain("PARFEM"));
            Assert.That(rezultat, Does.Contain("150"));
            Assert.That(rezultat, Does.Contain("ABC123"));
            Assert.That(rezultat, Does.Contain("2025"));
        }
    }
}