using E_Commerce.Models.Customer;

namespace E_Commerce.Models.Selller
{
	public class Sellers
	{
		public int Id { get; set; }
		public string UserName { get; set; }
		public string Password { get; set; }
        public DateTime LastLoginTime { get; set; }
        public DateTime LoginTimeNow { get; set; }

		public SellerStatus Status { get; set; }
        public int? SellerProfileID { get; set; }
		public SellerProfile? Profile { get; set; }
		public Sellers()
		{
			LastLoginTime = DateTime.UtcNow;
			LoginTimeNow = DateTime.UtcNow;
			Status = SellerStatus.Active;
		}

		public static implicit operator Sellers(Customers v)
		{
			throw new NotImplementedException();
		}

		
	}
}
public enum SellerStatus
		{
			Active, Inactive
		}