namespace MiniStripe.Domain
{
    public class Account
    {
        public int Id { get; set; }
        public required string OwnerName { get; set; }
        public AccountType Type { get; set; }
        public Currency Currency { get; set; }
        public decimal Balance { get; set; }
    }
}
