using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class AdminController : BaseController
    {
        public AdminController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            var userdetail = (UserDetail)ViewBag.UserDetail;

            if (userdetail == null)
            {
                return NotFound("Invalid User!");
            }

            return View(db.Vendors.ToList());
        }

        public ActionResult Anotherlink()
        {
            return this.View();
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return this.RedirectToAction("Index", "Home");
        }

        public ActionResult UserProfile()
        {
            UserDetail userdetail = (UserDetail)ViewBag.UserDetail;

            if (userdetail == null)
            {
                return BadRequest();
            }

            return View(userdetail);
        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            UserDetail userdetail = (UserDetail)ViewBag.UserDetail;

            if (userdetail == null)
            {
                return BadRequest();
            }

            User user = db.Users.FirstOrDefault(c => c.UserId == userdetail.UserId);

            if (user == null)
            {
                return BadRequest();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword([Bind("password,password0,password1")] User user, string password0, string password1)
        {
            UserDetail userdetail = (UserDetail)ViewBag.UserDetail;

            if (userdetail == null)
            {
                return BadRequest();
            }

            if (password1 != user.password)
            {
                ViewBag.Message = "New Password And Confirm Password Is Not Match!";
                return View(user);
            }

            User olduser = db.Users.FirstOrDefault(c => c.UserId == userdetail.UserId);

            if (olduser == null)
            {
                return BadRequest();
            }

            if (!PasswordHasher.Verify(password0, olduser.password))
            {
                ViewBag.Message = "Old Password Is Not Match!";
                return View(user);
            }

            olduser.password = PasswordHasher.Hash(user.password);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add([Bind("heading,pic_path,adding_date,body")] Vendor newvendor, IFormFile pic_path)
        {
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            if (ModelState.IsValid)
            {
                string error = ValidateImage(pic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    return View(newvendor);
                }

                string pic = NewImageFilename(pic_path);
                string CreateNewPath = ImageVirtualPath("vendor", pic);
                db.Vendors.Add(new Vendor
                {
                    heading = newvendor.heading,
                    pic_path = CreateNewPath,
                    adding_date = newvendor.adding_date,
                    body = newvendor.body
                });

                try
                {
                    db.SaveChanges();
                    if (pic_path != null)
                    {
                        WriteImage(pic_path, MapImagePath("vendor", pic));
                    }
                }
                catch (System.Data.SqlClient.SqlException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    return View(newvendor);
                }
                catch (System.Data.Entity.Core.UpdateException)
                {
                    ModelState.AddModelError("heading", "A Vendor With Same Name Already Available!");
                    return View(newvendor);
                }
                return RedirectToAction("Index");
            }
            return View(newvendor);
        }

        [HttpGet]
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Vendor findvendor = db.Vendors.SingleOrDefault(c => c.heading == id);

            if (findvendor == null)
            {
                return BadRequest();
            }

            return View(findvendor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Vendor vendor = db.Vendors.Find(id);
            db.Vendors.Remove(vendor);
            if (db.SaveChanges() > 0)
            {
                DeleteFile(vendor.pic_path);
            }
            return RedirectToAction("Manage");
        }

        [HttpGet]
        public ActionResult Manage()
        {
            ViewBag.CourseTable = db.Courses.ToList();
            return View(db.Vendors.ToList());
        }

        [HttpGet]
        public ActionResult EditUserProfile(int? id)
        {
            if ((id ?? 0) == 0)
            {
                return StatusCode(502);
            }

            UserDetail userdetail = db.UserDetails.SingleOrDefault(m => m.id == id);
            ViewBag.user_activeList = MyCustomFunctions.UserActivity();
            return View(userdetail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUserProfile([Bind("id,pic_path,fullname,first_name,last_name,company_name,city,phone_number,email,zip_code,nationality,sex,religion,blood_group,dob,user_active,Modifyedpic_path")] UserDetail userdetail, IFormFile Modifyedpic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };
            UserDetail olduserdetail = db.UserDetails.SingleOrDefault(m => m.id == userdetail.id);
            string oldPath = MapWebPath(olduserdetail.pic_path);

            if (Modifyedpic_path != null)
            {
                string error = ValidateImage(Modifyedpic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.user_activeList = MyCustomFunctions.UserActivity();
                    return View(userdetail);
                }

                pic = NewImageFilename(Modifyedpic_path);
                string CreateNewPath = ImageVirtualPath("admin", pic);

                olduserdetail.pic_path = CreateNewPath;
                olduserdetail.fullname = userdetail.fullname;
                olduserdetail.first_name = userdetail.first_name;
                olduserdetail.last_name = userdetail.last_name;
                olduserdetail.company_name = userdetail.company_name;
                olduserdetail.city = userdetail.city;
                olduserdetail.phone_number = userdetail.phone_number;
                olduserdetail.email = userdetail.email;
                olduserdetail.zip_code = userdetail.zip_code;
                olduserdetail.nationality = userdetail.nationality;
                olduserdetail.sex = userdetail.sex;
                olduserdetail.religion = userdetail.religion;
                olduserdetail.blood_group = userdetail.blood_group;
                olduserdetail.dob = userdetail.dob;
            }
            else
            {
                CopyListedProperties(olduserdetail, userdetail, new[] { "pic_path", "fullname", "first_name", "last_name", "company_name", "city", "phone_number", "email", "zip_code", "nationality", "sex", "religion", "blood_group", "dob" });
            }
            if (ModelState.IsValid)
            {
                try
                {
                    db.SaveChanges();
                    if (Modifyedpic_path != null)
                    {
                        if (!string.IsNullOrEmpty(oldPath) && System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                        WriteImage(Modifyedpic_path, MapImagePath("admin", pic));
                    }
                    return RedirectToAction("UserProfile");
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    ViewBag.user_activeList = MyCustomFunctions.UserActivity();
                    return View(userdetail);
                }
                catch (System.Data.Entity.Core.UpdateException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    ViewBag.user_activeList = MyCustomFunctions.UserActivity();
                    return View(userdetail);
                }
            }
            ViewBag.user_activeList = MyCustomFunctions.UserActivity();
            return View(userdetail);
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Vendor vendor = db.Vendors.Find(id);

            if (vendor == null)
            {
                return NotFound();
            }
            return View(vendor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("Modifyedpic_path,heading,pic_path,body")] Vendor newvendor, IFormFile Modifyedpic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            Vendor oldvendor = db.Vendors.SingleOrDefault(m => m.heading == newvendor.heading);
            string fullPath = MapWebPath(oldvendor.pic_path);

            if (Modifyedpic_path != null)
            {
                string error = ValidateImage(Modifyedpic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    return View(newvendor);
                }

                pic = NewImageFilename(Modifyedpic_path);

                oldvendor.pic_path = ImageVirtualPath("vendor", pic);
                oldvendor.body = newvendor.body;
            }
            else
            {
                CopyListedProperties(oldvendor, newvendor, new[] { "pic_path", "body" });
            }
            if (ModelState.IsValid)
            {
                try
                {
                    db.SaveChanges();
                    if (Modifyedpic_path != null)
                    {
                        if (!string.IsNullOrEmpty(fullPath) && System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }
                        WriteImage(Modifyedpic_path, MapImagePath("vendor", pic));
                    }
                    return RedirectToAction("Manage");
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    return View(newvendor);
                }
                catch (System.Data.Entity.Core.UpdateException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    return View(newvendor);
                }
            }
            return View(newvendor);
        }

        [HttpGet]
        public ActionResult Details(string id)
        {
            Vendor vendor = db.Vendors.SingleOrDefault(model => model.heading == id);
            return View(vendor);
        }
    }
}
