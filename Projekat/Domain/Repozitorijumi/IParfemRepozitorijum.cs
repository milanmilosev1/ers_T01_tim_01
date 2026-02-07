using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IParfemRepozitorijum
    {
        Parfem? PronadjiPoId(Guid id);
        ICollection<Parfem> PronadjiSve();
        bool Dodaj(Parfem parfem);
        bool Ukloni(Parfem parfem);
        bool Izmeni(Parfem izmenjenParfem);
        Parfem? PronadjiPoSerijskomBroju(string serijskiBroj);
        IList<Parfem> PronadjiPoTipu(TipParfema tip);
        Parfem? PronadjiPoNazivu(string naziv);
    }
}
