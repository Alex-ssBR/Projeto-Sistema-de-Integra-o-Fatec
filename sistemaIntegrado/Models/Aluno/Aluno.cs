namespace sistemaIntegrado.Models.Aluno
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty; // Valor padrão
        public string Turma { get; set; } = string.Empty; // Valor padrão
        public double Nota { get; set; }
        public string Observacao { get; set; } = string.Empty; // Valor padrão
        public string RA { get; set; } = string.Empty; // Valor padrão
        public string CPF { get; set; } = string.Empty; // <-- A principal mudança para CPF
    }
}