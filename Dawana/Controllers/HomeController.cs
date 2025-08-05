using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Midonate.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Midonate.Controllers
{
    public class HomeController : Controller
    {
        public List<String> errorString = new List<String>();
        public readonly  MidonateContext midonateContext;
        public HomeController(MidonateContext Context)
        {
            midonateContext=Context;
        }

        public IActionResult Index()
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

        public IActionResult Login()
        {
            ViewBag.loginError = "";
            return View();
        }

        [HttpPost]
        public IActionResult Login(string c_email, string c_password)
        {
            var user = midonateContext.User.Where(x => x.Email == c_email && x.Passsword== c_password).SingleOrDefault();
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetInt32("UserTypeId", (int)user.UserTypeId);
                if(user.UserTypeId != null)
                {
                    if(user.UserTypeId == 1)
                    {
                        var cart = midonateContext.Cart
                            .Where(x => x.UserId == user.UserId && x.IsActive==true).SingleOrDefault();
                        if (cart == null)
                        {
                            Cart cart1 = new Cart();
                            cart1.IsActive = true;
                            cart1.UserId=user.UserId;

                            midonateContext.Add(cart1);
                            midonateContext.SaveChanges();
                        }
                        
                        HttpContext.Session.SetInt32("CartId", midonateContext.Cart
                            .Where(x => x.UserId == user.UserId && x.IsActive == true).SingleOrDefault().CartId);
                        return RedirectToAction("Index", "User");
                    }
                    else
                    {
                        return RedirectToAction("Index","Admin");
                    }
                }
                
            }
            ViewBag.loginError = "Invalid Username or password ";
            return View();
        }

        public IActionResult Register()
        {
            

            ViewBag.emails = "*";
            ViewBag.password1 = "*";
            ViewBag.password2 = "*";
            return View();
        }

        [HttpPost]
        public IActionResult Register(string email , string confirmEmail,string password 
            , string passwordConfirm,string firstname , string lastname, string pio,string phone)
        {
   
            int errors = 0; 
            if (!email.Equals(confirmEmail))
            {
                ViewBag.emails = "Email Dosen't match ";
                errors++;
            }
            if (!password.Equals(passwordConfirm))
            {
                ViewBag.password1 = "Password Dosen't match ";
                errors++;
            }
            
            if(errors>0)
            {
                return View();
            }
            else
            {
                User user = new User();
                user.Email = email;
                user.Passsword=password;
                user.Phone=phone;
                user.FirstName = firstname;
                user.LastName = lastname;
                user.UserTypeId = 1;
                user.Pio = pio;
                midonateContext.Add(user);
                midonateContext.SaveChanges();
                return RedirectToAction("Login");
            }
            
            
        }

        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string email,string password,string c_password)
        {
            var user = midonateContext.User.Where(x => x.Email == email).SingleOrDefault();
            if(user != null)
            {
                if (password.Equals(c_password))
                {
                    user.Passsword = password;
                    midonateContext.Update(user);
                    midonateContext.SaveChanges();
                    return RedirectToAction("Login");
                }
                return View();
            }
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult ContanctUs()
        {
            return View();
        }

        public IActionResult MyStore()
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


        public IActionResult GotItem()
        {
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult LoginDirector()
        {
            return RedirectToAction("Login");
        }
    }
}
