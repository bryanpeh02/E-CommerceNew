using System.Text.RegularExpressions;
using E_Commerce.Migrations;
using E_Commerce.Models;
using E_Commerce.Models.Product;
using E_Commerce.Models.Selller;
using E_Commerce.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Controllers
{
	public class SellerController : Controller
	{
		private readonly Add_DB db;
		public SellerController(Add_DB context)
		{
			db = context;
		}

		Regex checkemail = new Regex(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}$");
		Regex checkIC = new Regex(@"([[0-9]{6})-([0-9]{2})-([0-9]{4})$");
		Regex checkphonenum = new Regex(@"^(\+?6?01)[02-46-9]-*[0-9]{7}$|^(\+?6?01)[1]-*[0-9]{8}$");


		public static string ErrorMsg { get; set; } = "";
		public static string ProfileChecked { get; set; } = "checked";
		public static string AccountChecked { get; set; } = "";

		public IActionResult Login()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Login(string? username, string? password)
		{
			var checkadmin = db.Admins.FirstOrDefault(x => x.Username == username && x.Password == password);
			if (checkadmin != null)
			{
				HttpContext.Session.SetString("AdminId", checkadmin.AdminId.ToString());
				return RedirectToAction("DashBoard", "Admin");
			}

			var result = db.seller.FirstOrDefault(x => x.UserName == username && x.Password == password);
			if (result == null)
			{
				ViewBag.ErrorMsg = "Wrong Username Or Password!";
				return View();
			}

			if (result.Status != SellerStatus.Active)
			{
				ViewBag.ErrorMsg = "Your Account Has Been Block!";
				return View();
			}
			result.LoginTimeNow = DateTime.Now;
			db.SaveChanges();
			HttpContext.Session.SetString("SellerID", result.Id.ToString());
			return RedirectToAction(nameof(Dashboard));
		}
		public IActionResult Logout()
		{
			var loginuser = LoginSeller().Result;

			if(loginuser != null)
			{
				return RedirectToAction(nameof(Login));
			}

			loginuser.LastLoginTime = DateTime.Now;
			db.seller.Update(loginuser);
			db.SaveChanges();
			HttpContext.Session.Clear();
			return RedirectToAction(nameof(Login));
		}
		public IActionResult Register()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Register(string? username, string? password, string? confirmpassword)
		{
			if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmpassword))
			{
				ViewBag.ErrorMsg = "Please Do Not Empty!";
				return View();
			}
			username = username.Trim();
			password = password.Trim();
			confirmpassword = confirmpassword.Trim();

			if (username.Length < 6 || password.Length < 6)
			{
				ViewBag.ErrorMsg = "Please Enter More Than 6 Characters!";
				return View();
			}
			else if (password != confirmpassword)
			{
				ViewBag.ErrorMsg = "Please Enter Same Password!";
				return View();
			}

			var checkusername = db.seller.FirstOrDefault(x => x.UserName == username);
			if (checkusername != null)
			{
				ViewBag.ErrorMsg = "Username Had Been Used! Please Enter Another Username!";
				return View();
			}

			SellerProfile newprofile = new SellerProfile()
			{
				Full_Name = username,
				NRIC = "000000-00-0000",
				PhoneNumber = "0123456789",
				Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRUsTk8IfTGNSaQrU-aGGD-8rxE2pdK6Mm_53uXC10sRf9teYtYMyodpspq3CKdt7SYrVo&usqp=CAU"
			};
			db.sellerProfile.Add(newprofile);
			db.SaveChanges();

			var profileId = db.sellerProfile.FirstOrDefault(x => x.Full_Name == username);

			Sellers newuser = new Sellers()
			{
				UserName = username,
				Password = password,
				SellerProfileID = newprofile.Id,
			};
			db.seller.Add(newuser);
			db.SaveChanges();

			return RedirectToAction(nameof(Login));
		}
		public IActionResult Dashboard()
		{
			var loginuser = LoginSeller().Result;

			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}
			return View(loginuser);
		}

		public IActionResult ProductList()
		{
			var loginuser = LoginSeller().Result;

			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var result = db.products.Where(x => x.SellersId == loginuser.Id && x.Status != ProductStatus.SellerDelete && x.Status != ProductStatus.AdminDelete).ToList();
			return View(result);
		}

		public IActionResult CreateProduct()
		{
			var loginuser = LoginSeller().Result;

			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			return View();
		}
		[HttpPost]
		public IActionResult CreateProduct(Products? newproduct, IFormFile? Image)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var checkusedname = db.products.FirstOrDefault(x => x.ProductName == newproduct.ProductName);

			if (string.IsNullOrWhiteSpace(newproduct.ProductName))
			{
				ViewBag.ErrorMsg = "Please Enter Product Name!";
				return View();
			}

			if (checkusedname != null)
			{
				ViewBag.ErrorMsg = "Product Name Already Been Used!";
				return View();
			}

			if (decimal.IsNegative(newproduct.Normal_Price))
			{
				ViewBag.ErrorMsg = "Price Cannot Be Negative!";
				return View();
			}

			if (Image != null && Image.Length > 0)//check have image file
			{
				try
				{
					//save Image to local project
					//determine the path to save the uploaded fike within the project directory
					var uploadsFoleder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Image");
					//check if the directory exists, if not, create it
					if (!Directory.Exists(uploadsFoleder))
					{
						Directory.CreateDirectory(uploadsFoleder);
					}
					var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
					var filePath = Path.Combine(uploadsFoleder, fileName);

					//save the file to the server
					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						Image.CopyTo(stream);
					}
					//save image to local Project

					newproduct.Image = fileName;
				}
				catch
				{
					ViewBag.ErrorMsg = "Upload Image Failed!";
					return View();
				}
			}

			if (newproduct.Discount > 100)
			{
				ViewBag.ErrorMsg = "Discount Cannot More Than 100%!";
				return View();
			}

			if (newproduct.Stock < 0)
			{
				ViewBag.ErrorMsg = "Stock Cannot less than 0!";
				return View();
			}

			newproduct.SellersId = loginuser.Id;
			newproduct.AfterDiscountPrice = newproduct.Normal_Price * (100 - newproduct.Discount) / 100;

			if (newproduct.AfterDiscountPrice < 0)
			{
				ViewBag.ErrorMsg = "Price After Discount Cannot Less Than MYR 0!";
				return View();
			}

			db.products.Add(newproduct);
			db.SaveChanges();
			return RedirectToAction(nameof(ProductList));

		}

		public IActionResult UpdateProduct(int? id)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var product = db.products.FirstOrDefault(x => x.Id == id
			&& x.SellersId == loginuser.Id
			&& x.Status != ProductStatus.AdminDelete
			&& x.Status != ProductStatus.SellerDelete);
			if (product == null)
			{
				return RedirectToAction(nameof(ProductList));
			}
			HttpContext.Session.SetInt32("ProductId", product.Id);
			return View(product);
		}
		[HttpPost]
		public IActionResult UpdateProduct(Products updateproduct, IFormFile? Image)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var ProductId = HttpContext.Session.GetInt32("ProductId");
			if (ProductId == 0 || ProductId == null)
			{
				return RedirectToAction(nameof(ProductList));
			}
			var product = db.products.FirstOrDefault(x => x.Id == ProductId);
			if (product == null)
			{
				return RedirectToAction(nameof(ProductList));
			}

			//checking same as create product
			if (updateproduct.Discount > 100)
			{
				ViewBag.ErrorMsg = "Discount Cannot More Than 100%!";
				return View(updateproduct);
			}

			if (updateproduct.Stock < 0)
			{
				ViewBag.ErrorMsg = "Stock Cannot less than 0!";
				return View(updateproduct);
			}

			var checkusedname = db.products.FirstOrDefault(x => x.ProductName == updateproduct.ProductName && x.Id != updateproduct.Id);

			if (checkusedname != null)
			{
				ViewBag.ErrorMsg = "Product Name Already Been Used!";
				return View(updateproduct);
			}

			else if (string.IsNullOrWhiteSpace(updateproduct.ProductName))
			{
				ViewBag.ErrorMsg = "Please Enter Product Name!";
				return View(updateproduct);
			}



			if (decimal.IsNegative(updateproduct.Normal_Price))
			{
				ViewBag.ErrorMsg = "Price Cannot Be Negative!";
				return View(updateproduct);
			}

			if (Image != null && Image.Length > 0)//check have image file
			{
				try
				{
					//save Image to local project
					//determine the path to save the uploaded fike within the project directory
					var uploadsFoleder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Image");
					//check if the directory exists, if not, create it
					if (!Directory.Exists(uploadsFoleder))
					{
						Directory.CreateDirectory(uploadsFoleder);
					}
					var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
					var filePath = Path.Combine(uploadsFoleder, fileName);

					//save the file to the server
					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						Image.CopyTo(stream);
					}
					//save image to local Project

					updateproduct.Image = fileName;
				}
				catch
				{
					ViewBag.ErrorMsg = "Upload Image Failed!";
					return View();
				}
			}

			if (Image == null)
			{
				updateproduct.Image = product.Image;
			}

			if (updateproduct.Status == null)
			{
				updateproduct.Status = product.Status;
			}

			product.ProductName = updateproduct.ProductName;
			product.Status = updateproduct.Status;
			product.Description = updateproduct.Description;
			product.Normal_Price = updateproduct.Normal_Price;
			product.Discount = updateproduct.Discount;
			product.AfterDiscountPrice = updateproduct.Normal_Price * (100 - updateproduct.Discount) / 100;
			product.Image = updateproduct.Image;
			product.Status = updateproduct.Status;
			product.Stock = updateproduct.Stock;

			db.SaveChanges();

			return RedirectToAction(nameof(ProductList));
		}

		public IActionResult ProductDetails(int? id)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var product = db.products.FirstOrDefault(x => x.Id == id);
			if (product == null)
			{
				return RedirectToAction(nameof(ProductList));
			}
			return View(product);
		}

		public IActionResult DeleteProduct(int? id)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var product = db.products.FirstOrDefault(x => x.Id == id && x.SellersId == loginuser.Id);
			if (product != null)
			{
				product.Status = ProductStatus.SellerDelete;
				db.SaveChanges();
			}
			return RedirectToAction(nameof(ProductList));
		}

		public IActionResult SellerProfile()
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var profile = db.seller.Include(x => x.Profile).Select(x => new Seller_Profile
			{
				Seller = x,
				Profile = x.Profile,
			})
				.FirstOrDefault(x => x.Seller.Id == loginuser.Id);
			if (profile == null)
			{
				return RedirectToAction(nameof(Login));
			}

			ViewBag.ProfileChecked = ProfileChecked;
			ViewBag.AccountChecked = AccountChecked;

			if (AccountChecked == "checked")
			{
				ViewBag.ErrorMsg = ErrorMsg;
				ViewBag.ProfileErrorMsg = "";
			}
			else
			{
				ViewBag.ProfileErrorMsg = ErrorMsg;
				ViewBag.ErrorMsg = "";
			}
			return View(profile);
		}
		[HttpPost]
		public IActionResult ChangePassword(Seller_Profile? account, string? ConfirmPassword, string? Email)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var userprofile = db.sellerProfile.FirstOrDefault(x => x.Id == loginuser.SellerProfileID);
			if (checkemail.IsMatch(Email))
			{
				userprofile.Email = Email;
				db.SaveChanges();
				ErrorMsg = "";
			}

			else
			{
				ErrorMsg = "Please Enter The Correct Email Format!";
				ProfileChecked = "";
				AccountChecked = "checked";
				return RedirectToAction(nameof(SellerProfile));
			}

			if (!string.IsNullOrWhiteSpace(account.Seller.Password) && account.Seller.Password.Length >= 6
				&& account.Seller.Password == ConfirmPassword)
			{
				loginuser.Password = account.Seller.Password;
				db.SaveChanges();
				ErrorMsg = "";
				ProfileChecked = "checked";
				AccountChecked = "";
			}
			else
			{
				ErrorMsg = "Please Enter Password More Than 6 Character & Same As Confirm Password!";
				ProfileChecked = "";
				AccountChecked = "checked";
			}


			return RedirectToAction(nameof(SellerProfile));
		}
		[HttpPost]
		public IActionResult UpdateProfile(IFormFile? file, string? Full_Name, string? NRIC, string? PhoneNumber, string? Country)
		{
			var loginuser = LoginSeller().Result;
			if (loginuser == null)
			{
				return RedirectToAction(nameof(Login));
			}

			var findprofile = db.sellerProfile.FirstOrDefault(x => x.Id == loginuser.SellerProfileID);
			if (findprofile == null)
			{
				return RedirectToAction(nameof(Login));
			}

			if (string.IsNullOrWhiteSpace(Full_Name) ||
				string.IsNullOrWhiteSpace(NRIC) ||
				string.IsNullOrWhiteSpace(PhoneNumber) ||
				string.IsNullOrWhiteSpace(Country)
				)
			{
				ErrorMsg = "Please DO NOT Empty!";

			}
			if (!checkIC.IsMatch(NRIC) || !checkphonenum.IsMatch(PhoneNumber))
			{
				ErrorMsg = "Please Enter The Correct Format!";
			}

			else
			{
				if (file != null && file.Length > 0)//check have image file
				{
					try
					{
						//save Image to local project
						//determine the path to save the uploaded fike within the project directory
						var uploadsFoleder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Image");
						//check if the directory exists, if not, create it
						if (!Directory.Exists(uploadsFoleder))
						{
							Directory.CreateDirectory(uploadsFoleder);
						}
						var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
						var filePath = Path.Combine(uploadsFoleder, fileName);

						//save the file to the server
						using (var stream = new FileStream(filePath, FileMode.Create))
						{
							file.CopyTo(stream);
						}
						//save image to local Project

						findprofile.Image = fileName;
					}
					catch
					{
						ErrorMsg = "Upload Image Failed!";
					}
				}
				findprofile.Full_Name = Full_Name;
				findprofile.NRIC = NRIC;
				findprofile.PhoneNumber = PhoneNumber;
				findprofile.Country = Country;
				db.SaveChanges();
				ErrorMsg = "";
			}

			ProfileChecked = "checked";
			AccountChecked = "";
			return RedirectToAction(nameof(SellerProfile));
		}


		public IActionResult CreateBrand()
		{
			return View();
		}









		public async Task<Sellers?> LoginSeller()
		{
			var SellerId = HttpContext.Session.GetString("SellerID");
			if (SellerId == null)
			{
				return null;
			}

			var result = await db.seller.FirstOrDefaultAsync(x => x.Id.ToString() == SellerId);

			return result;
		}
	}
}
