using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IFiskalniRacunRepozitorijum
    {
        bool Dodaj(FiskalniRacun fiskalniRacun);
        bool Izmeni(FiskalniRacun izmenjenFiskalniRacun);
        bool Ukloni(FiskalniRacun fiskalniRacun);
        FiskalniRacun? PronadjiPoId(Guid id);
        ICollection<FiskalniRacun> PronadjiSve();
    }
}
