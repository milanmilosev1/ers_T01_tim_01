using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.ProdajaServisi;

namespace Tests.Services.ProdajaServisi
{
    [TestFixture]
    public class ProdajaServisTests
    {
        private Mock<IParfemRepozitorijum> _parfemRepoMock;
        private Mock<ILoggerServis> _loggerMock;
        private Mock<IFiskalniRacunRepozitorijum> _racunRepoMock;
        private Mock<ISkladistenjeServis> _skladistenjeMock;

        private ProdajaServis _prodajaServis;

        [SetUp]
        public void SetUp()
        {
            _parfemRepoMock = new Mock<IParfemRepozitorijum>();
            _loggerMock = new Mock<ILoggerServis>();
            _racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            _skladistenjeMock = new Mock<ISkladistenjeServis>();

            _prodajaServis = new ProdajaServis(
                _parfemRepoMock.Object,
                _loggerMock.Object,
                _racunRepoMock.Object,
                _skladistenjeMock.Object
            );
        }

        [Test]
        public void ProdajParfem_KolicinaNula_VracaRacunBezParfema()
        {
            // ARRANGE
            var parfemId = Guid.NewGuid();

            var parfem = new Parfem
            {
                Id = parfemId,
                NetoKolicina = 150
            };

            var parfemRepoMock = new Mock<IParfemRepozitorijum>();
            parfemRepoMock.Setup(p => p.PronadjiPoId(parfemId))
                          .Returns(parfem);

            var skladistenjeMock = new Mock<ISkladistenjeServis>();
            skladistenjeMock.Setup(s => s.PosaljiAmbalaze())
                            .Returns(new List<Ambalaza>());

            var racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            var loggerMock = new Mock<ILoggerServis>();

            var servis = new ProdajaServis(
                parfemRepoMock.Object,
                loggerMock.Object,
                racunRepoMock.Object,
                skladistenjeMock.Object
            );

            // ACT
            var racun = servis.ProdajParfem(
                parfemId,
                0,
                TipProdaje.MALOPRODAJA,
                NacinPlacanja.GOTOVINA
            );

            // ASSERT
            Assert.That(racun, Is.Not.Null);
            Assert.That(racun.IdParfema.Count, Is.EqualTo(0));
            Assert.That(racun.Iznos, Is.EqualTo(0));
        }


        [Test]
        public void ProdajParfem_TraziViseNegoStoImaUSkladistu_IsporucujeSamoPostojece()
        {
            // ARRANGE
            var parfemId = Guid.NewGuid();

            var parfem = new Parfem
            {
                Id = parfemId,
                NetoKolicina = 150
            };

            var ambalaza = new Ambalaza
            {
                IDParfemaLista = new List<Guid>
                {
                    parfemId,
                    parfemId 
                }
            };

            var parfemRepoMock = new Mock<IParfemRepozitorijum>();
            parfemRepoMock.Setup(p => p.PronadjiPoId(parfemId))
                          .Returns(parfem);

            var skladistenjeMock = new Mock<ISkladistenjeServis>();
            skladistenjeMock.Setup(s => s.PosaljiAmbalaze())
                            .Returns(new List<Ambalaza> { ambalaza });

            var racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            var loggerMock = new Mock<ILoggerServis>();

            var servis = new ProdajaServis(
                parfemRepoMock.Object,
                loggerMock.Object,
                racunRepoMock.Object,
                skladistenjeMock.Object
            );

            // ACT
            var racun = servis.ProdajParfem(
                parfemId,
                5, 
                TipProdaje.VELOPRODAJA,
                NacinPlacanja.UPLATA_NA_RACUN
            );

            // ASSERT
            Assert.That(racun.IdParfema.Count, Is.EqualTo(2));
            Assert.That(racun.Iznos, Is.EqualTo(2 * Konstante.CenaManjegPakovanja));
        }
    }
}

