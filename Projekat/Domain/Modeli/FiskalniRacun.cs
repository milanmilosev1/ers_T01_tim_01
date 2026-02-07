using Domain.Enumeracije;
using System.Text;

namespace Domain.Modeli
{
    public class FiskalniRacun
    {
        public Guid Id { get; set; }
        public TipProdaje TipProdaje { get; set; }
        public NacinPlacanja NacinPlacanja { get; set; }
        public ICollection<Guid> IdParfema { get; set; } = [];
        public int KolicinaParfema { get; set; }
        public float Iznos { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public FiskalniRacun()
        {
            Id = Guid.Empty;
            TipProdaje = TipProdaje.UNDEFINED;
            NacinPlacanja = NacinPlacanja.UNDEFINED;
            KolicinaParfema = 0;
            Iznos = 0;
            CreatedAt = DateTime.Now;
        }

        public FiskalniRacun(Guid id, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja, ICollection<Guid> idParfema, int kolicinaParfema, float iznos, DateTime createdAt)
        {
            Id = id;
            TipProdaje = tipProdaje;
            NacinPlacanja = nacinPlacanja;
            IdParfema = idParfema;
            KolicinaParfema = kolicinaParfema;
            Iznos = iznos;
            CreatedAt = createdAt;
        }

        public override string ToString()
        {
            const int width = 67;
            var receipt = new StringBuilder();

            receipt.AppendLine(BorderTop(width));
            receipt.AppendLine(LineCentered("FISKALNI RAČUN - PARFEMI", width));
            receipt.AppendLine(BorderMiddle(width));

            receipt.AppendLine(LineLeft($"Broj računa: {Id}", width));
            receipt.AppendLine(LineLeft($"Datum: {CreatedAt:dd.MM.yyyy HH:mm:ss}", width));

            receipt.AppendLine(BorderMiddle(width));

            receipt.AppendLine(LineLeft($"Tip prodaje:    {FormatEnum(TipProdaje)}", width));
            receipt.AppendLine(LineLeft($"Način plaćanja: {FormatEnum(NacinPlacanja)}", width));

            receipt.AppendLine(BorderMiddle(width));

            receipt.AppendLine(LineRight($"Količina parfema: {KolicinaParfema}", width));
            receipt.AppendLine(BorderMiddle(width));
            receipt.AppendLine(LineRight($"UKUPAN IZNOS: {Iznos:F2} RSD", width));

            receipt.AppendLine(BorderBottom(width));
            receipt.AppendLine();
            receipt.AppendLine("        Hvala na kupovini!!!");
            receipt.AppendLine();

            return receipt.ToString();
        }


        private static string BorderTop(int width) =>
            "╔" + new string('═', width) + "╗";

        private static string BorderMiddle(int width) =>
            "╠" + new string('═', width) + "╣";

        private static string BorderBottom(int width) =>
            "╚" + new string('═', width) + "╝";

        private static string LineLeft(string text, int width) =>
            $"║ {text.PadRight(width - 1)}║";

        private static string LineRight(string text, int width) =>
            $"║ {text.PadLeft(width - 1)}║";

        private static string LineCentered(string text, int width)
        {
            int padding = (width - text.Length) / 2;
            return "║" + new string(' ', padding) + text.PadRight(width - padding) + "║";
        }

        private string FormatEnum(Enum enumValue) =>
            enumValue.ToString().Replace("_", " ");

    }
}
