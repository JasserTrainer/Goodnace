using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Midonate.Models;
using System.IO;
using System;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.Hosting;

namespace Midonate.Controllers
{
    public class UserController : Controller
    {
        public readonly MidonateContext midonateContext;
        public readonly IWebHostEnvironment _env;

        public UserController(MidonateContext midonateContext, IWebHostEnvironment env)
        {
            this.midonateContext = midonateContext;
            _env = env;
        }
        public IActionResult Index()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var couponDats = midonateContext.Items.Where(x => x.Qantity > 0).ToList();
                var couponCategory = midonateContext.ItemCategory.ToList();

                ViewBag.Funds = couponCategory;

                var innerJoin = from type in couponCategory
                                join coupon in couponDats
                                on type.ItemCategoryId equals coupon.ItemcategoryId

                                select new ItemCategoryDTO
                                {
                                    category = type,
                                    product = coupon,
                                };
                return View(innerJoin.Take(6));
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult About()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult ContanctUs()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult MyStore()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var couponDats = midonateContext.Items.Where(x => x.Qantity > 0).ToList();
                var couponCategory = midonateContext.ItemCategory.ToList();

                ViewBag.Funds = couponCategory;
                
                    var innerJoin = from type in couponCategory
                                    join coupon in couponDats
                                    on type.ItemCategoryId equals coupon.ItemcategoryId

                                    select new ItemCategoryDTO
                                    {
                                        category = type,
                                        product = coupon,
                                    };
                    return View(innerJoin);
                
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult SingleItem(int itemId)
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var couponDats = midonateContext.Items.Where(x=>x.ItemId==itemId).ToList();
                var couponCategory = midonateContext.ItemCategory.ToList();

                ViewBag.Funds = couponCategory;

                var innerJoin = from type in couponCategory
                                join coupon in couponDats
                                on type.ItemCategoryId equals coupon.ItemcategoryId

                                select new ItemCategoryDTO
                                {
                                    category = type,
                                    product = coupon,
                                };
                if (innerJoin.Count() > 0)
                    return View(innerJoin.ElementAt(0));
                else
                    return NotFound();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult MakeDonation()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                return View(midonateContext.ItemCategory.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        [HttpPost]
        public IActionResult MakeDonation(string barCode,int qnt,
            int categoryId,string name,string description,IFormFile image)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var item = midonateContext.Items.Where
                     (y => y.BarCode == barCode).SingleOrDefault();
                if(item == null)
                {
                    String wRootPath = _env.WebRootPath;
                    String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;

                    var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        image.CopyTo(filestream);
                    }
                    Items items = new Items();
                    items.BarCode = barCode;
                    items.Qantity = 0;
                    items.Name = name;
                    items.ItemcategoryId = categoryId;
                    items.Description = description;
                    items.Image = fileName;
                    items.PhoneNumber = midonateContext.User.Where(x => x.UserId == userId).SingleOrDefault().Phone;
                    midonateContext.Add(items);
                    Donations donations = new Donations();
                    donations.Userid = HttpContext.Session.GetInt32("UserId");
                    donations.IsApproved = false;
                    donations.Date = DateTime.Now;
                    donations.AddedQtn = qnt;
                    donations.ItemId = midonateContext.Items.OrderByDescending(x => x.ItemId).FirstOrDefault().ItemId;
                    midonateContext.Add(donations);
                    midonateContext.SaveChanges();
                }
                else
                {
                    item.Qantity += 0;
                    midonateContext.Update(item);
                    Donations donations = new Donations();
                    donations.Userid = HttpContext.Session.GetInt32("UserId");
                    donations.IsApproved = false;
                    donations.Date = DateTime.Now;
                    donations.ItemId = item.ItemId;
                    donations.AddedQtn = qnt;
                    midonateContext.Add(donations);
                    midonateContext.SaveChanges();
                }
                return RedirectToAction("Thanks", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult Thanks()
        {
            return View();
        }
        public IActionResult Cart()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = midonateContext.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var ProCus = midonateContext.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == true).ToList();
                var product = midonateContext.CartItem.Where(item => item.CarId == HttpContext.Session.GetInt32("CartId")).ToList();
                var category = midonateContext.Items.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CarId
                                join ct in category
                                on p.ItemId equals ct.ItemId

