using E_Commerce.Models;
using E_Commerce.Models.Customer;
using E_Commerce.Models.Transaction;
using E_Commerce.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Stripe;
using Stripe.Checkout;

namespace E_Commerce.Controllers
{
	public class PaymentController : Controller
	{
		private readonly Add_DB db;
		public PaymentController(Add_DB context)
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
			var result = db.Customers.FirstOrDefault(x => x.UserName == username && x.Password == password);
			if (result == null)
			{
				ViewBag.ErrorMsg = "Wrong Username Or Password!";
				return View();
			}
			HttpContext.Session.SetString("CustomerId", result.ID.ToString());
			return RedirectToAction(nameof(PaymentCheckOut));
		}
		public IActionResult PaymentCheckOut()
		{

			string domain = "http://localhost:5223/";
			var options = new SessionCreateOptions
			{
				PaymentMethodTypes = new List<string>()
				{
					"card",
				},
				LineItems = new List<SessionLineItemOptions>(),
				Mode = "payment",
				SuccessUrl = domain + "payment/PaymentSuccessPage",
				CancelUrl = domain + "payment/PaymentErrorPage"
			};

			var id = Convert.ToInt32(HttpContext.Session.GetString("CustomerId"));
			if (id == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var cartlist = db.cart.Include(e => e.Product).Where(e => e.CustomersID == id);
			foreach (var i in cartlist)
			{
				//insert product data to stripe
				var sessionItem = new SessionLineItemOptions
				{
					PriceData = new SessionLineItemPriceDataOptions
					{
						UnitAmount = (long)i.Product.AfterDiscountPrice * 100, //if RM10 = 1000
						Currency = "myr",
						ProductData = new SessionLineItemPriceDataProductDataOptions
						{
							Name = i.Product.ProductName,
						},

					},
					Quantity = i.Quantity
				};
				options.LineItems.Add(sessionItem);
			}

			var service = new SessionService();
			Session session = service.Create(options);
			Response.Headers.Add("Location", session.Url);
			return new StatusCodeResult(303);

		}

		public IActionResult PaymentSuccessPage()
		{
			var loginuser = LoginUser().Result;
			if (loginuser == null)
			{
				return RedirectToAction("HomePage", "Customer");
			}

            var cart = db.cart.Include(x => x.Product).Where(x => x.CustomersID == loginuser.ID).Select(x => new CartProduct
			{
				Cart = x,
				Products = x.Product
			});


			var subtotal = cart.Where(x => x.Products.Status == ProductStatus.Active).Sum(x => x.Cart.Quantity * x.Products.AfterDiscountPrice);

			TransactionHistory transactionHistory = new TransactionHistory()
			{
				Subtotal = subtotal,
				SST = subtotal * 0.08m,
				Grandtotal = (subtotal + (subtotal * 0.08m)),
				TransactionDate = DateTime.UtcNow,
				CustomerId = loginuser.ID,
				Status = TransactionStatus.Paid,
			};
			db.Transaction_History.Add(transactionHistory);
			db.SaveChanges();

			var details = db.cart.Include(x => x.Product).Where(x => x.CustomersID == loginuser.ID);

			foreach (var i in details)
			{

				TransactionDetails transactionDetails = new TransactionDetails()
				{
					TransactionhistoryID = transactionHistory.TransactionHistoryID,
					ProductsID = i.Product.Id,
					Quantity = i.Quantity,
					Price = i.Product.AfterDiscountPrice,

				};

				db.Transaction_Details.Add(transactionDetails);
				var product = db.products.FirstOrDefault(x => x.Id == i.Product.Id);
				product.Stock -= i.Quantity;

			}

			db.cart.RemoveRange(details);
			db.SaveChanges();

			return View();
		}

		public IActionResult PaymentErrorPage()
		{
			return View();
		}

		public IActionResult TransactionHistory()
		{
			var loginuser = LoginUser().Result;
			if (loginuser == null)
			{
				return RedirectToAction("HomePage", "Customer");
			}

			var result = db.Transaction_History.Where(x=>x.CustomerId == loginuser.ID);
			return View(result);

		}

		public IActionResult TransactionDetails(int? ID)
		{
			var loginuser = LoginUser().Result;
			if (loginuser == null)
			{
				return RedirectToAction("HomePage", "Customer");
			}



			var result = db.Transaction_Details.Include(x=>x.Products).Where(x=>x.TransactionhistoryID == ID).ToList();
			return View(result);
		}



		public async Task<Customers?> LoginUser()
		{
			var CustomerId = HttpContext.Session.GetString("CustomerId");
			if (CustomerId == null)
			{
				return null;
			}

			var Customer = await db.Customers.FirstOrDefaultAsync(x => x.ID.ToString() == CustomerId);
			return Customer;
		}
	}



}

