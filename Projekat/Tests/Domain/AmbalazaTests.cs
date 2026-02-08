using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class AmbalazaTests
    {
        [Test]
        public void DefaultKonstruktor_PostavljaDefaultVrednosti()
        {
            // Act
            var ambalaza = new Ambalaza();

            // Assert
            Assert.That(ambalaza.Id, Is.EqualTo(Guid.Empty));
            Assert.That(ambalaza.NazivAmbalaze, Is.EqualTo(string.Empty));
            Assert.That(ambalaza.AdresaPosiljaoca, Is.EqualTo(string.Empty));
            Assert.That(ambalaza.IdSkladista, Is.EqualTo(Guid.Empty));
            Assert.That(ambalaza.StatusPosiljke, Is.EqualTo(StatusPosiljke.UNDEFINED));

            Assert.That(ambalaza.IDParfemaLista, Is.Not.Null);
            Assert.That(ambalaza.IDParfemaLista, Is.Empty);
        }

        [Test]
        public void Konstruktor_PostavljaProsledjeneVrednosti()
        {
            // Arrange
            var id = Guid.NewGuid();
            var naziv = "Kutija-1";
            var adresa = "Novi Sad, Srbija";
            var idSkladista = Guid.NewGuid();
            var status = StatusPosiljke.SPAKOVANA;

            var parfemIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };

            // Act
            var ambalaza = new Ambalaza(id, naziv, adresa, idSkladista, status, parfemIds);

            // Assert
            Assert.That(ambalaza.Id, Is.EqualTo(id));
            Assert.That(ambalaza.NazivAmbalaze, Is.EqualTo(naziv));
            Assert.That(ambalaza.AdresaPosiljaoca, Is.EqualTo(adresa));
            Assert.That(ambalaza.IdSkladista, Is.EqualTo(idSkladista));
            Assert.That(ambalaza.StatusPosiljke, Is.EqualTo(status));

            Assert.That(ambalaza.IDParfemaLista, Is.SameAs(parfemIds)); 
            Assert.That(ambalaza.IDParfemaLista.Count, Is.EqualTo(2));
        }
    }
}