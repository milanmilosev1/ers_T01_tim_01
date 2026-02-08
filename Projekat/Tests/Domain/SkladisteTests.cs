using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class SkladisteTests
    {
        [Test]
        public void DefaultVrednosti_SuIspravne()
        {
            // Act
            var skladiste = new Skladiste();

            // Assert
            Assert.That(skladiste.Id, Is.EqualTo(Guid.Empty));
            Assert.That(skladiste.Naziv, Is.EqualTo(string.Empty));
            Assert.That(skladiste.Lokacija, Is.EqualTo(string.Empty));
            Assert.That(skladiste.MaksimalniBroj, Is.EqualTo(0));
        }

        [Test]
        public void Svojstva_MoguSeIspravnoPostaviti()
        {
            // Arrange
            var id = Guid.NewGuid();

            var skladiste = new Skladiste
            {
                Id = id,
                Naziv = "Glavno skladiste",
                Lokacija = "Beograd",
                MaksimalniBroj = 500
            };

            // Assert
            Assert.That(skladiste.Id, Is.EqualTo(id));
            Assert.That(skladiste.Naziv, Is.EqualTo("Glavno skladiste"));
            Assert.That(skladiste.Lokacija, Is.EqualTo("Beograd"));
            Assert.That(skladiste.MaksimalniBroj, Is.EqualTo(500));
        }
    }
}