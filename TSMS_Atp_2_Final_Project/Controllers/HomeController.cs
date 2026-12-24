using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly TsmsDBContext db;

        public HomeController(TsmsDBContext context)
        {
            db = context;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index([Bind("UserId,password")] User user)
        {
            if (string.IsNullOrEmpty(user.UserId) || string.IsNullOrEmpty(user.password))
            {
                ViewBag.Message = null;
                return View("Index", user);
            }

            User currentUser = db.Users.SingleOrDefault(d => d.UserId == user.UserId);

            if (currentUser != null && PasswordHasher.Verify(user.password, currentUser.password))
            {
                HttpContext.Session.SetString("Userid", currentUser.UserId);
                UserDetail userdetail = db.UserDetails.SingleOrDefault(c => c.UserId == currentUser.UserId);
                if (userdetail != null)
                {
                    HttpContext.Session.SetInt32("UserDetailid", userdetail.id);
                }
                if (new string[] { "admin", "Admin" }.Contains(currentUser.level))
                {
                    return this.RedirectToAction("Index", "Admin");
                }

                return this.RedirectToAction("Index", "Student");
            }

            ViewBag.Message = "Invalid UserId Or Password!";
            return View("Index", user);
        }
    }
}
