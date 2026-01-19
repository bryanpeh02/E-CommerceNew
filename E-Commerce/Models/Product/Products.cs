using E_Commerce.Models.Selller;

namespace E_Commerce.Models.Product
{
	public class Products
	{
		public int Id { get; set; }
        public string? Image { get; set; }
        public string ProductName { get; set; }
		public string? Description { get; set; }
        public decimal Normal_Price { get; set; }
        public int Discount { get; set; }
        public decimal AfterDiscountPrice { get; set; }
        public int Stock { get; set; }
        public ProductStatus Status { get; set; }
        public int? SellersId { get; set; }
        public Sellers? Sellers { get; set; }
        public Products()
        {
            Status = ProductStatus.Active;
        }

    }
}

public enum ProductStatus
{
    PendingReview,Active,Inactive,AdminDelete,SellerDelete
}