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
        private Mock<IBiljkaRepozitorijum> _biljkaRepoMock;

        private ProdajaServis _prodajaServis;

        [SetUp]
        public void SetUp()
        {
            _parfemRepoMock = new Mock<IParfemRepozitorijum>();
            _loggerMock = new Mock<ILoggerServis>();
            _racunRepoMock = new Mock<IFiskalniRacunRepozitorijum>();
            _skladistenjeMock = new Mock<ISkladistenjeServis>();
            _biljkaRepoMock = new Mock<IBiljkaRepozitorijum>();

            _prodajaServis = new ProdajaServis(
                _parfemRepoMock.Object,
                _loggerMock.Object,
                _racunRepoMock.Object,
                _skladistenjeMock.Object,
                _biljkaRepoMock.Object
            );
        }

        [Test]
        public void ProdajParfem_KolicinaNula_VracaPrazanRacun_I_NeUpisujeURacunRepo()
        {
            // ARRANGE
            var parfemId = Guid.NewGuid();

            var parfem = new Parfem
            {
                Id = parfemId,
                NetoKolicina = 150,
                IdBiljke = Guid.NewGuid() // iako se ne koristi jer izlazi ranije, neka bude popunjeno
            };

            _parfemRepoMock.Setup(r => r.PronadjiPoId(parfemId)).Returns(parfem);

            // ACT
            var racun = _prodajaServis.ProdajParfem(
                parfemId,
                0,
                TipProdaje.MALOPRODAJA,
                NacinPlacanja.GOTOVINA
            );

            // ASSERT
            Assert.That(racun, Is.Not.Null);

            // servis radi "return new();" kad je kolicina <= 0
            // ocekujemo da se racun ne upisuje u bazu
            _racunRepoMock.Verify(r => r.Dodaj(It.IsAny<FiskalniRacun>()), Times.Never);

            // ocekujemo da je logovao gresku
            _loggerMock.Verify(l => l.EvidentirajDogadjaj(TipEvidencije.ERROR, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void ProdajParfem_TraziViseNegoStoJeDostupno_TrenutnoIpakRacunPraviZaTrazeno()
        {
            // ARRANGE
            var parfemId = Guid.NewGuid();
            var biljkaId = Guid.NewGuid();

            var parfem = new Parfem
            {
                Id = parfemId,
                NetoKolicina = 150,
                TipParfema = TipParfema.PARFEM,
                Naziv = "Test",
                IdBiljke = biljkaId
            };

            _parfemRepoMock.Setup(r => r.PronadjiPoId(parfemId)).Returns(parfem);

            _biljkaRepoMock.Setup(r => r.PronadjiPoId(biljkaId))
                           .Returns(new Biljka { Id = biljkaId, OpstiNaziv = "Lavanda" });

            // 2 komada dostupna u ambalazi (ali servis ne smanjuje kolicinu na 2)
            var ambalaza = new Ambalaza
            {
                IDParfemaLista = new List<Guid> { parfemId, parfemId }
            };

            _skladistenjeMock
                .Setup(s => s.PosaljiAmbalaze(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new List<Ambalaza> { ambalaza });

            _racunRepoMock.Setup(r => r.Dodaj(It.IsAny<FiskalniRacun>())).Returns(true);

            // ACT
            var racun = _prodajaServis.ProdajParfem(
                parfemId,
                5,
                TipProdaje.VELOPRODAJA,
                NacinPlacanja.UPLATA_NA_RACUN
            );

            // ASSERT 
            Assert.That(racun, Is.Not.Null);

            Assert.That(racun.IdParfema, Is.Not.Null);
            Assert.That(racun.IdParfema.Count, Is.EqualTo(1));

            // racun se pravi za trazenu kolicinu (5), ne za dostupnu (2)
            Assert.That(racun.KolicinaParfema, Is.EqualTo(5));
            Assert.That(racun.Iznos, Is.EqualTo(5 * Konstante.CenaManjegPakovanja));

            _racunRepoMock.Verify(r => r.Dodaj(It.IsAny<FiskalniRacun>()), Times.Once);
        }
    }
}