namespace backend.Models
{
    public class Transfer
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int SourceAccountId { get; set; }
        public int DestinationAccountId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTimeOffset OccurredAt { get; set; }
    }
}