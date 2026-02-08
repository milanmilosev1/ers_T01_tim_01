using System;
using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class BiljkaTests
    {
        [Test]
        public void DefaultConstructor_PostavljaPodrazumevaneVrednosti()
        {
            // Act
            var biljka = new Biljka();

            // Assert
            Assert.That(biljka.Id, Is.EqualTo(Guid.Empty));
            Assert.That(biljka.OpstiNaziv, Is.EqualTo(string.Empty));
            Assert.That(biljka.JacinaUlja, Is.EqualTo(0));
            Assert.That(biljka.LatinskiNaziv, Is.EqualTo(string.Empty));
            Assert.That(biljka.ZemljaOriginalnogPorekla, Is.EqualTo(string.Empty));
            Assert.That(biljka.StanjeBiljke, Is.EqualTo(StanjeBiljke.UNDEFINED));
        }

        [Test]
        public void Konstruktor_PostavljaProsledjeneVrednosti()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var biljka = new Biljka(
                id,
                "Lavanda",
                2.5,
                "Lavandula angustifolia",
                "Francuska",
                StanjeBiljke.UBRANA
            );

            // Assert
            Assert.That(biljka.Id, Is.EqualTo(id));
            Assert.That(biljka.OpstiNaziv, Is.EqualTo("Lavanda"));
            Assert.That(biljka.JacinaUlja, Is.EqualTo(2.5));
            Assert.That(biljka.LatinskiNaziv, Is.EqualTo("Lavandula angustifolia"));
            Assert.That(biljka.ZemljaOriginalnogPorekla, Is.EqualTo("Francuska"));
            Assert.That(biljka.StanjeBiljke, Is.EqualTo(StanjeBiljke.UBRANA));
        }

        [Test]
        public void Header_VracaIspravanFormat()
        {
            // Act
            var header = Biljka.Header();

            // Assert
            Assert.That(header, Is.Not.Null);
            Assert.That(header, Does.Contain("Opsti Naziv"));
            Assert.That(header, Does.Contain("Latinski naziv"));
            Assert.That(header, Does.Contain("Jacina ulja"));
            Assert.That(header, Does.Contain("Zemlja originalnog porekla"));
            Assert.That(header, Does.Contain("Stanje biljke"));
        }

        [Test]
        public void ToString_VracaIspravanFormat()
        {
            // Arrange
            var biljka = new Biljka(
                Guid.NewGuid(),
                "Lavanda",
                2.5,
                "Lavandula angustifolia",
                "Francuska",
                StanjeBiljke.UBRANA
            );

            // Act
            var rezultat = biljka.ToString();

            // Assert
            Assert.That(rezultat, Does.Contain("Lavanda"));
            Assert.That(rezultat, Does.Contain("Lavandula angustifolia"));
            Assert.That(rezultat, Does.Contain("2.5"));
            Assert.That(rezultat, Does.Contain("Francuska"));
            Assert.That(rezultat, Does.Contain("UBRANA"));
        }
    }
}