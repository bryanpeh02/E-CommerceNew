using E_Commerce.Models.Selller;

namespace E_Commerce.Models.Customer
{
	public class Customers
	{
		public int ID { get; set; }
		public string? Email { get; set; }
		public string UserName { get; set; }
		public string Password { get; set; }
		public DateTime LastLoginTime { get; set; }
		public DateTime LoginTimeNow { get; set; }
		public CustomerStatus Status { get; set; }
		public int? CustomerProfileId { get; set; }
		public CustomerProfile? Profile { get; set; }
		public Customers()
		{
			LastLoginTime = DateTime.UtcNow;
			LoginTimeNow = DateTime.UtcNow;
			Status = CustomerStatus.Active;
		}
       
    }
}
 public enum CustomerStatus
        {
            Active, Deactive
        }