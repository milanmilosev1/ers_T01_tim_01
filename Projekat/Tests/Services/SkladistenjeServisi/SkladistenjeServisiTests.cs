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
            string tipParfema = "TEST";
            int kolicina = 4;
            int kolicinaUml = 150;

            int maxZaSlanje = Math.Min(kolicina, Konstante.MaxAmbalazaDistributivnogCentra);

            var ambalazaIspravna = new Ambalaza
            {
                IdSkladista = Konstante.IdDistributivnogCentra,
                StatusPosiljke = StatusPosiljke.SPAKOVANA
            };

            // vraca "dostupne za skladiste"
            
            _ambalazaRepoMock
                .Setup(r => r.PronadjiSveDostupneZaSkladiste(Konstante.IdDistributivnogCentra, maxZaSlanje))
                .Returns(new List<Ambalaza> { ambalazaIspravna });

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(tipParfema, kolicina, kolicinaUml);

            // ASSERT
            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat[0].StatusPosiljke, Is.EqualTo(StatusPosiljke.POSLATA));

            _ambalazaRepoMock.Verify(
                r => r.Izmeni(It.IsAny<Ambalaza>()),
                Times.Once
            );
        }

        [Test]
        public void PosaljiAmbalaze_NePrelaziMaksimalanBrojAmbalaza()
        {
            // ARRANGE
            string tipParfema = "TEST";
            int trazenaKolicina = Konstante.MaxAmbalazaDistributivnogCentra + 5; // trazi vise od max
            int kolicinaUml = 150;

            int maxZaSlanje = Konstante.MaxAmbalazaDistributivnogCentra;

            var dostupne = new List<Ambalaza>();
            for (int i = 0; i < maxZaSlanje; i++)
            {
                dostupne.Add(new Ambalaza
                {
                    IdSkladista = Konstante.IdDistributivnogCentra,
                    StatusPosiljke = StatusPosiljke.SPAKOVANA
                });
            }

            _ambalazaRepoMock
                .Setup(r => r.PronadjiSveDostupneZaSkladiste(Konstante.IdDistributivnogCentra, maxZaSlanje))
                .Returns(dostupne);

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(tipParfema, trazenaKolicina, kolicinaUml);

            // ASSERT
            Assert.That(rezultat.Count, Is.EqualTo(Konstante.MaxAmbalazaDistributivnogCentra));

            // proveri da je repo pozvan bas sa maxZaSlanje
            _ambalazaRepoMock.Verify(
                r => r.PronadjiSveDostupneZaSkladiste(Konstante.IdDistributivnogCentra, maxZaSlanje),
                Times.Once
            );
        }

        [Test]
        public void PosaljiAmbalaze_MenjaStatusIUpozivaIzmeniZaSvakuAmbalazu()
        {
            // ARRANGE
            string tipParfema = "TEST";
            int kolicina = 2;
            int kolicinaUml = 150;

            int maxZaSlanje = Math.Min(kolicina, Konstante.MaxAmbalazaDistributivnogCentra);

            var ambalaza = new Ambalaza
            {
                IdSkladista = Konstante.IdDistributivnogCentra,
                StatusPosiljke = StatusPosiljke.SPAKOVANA
            };

            _ambalazaRepoMock
                .Setup(r => r.PronadjiSveDostupneZaSkladiste(Konstante.IdDistributivnogCentra, maxZaSlanje))
                .Returns(new List<Ambalaza> { ambalaza });

            // ACT
            var rezultat = _servis.PosaljiAmbalaze(tipParfema, kolicina, kolicinaUml);

            // ASSERT
            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(ambalaza.StatusPosiljke, Is.EqualTo(StatusPosiljke.POSLATA));

            _ambalazaRepoMock.Verify(r => r.Izmeni(It.IsAny<Ambalaza>()), Times.Once);

            // pakovanje se ne sme pozvati jer je ambalaza vec postojala
            _pakovanjeServisMock.Verify(
                p => p.PosaljiAmbalazuUSkladiste(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()),
                Times.Never
            );
        }
    }
}


