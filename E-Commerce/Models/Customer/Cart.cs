using E_Commerce.Models.Product;

namespace E_Commerce.Models.Customer
{
	public class Cart
	{
		public int Id { get; set; }
		public int Quantity { get; set; }
		public bool IsSelected { get; set; }
		public int? ProductsID { get; set; }
		public Products? Product { get; set; }
		public int? CustomersID { get; set; }
		public Customers? Customer { get; set; }
		public Cart()
		{
			IsSelected = false;
		}
	}

}

