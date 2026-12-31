namespace MiniStripe.Domain
{
    public class Entry
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int LedgerTransactionId { get; set; }
        public decimal Amount { get; set; }
        public Account Account { get; set; } = null!;
        public LedgerTransaction LedgerTransaction { get; set; } = null!;
    }
}
