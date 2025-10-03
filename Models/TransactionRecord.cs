namespace BankApi.Models
{
    public class TransactionRecord
    {
        public int Id { get; set; }
        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionType { get; set; }
        public DateTime Timestamp { get; set; }
        
        public Account? FromAccount { get; set; }
        public Account? ToAccount { get; set; }
    }
}
