using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.Entity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;
using System.ComponentModel.DataAnnotations;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly TsmsDBContext db;

        public HomeController(TsmsDBContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index([Bind("UserId,password")] User user)
        {
            if (string.IsNullOrEmpty(user.UserId) || string.IsNullOrEmpty(user.password))
            {
                ViewBag.Message = null;
                return View("Index", user);
            }
            else
            {
                User CurrentUser = db.Users.SingleOrDefault(d => d.UserId == user.UserId && d.password == user.password);

                if (CurrentUser != null)
                {
                    UserDetail userdetail = db.UserDetails.SingleOrDefault(c => c.UserId == CurrentUser.UserId);
                    await SignInAsync(CurrentUser, userdetail.id);
                    if (new string[] { "admin", "Admin" }.Contains(CurrentUser.level))
                    {
                        return this.RedirectToAction("Index", "Admin");

                    }
                    else
                    {
                        return this.RedirectToAction("Index", "Student");
                    }
                }
                else
                {
                    ViewBag.Message = "Invalid UserId Or Password!";
                    return View("Index", user);
                }
            }
        }

        /// <summary>
        /// Signs the user in with the authentication cookie. The claims carry what the old code kept in Session:
        /// the user id, the level (as the role) and the UserDetail id.
        /// </summary>
        private async Task SignInAsync(User currentUser, int userDetailId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, currentUser.UserId),
                new Claim(ClaimTypes.Name, currentUser.UserId),
                new Claim(ClaimTypes.Role, currentUser.level ?? string.Empty),
                new Claim(ClaimsPrincipalExtensions.UserDetailIdClaimType, userDetailId.ToString(System.Globalization.CultureInfo.InvariantCulture))
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}