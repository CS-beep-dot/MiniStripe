namespace MiniStripe.Domain
{
    public class LedgerTransaction
    {
        public int Id { get; set; }
        public TransactionType Type { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    }
}
