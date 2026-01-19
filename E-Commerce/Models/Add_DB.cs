using E_Commerce.Models.Admins;
using E_Commerce.Models.Customer;
using E_Commerce.Models.Product;
using E_Commerce.Models.Selller;
using E_Commerce.Models.Transaction;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Models
{
    public class Add_DB : DbContext
    {
        //seller
        public DbSet<Sellers> seller { get; set; }
        public DbSet<SellerProfile> sellerProfile { get; set; }

        //customer
        public DbSet<Customers> Customers { get; set; }
        public DbSet<CustomerProfile> customerProfile { get; set; }
        public DbSet<Cart> cart { get; set; }

        //product
        public DbSet<Products> products { get; set; }

        //admin

        public DbSet<Admin> Admins { get; set; }

        //transaction

        public DbSet<TransactionHistory> Transaction_History { get; set; }
        public DbSet<TransactionDetails> Transaction_Details { get; set; }

        public Add_DB(DbContextOptions options) : base(options)
        {

        }

    }
}
