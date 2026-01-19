using E_Commerce.Models.Customer;

namespace E_Commerce.Models.Transaction
{
    public class TransactionHistory
    {
        public int TransactionHistoryID { get; set; }

        public decimal Subtotal { get; set; }

        public decimal SST { get; set; }

        public decimal Grandtotal { get; set; }

        public DateTime TransactionDate { get; set; }
        public Customers? Customer { get; set; }

        public int? CustomerId { get; set; }

        public TransactionStatus Status { get; set; }



    }
}
public enum TransactionStatus
{
    Pending, Paid, Cancel
}
