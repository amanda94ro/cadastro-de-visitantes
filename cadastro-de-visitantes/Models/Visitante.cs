namespace cadastro_de_visitantes.Models
{
    public class Visitante
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public DateTime DataVisita { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}