                                select new MidCartItems
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult AddToMyCart(int productId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var checkIfAlreadyPickThisItem = midonateContext.CartItem.Where(item =>
                     item.CarId == HttpContext.Session.GetInt32("CartId") && item.CartItem1 == productId).FirstOrDefault();
                
                    var product = midonateContext.Items.Where(i => i.ItemId == productId).SingleOrDefault();
                    if(product != null)
                    {
                    if (checkIfAlreadyPickThisItem == null )
                    {
                        if(product.Qantity >= 1)
                        {
                            CartItem cartItemNew = new CartItem();
                            cartItemNew.CarId = HttpContext.Session.GetInt32("CartId");
                            cartItemNew.ItemId = productId;
                            cartItemNew.Qtn = 1;
                            midonateContext.Add(cartItemNew);
                            midonateContext.SaveChanges();

                            product.Qantity -= 1;
                            midonateContext.Items.Update(product);
                            midonateContext.SaveChanges();
                        }
                       
                    }
                    else
                    {
                        if (product.Qantity >= 1)
                        {
                            checkIfAlreadyPickThisItem.Qtn = ++checkIfAlreadyPickThisItem.Qtn;
                            midonateContext.Update(checkIfAlreadyPickThisItem);
                            midonateContext.SaveChanges();
                            product.Qantity -= 1;
                            midonateContext.Items.Update(product);
                            midonateContext.SaveChanges();
                        }
                    }
                }
                    
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult RemoveFromMyCart(int productId)
        {

            var bouns = midonateContext.CartItem.Where(x => x.ItemId == productId && x.CarId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
            if (bouns != null)
            {
                if (bouns.Qtn == 1)
                {
                    midonateContext.Remove(bouns);
                    midonateContext.SaveChanges();
                }
                else
                {
                    bouns.Qtn = --bouns.Qtn;
                    midonateContext.Update(bouns);
                    midonateContext.SaveChanges();
                }

            }

            midonateContext.SaveChanges();
            return RedirectToAction("Cart", "User");
        }
        public IActionResult DeleteCartItem(int cartItemId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var bouns = midonateContext.CartItem.Where(x => x.CartItem1 == cartItemId && x.CarId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                if (bouns != null)
                {
                    //bouns.Quantity = --bouns.Quantity;
                    midonateContext.Remove(bouns);
                    midonateContext.SaveChanges();
                }

                midonateContext.SaveChanges();
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

            
        }
        public IActionResult CheckoutOrder()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            };
        }
        [HttpPost]
        public IActionResult CheckoutOrder(string title,string note)
        {
            

            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                Order order = new Order();
                order.Title = title;
                order.Notes = note;
                order.ApprovedBy = null;
                order.IsApproved = false;
                order.StatusId = 1;//pending
                order.CartId = HttpContext.Session.GetInt32("CartId");
                order.Date = System.DateTime.Now;
                var carts = midonateContext.Cart.Where(cart => cart.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                carts.IsActive = false;
                midonateContext.Update(carts);
                midonateContext.Add(order);
                midonateContext.SaveChanges();

                return RedirectToAction("Index", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult PreviousOrder()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = midonateContext.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var carts = midonateContext.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == false).ToList();
                var sailing = midonateContext.Order.ToList();

                var myRecentOrder = from c in customer
                                    join
                                    cat in carts on c.UserId equals cat.UserId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult OrderDetails(int cartId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = midonateContext.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var ProCus = midonateContext.Cart.Where(cart => cart.CartId==cartId && cart.IsActive == false).ToList();
                var product = midonateContext.CartItem.Where(item => item.CarId == cartId).ToList();
                var category = midonateContext.Items.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CarId
                                join ct in category
                                on p.ItemId equals ct.ItemId

                                select new MidCartItems
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult Logout()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("UserTypeId");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
           
        }

    }
}
