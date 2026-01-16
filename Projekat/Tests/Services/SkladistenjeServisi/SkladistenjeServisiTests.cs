using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.PakovanjeServisi;
using Services.SkladistenjeServisi;

namespace Tests.Services.SkladistenjeServisi
{
    [TestFixture]
    public class SkladistenjeServisTests
    {
        private Mock<IAmbalazaRepozitorijum> _ambalazaRepoMock;
        private DistributivniCentarServis _servis;
        private Mock<IPakovanjeServis> _pakovanjeServisMock;

        [SetUp]
        public void SetUp()
        {
            _ambalazaRepoMock = new Mock<IAmbalazaRepozitorijum>();
            _pakovanjeServisMock = new Mock<IPakovanjeServis>();
            _servis = new DistributivniCentarServis(_ambalazaRepoMock.Object, _pakovanjeServisMock.Object);
        }

        [Test]
        public void PosaljiAmbalaze_VracaSamoSpakovaneIzDistributivnogCentra()
        {
            // ARRANGE
            var ambalaze = new List<Ambalaza>
            {
            new Ambalaza
                {
                    IdSkladista = Konstante.IdDistributivnogCentra,
                    StatusPosiljke = StatusPosiljke.SPAKOVANA
                },
            new Ambalaza
                {
                    IdSkladista = Guid.NewGuid(), 
                    StatusPosiljke = StatusPosiljke.SPAKOVANA
                },
            new Ambalaza
                {
                    IdSkladista = Konstante.IdDistributivnogCentra,
                    StatusPosiljke = StatusPosiljke.POSLATA
                }
            };

            _ambalazaRepoMock.Setup(r => r.PronadjiSve())
                             .Returns(ambalaze);

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(4);

            // ASSERT
            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat[0].StatusPosiljke, Is.EqualTo(StatusPosiljke.POSLATA));
        }

        [Test]
        public void PosaljiAmbalaze_NePrelaziMaksimalanBrojAmbalaza()
        {
            // ARRANGE
            var ambalaze = new List<Ambalaza>();

            for (int i = 0; i < Konstante.MaxAmbalazaDistributivnogCentra + 5; i++)
            {
                ambalaze.Add(new Ambalaza
                {
                    IdSkladista = Konstante.IdDistributivnogCentra,
                    StatusPosiljke = StatusPosiljke.SPAKOVANA
                });
            }

            _ambalazaRepoMock.Setup(r => r.PronadjiSve())
                             .Returns(ambalaze);

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(Konstante.MaxAmbalazaDistributivnogCentra);

            // ASSERT
            Assert.That(rezultat.Count, Is.EqualTo(Konstante.MaxAmbalazaDistributivnogCentra));
        }

        [Test]
        public void PosaljiAmbalaze_MenjaStatusIUpozivaIzmeniZaSvakuAmbalazu()
        {
            // ARRANGE
            var ambalaza = new Ambalaza
            {
                IdSkladista = Konstante.IdDistributivnogCentra,
                StatusPosiljke = StatusPosiljke.SPAKOVANA
            };

            _ambalazaRepoMock.Setup(r => r.PronadjiSve())
                             .Returns(new List<Ambalaza> { ambalaza });

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(2);

            // ASSERT
            Assert.That(ambalaza.StatusPosiljke, Is.EqualTo(StatusPosiljke.POSLATA));

            _ambalazaRepoMock.Verify(
                r => r.Izmeni(It.IsAny<Ambalaza>()),
                Times.Once
            );
        }
    }
}


