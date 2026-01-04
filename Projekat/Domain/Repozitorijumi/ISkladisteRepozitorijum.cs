using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface ISkladisteRepozitorijum
    {
        Skladiste? PronadjiPoId(Guid id);
        ICollection<Skladiste> PronadjiSve();
        bool Dodaj(Skladiste skladiste);
        bool Ukloni(Skladiste skladiste);
        bool Izmeni(Skladiste izmenjenoSkladiste);
    }
}
