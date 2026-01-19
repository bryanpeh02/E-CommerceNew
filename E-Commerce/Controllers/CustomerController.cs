using System.Security.Permissions;
using System.Text.RegularExpressions;
using E_Commerce.Migrations;
using E_Commerce.Models;
using E_Commerce.Models.Customer;
using E_Commerce.Models.Selller;
using E_Commerce.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace E_Commerce.Controllers
{
    public class CustomerController : Controller
    {
        //Connect Database

        private readonly Add_DB db;
        public static string ErrorMsg { get; set; } = "";
        public static string ProfileChecked { get; set; } = "checked";
        public static string AccountChecked { get; set; } = "";

        Regex checkemail = new Regex(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}$");
        Regex checkIC = new Regex(@"([[0-9]{6})-([0-9]{2})-([0-9]{4})$");
        Regex checkphonenum = new Regex(@"^(01[023456789][2-9]\d{6,7}|01[1][2-9]\d{6,7})$");
        public CustomerController(Add_DB context)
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
			var checkadmin = db.Admins.FirstOrDefault(x => x.Username == username && x.Password == password);
			if (checkadmin != null)
			{
				HttpContext.Session.SetString("AdminId", checkadmin.AdminId.ToString());
				return RedirectToAction("DashBoard", "Admin");
			}

			var result = db.Customers.FirstOrDefault(x => x.UserName == username && x.Password == password);
            if (result == null)
            {
                ViewBag.ErrorMsg = "Wrong Username Or Password!";
                return View();
            }

            if (result.Status != CustomerStatus.Active)
            {
                ViewBag.ErrorMsg = "Your Account Has Been Block!";
                return View();
            }

            result.LoginTimeNow = DateTime.Now;

			db.SaveChanges();
			HttpContext.Session.SetString("CustomerId", result.ID.ToString());
            return RedirectToAction(nameof(HomePage));
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(string? username, string? password, string? confirmpassword)//image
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

            var checkusername = db.Customers.FirstOrDefault(x => x.UserName == username);
            if (checkusername != null)
            {
                ViewBag.ErrorMsg = "Username Had Been Used! Please Enter Another Username!";
                return View();
            }

            CustomerProfile newprofile = new CustomerProfile()
            {
                Full_Name = username,
                NRIC = "000000-00-0000",
                PhoneNumber = "0123456789",
                Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRUsTk8IfTGNSaQrU-aGGD-8rxE2pdK6Mm_53uXC10sRf9teYtYMyodpspq3CKdt7SYrVo&usqp=CAU"
            };
            db.customerProfile.Add(newprofile);
            db.SaveChanges();

            Customers newuser = new Customers()
            {
                UserName = username,
                Password = password,
                CustomerProfileId = newprofile.Id,
            };
            db.Customers.Add(newuser);
            db.SaveChanges();

            return RedirectToAction(nameof(Login));



        }
        public IActionResult Logout()
        {
            var loginuser = LoginUser().Result;
            if(loginuser != null)
            {
                return RedirectToAction(nameof(Login));
            }
            loginuser.LastLoginTime = DateTime.Now;
            db.Customers.Update(loginuser);
            db.SaveChanges();
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }


        public IActionResult HomePage()
        {
            var product = db.products.Where(x => x.Status == ProductStatus.Active).ToList();
            return View(product);
        }

        public IActionResult CartPage()
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }
            var cart = db.cart.Include(x => x.Product).Where(x => x.CustomersID == loginuser.ID).Select(x => new CartProduct
            {
                Cart = x,
                Products = x.Product,
            });

            if (cart.Count() == 0)
            {
                TempData["Error"] = "Your Cart Is Empty!";
                return RedirectToAction(nameof(HomePage));
            }

            var subtotal = cart.Where(x => x.Products.Status == ProductStatus.Active).Sum(x => x.Cart.Quantity * x.Products.AfterDiscountPrice);
            ViewBag.SubTotal = Math.Round(subtotal, 2);
            ViewBag.Tax = Math.Round(subtotal * 0.08m, 2);
            ViewBag.GrandTotal = Math.Round(subtotal * 1.08m, 2);

            return View(cart);
        }

        public IActionResult AddToCart(int? ProductId)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (ProductId == null || ProductId == 0)
            {
                return RedirectToAction(nameof(HomePage));
            }

            var product = db.products.FirstOrDefault(x => x.Id == ProductId);

            if (product.Stock <= 0)
            {
                TempData["Error"] = "Stock Limit Reach!";
                return RedirectToAction(nameof(HomePage));
            }

            //Already have this product in cart
            if (product != null)
            {
                var checking = db.cart.FirstOrDefault(x => x.ProductsID == product.Id && x.CustomersID == loginuser.ID);
                if (checking != null)
                {
                    if (checking.Quantity >= product.Stock)
                    {
                        TempData["Error"] = "Stock Limit Reach!";
                        return RedirectToAction(nameof(HomePage));
                    }   

                    checking.Quantity++;
                }
                //have't have this product in cart
                else
                {
                    Cart newcart = new Cart()
                    {
                        ProductsID = product.Id,
                        CustomersID = loginuser.ID,
                        Quantity = 1,
                    };
                    db.cart.Add(newcart);
                }

            }
            db.SaveChanges();

            return RedirectToAction(nameof(HomePage));
        }

        public IActionResult DeleteCart(int? CartId)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (CartId == null || CartId == 0)
            {
                return RedirectToAction(nameof(CartPage));
            }

            var cart = db.cart.FirstOrDefault(x => x.Id == CartId && x.CustomersID == loginuser.ID);
            if (cart != null)
            {
                db.cart.Remove(cart);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(CartPage));
        }

        public IActionResult Plus(int? CartId)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (CartId == null || CartId == 0)
            {
                return RedirectToAction(nameof(CartPage));
            }

            var cart = db.cart.Include(x => x.Product).FirstOrDefault(x => x.Id == CartId && x.CustomersID == loginuser.ID);

            if (cart != null && cart.Product.Stock > cart.Quantity)
            {
                cart.Quantity++;
                db.SaveChanges();
            }
            return RedirectToAction(nameof(CartPage));
        }

        public IActionResult Minus(int? CartId)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (CartId == null || CartId == 0)
            {
                return RedirectToAction(nameof(CartPage));
            }

            var cart = db.cart.Include(x => x.Product).FirstOrDefault(x => x.Id == CartId && x.CustomersID == loginuser.ID);

            if (cart != null && cart.Quantity > 1)
            {
                cart.Quantity--;
                db.SaveChanges();
            }
            return RedirectToAction(nameof(CartPage));
        }

        public IActionResult DeleteAllInactive()
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var inactivecart = db.cart.Include(x => x.Product).Where(x => x.Product.Status != ProductStatus.Active
            && x.CustomersID == loginuser.ID);

            if (inactivecart.Count() > 0)
            {
                db.cart.RemoveRange(inactivecart);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(CartPage));
        }

        public IActionResult DeleteAllActive()
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var activecart = db.cart.Include(x => x.Product).Where(x => x.Product.Status == ProductStatus.Active
            && x.CustomersID == loginuser.ID);

            if (activecart.Count() > 0)
            {
                db.cart.RemoveRange(activecart);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(CartPage));
        }

        public IActionResult Profile()
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var profile = db.Customers.Include(x => x.Profile).Select(x => new Customer_Profile
            {
                Customer = x,
                Profile = x.Profile,
            })
                .FirstOrDefault(x => x.Customer.ID == loginuser.ID);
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
        public IActionResult ChangePassword(Customer_Profile? account, string? ConfirmPassword, string? Email)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (checkemail.IsMatch(Email))
            {
                loginuser.Email = Email;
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

            if (!string.IsNullOrWhiteSpace(account.Customer.Password) && account.Customer.Password.Length >= 6
                && account.Customer.Password == ConfirmPassword)
            {
                loginuser.Password = account.Customer.Password;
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


            return RedirectToAction(nameof(Profile));
        }
        [HttpPost]
        public IActionResult UpdateProfile(IFormFile? file, string? Full_Name, string? NRIC, string? PhoneNumber, string? Country)
        {
            var loginuser = LoginUser().Result;
            if (loginuser == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var findprofile = db.customerProfile.FirstOrDefault(x => x.Id == loginuser.CustomerProfileId);
            if (findprofile == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (string.IsNullOrWhiteSpace(Full_Name) ||
                string.IsNullOrWhiteSpace(NRIC) ||
                string.IsNullOrWhiteSpace(PhoneNumber) ||
                string.IsNullOrWhiteSpace(Country) ||
                !checkIC.IsMatch(NRIC) ||
                !checkphonenum.IsMatch(PhoneNumber))
            {
                ErrorMsg = "Please DO NOT Empty And Enter The Correct Format!";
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
            return RedirectToAction(nameof(Profile));
        }



        //Method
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
