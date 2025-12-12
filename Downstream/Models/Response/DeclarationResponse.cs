namespace project_heelmeesters.Downstream.Models
{
    public class DeclarationResponse
    {
        public string Polisnummer { get; set; } = null!;

        public string Behandelcode { get; set; } = null!;

        public decimal BedragIngediend { get; set; }

        public decimal BedragVergoed { get; set; }

        public string Reden { get; set; } = null!;
    }
}