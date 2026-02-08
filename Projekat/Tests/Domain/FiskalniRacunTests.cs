using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class FiskalniRacunTests
    {
        [Test]
        public void DefaultKonstruktor_PostavljaPodrazumevaneVrednosti()
        {
            // Act
            var racun = new FiskalniRacun();

            // Assert
            Assert.That(racun.Id, Is.EqualTo(Guid.Empty));
            Assert.That(racun.TipProdaje, Is.EqualTo(TipProdaje.UNDEFINED));
            Assert.That(racun.NacinPlacanja, Is.EqualTo(NacinPlacanja.UNDEFINED));
            Assert.That(racun.KolicinaParfema, Is.EqualTo(0));
            Assert.That(racun.Iznos, Is.EqualTo(0));
            Assert.That(racun.IdParfema, Is.Not.Null);
            Assert.That(racun.IdParfema.Count, Is.EqualTo(0));
        }

        [Test]
        public void Konstruktor_PostavljaProsledjeneVrednosti()
        {
            // Arrange
            var id = Guid.NewGuid();
            var listaParfema = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
            var datum = new DateTime(2025, 1, 1);

            // Act
            var racun = new FiskalniRacun(
                id,
                TipProdaje.MALOPRODAJA,
                NacinPlacanja.GOTOVINA,
                listaParfema,
                2,
                1500f,
                datum
            );

            // Assert
            Assert.That(racun.Id, Is.EqualTo(id));
            Assert.That(racun.TipProdaje, Is.EqualTo(TipProdaje.MALOPRODAJA));
            Assert.That(racun.NacinPlacanja, Is.EqualTo(NacinPlacanja.GOTOVINA));
            Assert.That(racun.IdParfema, Is.EqualTo(listaParfema));
            Assert.That(racun.KolicinaParfema, Is.EqualTo(2));
            Assert.That(racun.Iznos, Is.EqualTo(1500f));
            Assert.That(racun.CreatedAt, Is.EqualTo(datum));
        }
    }
}