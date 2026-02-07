using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IBiljkaRepozitorijum
    {
        bool Dodaj(Biljka biljka);
        bool Ukloni(Biljka biljka);
        bool Izmeni(Biljka izmenjenaBiljka);
        Biljka? PronadjiPoId(Guid id);
        ICollection<Biljka> PronadjiSve();
        ICollection<Biljka> PronadjiSveUbrane();
        ICollection<Biljka> PronadjiSvePosadjene();
    }
}
