using Domain.Enumeracije;
using Domain.Factory;
using Domain.Konstante;
using Domain.Modeli;
using Domain.PomocneMetode.Prodaja;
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
        private Mock<IParfemRepozitorijum> _parfemRepoMock ;    //=null!
        private Mock<ILoggerServis> _loggerMock;
        private Mock<IFiskalniRacunRepozitorijum> _racunRepoMock;
        private Mock<ISkladistenjeServis> _skladistenjeMock;
        private Mock<IIzvlacenjeParfema> _izvlacenjeParfema;
        private Mock<IProdajaValidacija> _validacijaProdaja;
        private Mock<IUkupnaCena> _ukupnaCena;
        private Mock<IFiskalniRacunFactory> _fiskalniRacunFactory;


        private ProdajaServis _prodajaServis;

        [SetUp]
        public void SetUp()
        {
            _parfemRepoMock = new Mock<IParfemRepozitorijum>();
            _loggerMock = new Mock<ILoggerServis>();
            _racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            _skladistenjeMock = new Mock<ISkladistenjeServis>();
            _izvlacenjeParfema = new Mock<IIzvlacenjeParfema>();
            _validacijaProdaja = new Mock<IProdajaValidacija>();
            _ukupnaCena = new Mock<IUkupnaCena>();
            _fiskalniRacunFactory = new Mock<IFiskalniRacunFactory>();

            _prodajaServis = new ProdajaServis(
                _parfemRepoMock.Object,
                _loggerMock.Object,
                _validacijaProdaja.Object,
                _izvlacenjeParfema.Object,
                _ukupnaCena.Object,
                _racunRepoMock.Object,
                _fiskalniRacunFactory.Object,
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
            skladistenjeMock.Setup(s => s.PosaljiAmbalaze(1))
                            .Returns(new List<Ambalaza>());

            var racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            var loggerMock = new Mock<ILoggerServis>();
            var validacija = new Mock<IProdajaValidacija>();
            validacija.Setup(v => v.ValidirajProdaju(It.IsAny<Parfem>(), It.IsAny<int>(), out It.Ref<string>.IsAny)).Returns(true);

            var izvlacenje = new Mock<IIzvlacenjeParfema>();
            izvlacenje
            .Setup(i => i.IzvuciParfeme(parfemId, It.IsAny<int>()))
            .Returns(new List<Guid> { parfemId, parfemId });



            var ukupnaCena = new Mock<IUkupnaCena>();
            ukupnaCena
            .Setup(c => c.IzracunajUkupnuCenu(It.IsAny<Parfem>(), It.IsAny<int>()))
            .Returns<Parfem, int>((p, k) => k * Konstante.CenaManjegPakovanja);


            var racunFactory = new Mock<IFiskalniRacunFactory>();
            racunFactory
            .Setup(f => f.Kreiraj(It.IsAny<List<Guid>>(), It.IsAny<int>(), It.IsAny<TipProdaje>(), It.IsAny<NacinPlacanja>()))
            .Returns((List<Guid> p, int k, TipProdaje t, NacinPlacanja n) =>
                new FiskalniRacun { IdParfema = p, KolicinaParfema = k });

            var servis = new ProdajaServis(
                parfemRepoMock.Object,
                loggerMock.Object,
                validacija.Object,
                izvlacenje.Object,
                ukupnaCena.Object,
                racunRepoMock.Object,
                racunFactory.Object,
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
                NetoKolicina = 150,
                Naziv = "",
                TipParfema = TipParfema.PARFEM,
                IdBiljke = Guid.NewGuid(),
                RokTrajanja = DateOnly.MinValue,
                SerijskiBroj = ""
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
            skladistenjeMock.Setup(s => s.PosaljiAmbalaze(99999))
                            .Returns(new List<Ambalaza> { ambalaza });

            var racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            var loggerMock = new Mock<ILoggerServis>();
            
            var validacija = new Mock<IProdajaValidacija>();
            validacija .Setup(v => v.ValidirajProdaju(
            It.IsAny<Parfem>(),
            It.IsAny<int>(),
            out It.Ref<string>.IsAny))
            .Returns(true);

            var izvlacenje = new Mock<IIzvlacenjeParfema>();
            izvlacenje
            .Setup(i => i.IzvuciParfeme(parfemId, It.IsAny<int>()))
            .Returns(new List<Guid> { parfemId, parfemId });

            var ukupnaCena = new Mock<IUkupnaCena>();
            ukupnaCena
            .Setup(c => c.IzracunajUkupnuCenu(
                It.IsAny<Parfem>(),
                It.IsAny<int>()))
            .Returns<Parfem, int>((p, k) =>
                k * Konstante.CenaManjegPakovanja);


            var racunFactory = new Mock<IFiskalniRacunFactory>();
            racunFactory
            .Setup(f => f.Kreiraj(
                It.IsAny<List<Guid>>(),
                It.IsAny<int>(),
                It.IsAny<TipProdaje>(),
                It.IsAny<NacinPlacanja>()))
            .Returns((List<Guid> p, int k, TipProdaje t, NacinPlacanja n) =>
                new FiskalniRacun
                {
                    IdParfema = p,
                    KolicinaParfema = k
                });



            var servis = new ProdajaServis(
                parfemRepoMock.Object,
                loggerMock.Object,
                validacija.Object,
                izvlacenje.Object,
                ukupnaCena.Object,
                racunRepoMock.Object,
                racunFactory.Object,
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

