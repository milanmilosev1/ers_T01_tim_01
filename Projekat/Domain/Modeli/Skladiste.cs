namespace Domain.Modeli
{
    public class Skladiste
    {
        public Guid Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Lokacija { get; set; } = string.Empty;
        public int MaksimalniBroj { get; set; }
    }
}
