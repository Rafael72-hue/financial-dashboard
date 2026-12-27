using backend.Enums;

namespace backend.Models
{
    public class FinancialAccount
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public string CurrencyCode { get; set; } = "BRL";
        public decimal InitialBalance { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
    }
}