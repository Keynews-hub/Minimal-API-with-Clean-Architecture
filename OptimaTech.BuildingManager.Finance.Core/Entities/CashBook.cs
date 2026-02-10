namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class CashBook : EntityBase
    {
        public required Guid CashBookTypeId { get; set; }
        public required Guid CurrencyId { get; set; }
        public string? Description { get; set; }
        public required decimal OpeningBalance { get; set; }
        public required decimal Amount { get; set; }
        public required decimal ClosingBalance { get; set; }

        // Navigation property      
        public CashBookType? CashBookType { get; set; }
        public Currency? Currency { get; set; }
        public BankAccount? BankAccount { get; set; }
    }
}