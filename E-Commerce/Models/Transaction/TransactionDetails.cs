using E_Commerce.Models.Product;

namespace E_Commerce.Models.Transaction
{
	public class TransactionDetails
	{

		public int TransactionDetailsID { get; set; }
		public TransactionHistory? Transaction { get; set; }
		public int TransactionhistoryID { get; set; }
		public int? ProductsID { get; set; }
		public Products? Products { get; set; }
		public int Quantity { get; set; }
		public decimal Price { get; set; }


	}
}
