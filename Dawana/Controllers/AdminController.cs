using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Midonate.Models;
using System.Linq;

namespace Midonate.Controllers
{
    public class AdminController : Controller
    {
        public readonly MidonateContext midonateContext;
        public AdminController(MidonateContext midonateContext)
        {
            this.midonateContext = midonateContext;
        }

        public IActionResult Index()
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId=(int)HttpContext.Session.GetInt32("UserTypeId");
            if(userId!=0 && userTypeId == 2)
            {
                var couponDats = midonateContext.Items.Where(x=>x.Qantity>0).ToList();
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

        public IActionResult Users()
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                return View(midonateContext.User.Where(x=>x.UserTypeId==1).ToList());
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
            if (userId != 0 && userTypeId == 2)
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("UserTypeId");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            };

        }

        public IActionResult Orders()
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                var customer = midonateContext.User.ToList();
                var carts = midonateContext.Cart.Where(cart=> cart.IsActive == false).ToList();
                var sailing = midonateContext.Order.Where(x=>x.IsApproved==false && x.StatusId==1).ToList();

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

        public IActionResult AcceptOrder(int orderId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                var order=midonateContext.Order.Where(o=>o.OrderId== orderId).SingleOrDefault();
                if(order != null)
                {
                    order.StatusId = 4;//Accpted
                    order.ApprovedBy = userId;
                    order.IsApproved = true;

                    midonateContext.Update(order);
                    midonateContext.SaveChanges();
                }
                return RedirectToAction("Orders");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult RejectOrder(int orderId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                var order = midonateContext.Order.Where(o => o.OrderId == orderId).SingleOrDefault();
                if (order != null)
                {
                    order.StatusId = 3;//rejected
                    order.ApprovedBy = null;
                    order.IsApproved = false;

                    midonateContext.Update(order);
                    midonateContext.SaveChanges();
                }
                return RedirectToAction("Orders");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        

        public IActionResult Donations()
        {
            var donations = midonateContext.Donations.Where(x => x.IsApproved == false).ToList();
            var users = midonateContext.User.ToList();
            var items = midonateContext.Items.ToList();
            var itemsCategoty = midonateContext.ItemCategory.ToList();
            var innerJoin = from d in donations
                            join u in users
                            on d.Userid equals u.UserId
                            join i in items on d.ItemId equals i.ItemId
                            join ic in itemsCategoty on i.ItemcategoryId equals ic.ItemCategoryId
                            select new DonationRecord
                            {
                                Donations=d,
                                User=u,
                                items=i,
                                ItemCategory=ic
                            };
            return View(innerJoin);
        }
        public IActionResult AcceptDonations(int donationId)
        {
            var donation = midonateContext.Donations.Where(o => o.DonationId == donationId).SingleOrDefault();
            if (donation != null)
            {

                donation.IsApproved = true;
                var item = midonateContext.Items.Where(o => o.ItemId == donation.ItemId).SingleOrDefault();
                item.Qantity += donation.AddedQtn;
                midonateContext.Update(item);
                midonateContext.Update(donation);
                midonateContext.SaveChanges();
            }
            return RedirectToAction("Donations", "Admin");
        }
        public IActionResult RejectDonations(int donationId)
        {
            var donation = midonateContext.Donations.Where(o => o.DonationId == donationId).SingleOrDefault();
            if (donation != null)
            {
                midonateContext.Remove(donation);
                midonateContext.SaveChanges();
            }
            return RedirectToAction("Donations","Admin");
        }
    }

}
