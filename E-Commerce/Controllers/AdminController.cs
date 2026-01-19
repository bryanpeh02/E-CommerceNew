using E_Commerce.Models;
using E_Commerce.Models.Admins;
using E_Commerce.Models.Customer;
using E_Commerce.Models.Selller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static E_Commerce.Models.Customer.Customers;

namespace E_Commerce.Controllers
{
	public class AdminController : Controller
	{
		private readonly Add_DB db;
		public AdminController(Add_DB context)
		{
			db = context;
		}
		public IActionResult Login()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Login(string? username, string? password)
		{

			var result = db.Admins.FirstOrDefault(x => x.Username == username && x.Password == password);
			if (result == null)
			{
				ViewBag.ErrorMsg = "Wrong Username Or Password!";
				return View();
			}
			HttpContext.Session.SetString("AdminId", result.AdminId.ToString());
			return RedirectToAction(nameof(DashBoard));

		}

		public IActionResult DashBoard()
		{
			var loginuser = LoginAdmin().Result;

			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}
			return View(loginuser);

		}
		public IActionResult CustomerList()
		{

			var customer = db.Customers;

			return View(customer);

		}

		public IActionResult SellerList()
		{

			var seller = db.seller;

			return View(seller);

		}


		public IActionResult ProductList()
		{
			var product = db.products.Include(x => x.Sellers);

			return View(product);
		}


		public IActionResult ProductDeactive(int id)
		{

			var findproduct = db.products.FirstOrDefault(x => x.Id == id);
			findproduct.Status = ProductStatus.AdminDelete;
			db.SaveChanges();

			TempData["Error"] = "Product Has Been Deactive!";

			return RedirectToAction(nameof(ProductList));
		}

		public IActionResult ProductActive(int id)
		{

			var findproduct = db.products.FirstOrDefault(x => x.Id == id);
			findproduct.Status = ProductStatus.Active;
			db.SaveChanges();

			return RedirectToAction(nameof(ProductList));
		}

		public IActionResult CustomerDeactive(int id)
		{

			var findcustomer = db.Customers.FirstOrDefault(x => x.ID == id);
			findcustomer.Status = CustomerStatus.Deactive;
			db.SaveChanges();

			TempData["Error"] = "Customer Account Has Been Deactive!";

			return RedirectToAction(nameof(CustomerList));
		}

		public IActionResult CustomerActive(int id)
		{

			var findcustomer = db.Customers.FirstOrDefault(x => x.ID == id);
			findcustomer.Status = CustomerStatus.Active;
			db.SaveChanges();

			return RedirectToAction(nameof(CustomerList));
		}
		public IActionResult SellerDeactive(int id)
		{

			var findseller = db.seller.FirstOrDefault(x => x.Id == id);
			findseller.Status = SellerStatus.Inactive;
			db.SaveChanges();

			TempData["Error"] = "Seller Account Has Been Deactive!";

			return RedirectToAction(nameof(SellerList));
		}

		public IActionResult SellerActive(int id)
		{

			var findseller = db.seller.FirstOrDefault(x => x.Id == id);
			findseller.Status = SellerStatus.Active;
			db.SaveChanges();

			return RedirectToAction(nameof(SellerList));
		}


		public IActionResult GoCustomerProfile(int id)
		{

			var findId = db.Customers.FirstOrDefault(x=>x.ID  == id);

			var findcustomer = db.customerProfile.FirstOrDefault(x => x.Id == findId.CustomerProfileId);
			return View(findcustomer);
		}

		public IActionResult GoSellerProfile(int id)
		{

			var findId = db.seller.FirstOrDefault(x => x.Id == id);

			var findseller = db.sellerProfile.FirstOrDefault(x => x.Id == findId.SellerProfileID);
			return View(findseller);
		}


		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction(nameof(Login));
		}

		public async Task<Admin?> LoginAdmin()
		{
			var AdminId = HttpContext.Session.GetString("AdminId");
			if (AdminId == null)
			{
				return null;
			}

			var result = await db.Admins.FirstOrDefaultAsync(x => x.AdminId.ToString() == AdminId);

			return result;
		}
	}
}
