using Domain.Modeli;

namespace Domain.Servisi
{
    public interface ISkladistenjeServis
    {
        List<Ambalaza> PosaljiAmbalaze(int brojAmbalaza);
    }
}
