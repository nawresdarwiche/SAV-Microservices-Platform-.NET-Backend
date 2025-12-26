namespace InterventionService.Models
{
    public class Intervention
    {
        public int Id { get; set; }
        public int ReclamationId { get; set; }
        public int ArticleId { get; set; }
        public DateTime Date { get; set; }
        public decimal PrixPieces { get; set; }
        public decimal MainOeuvre { get; set; }
        public decimal MontantFacture { get; set; }
    }
}
