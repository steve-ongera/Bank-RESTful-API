namespace BankApi.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public int CustomerId { get; set; }
        public decimal Balance { get; set; }
        public string? AccountType { get; set; }
        public DateTime CreatedAt { get; set; }

        public Customer? Customer { get; set; }
    }
}
