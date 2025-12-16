namespace project_heelmeesters.Downstream.Models
{
    public class DeclarationRequest
    {
        public string Polisnummer { get; set; } = null!;

        public string Behandelcode { get; set; } = null!;

        public decimal Bedrag { get; set; }
    }
}