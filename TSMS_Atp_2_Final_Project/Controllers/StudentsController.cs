using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class StudentsController : BaseController
    {
        public StudentsController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            ViewBag.StudentAssignBatches = db.Studentassignbatches.ToList();
            var userdetails = db.UserDetails.Where(x => x.User.level == "student").Include(x => x.User);
            return View(userdetails.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            UserDetail userdetail = db.UserDetails.Find(id);

            if (userdetail == null)
            {
                return NotFound();
            }

            ViewBag.user_active = MyCustomFunctions.UserActivity();
            return View(userdetail);
        }

        public ActionResult Create()
        {
            ViewBag.user_active = MyCustomFunctions.UserActivity();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("fullname,first_name,last_name,pic_path,company_name,city,phone_number,email,zip_code,nationality,sex,religion,blood_group,dob,user_activation_date")] UserDetail userdetail, IFormFile pic_path)
        {
            ///create a student so level is student.....
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            if (ModelState.IsValid)
            {
                string error = ValidateImage(pic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    return View(userdetail);
                }

                string pic = NewImageFilename(pic_path);
                string CreateNewPath = ImageVirtualPath("student", pic);
                string userid = MyCustomFunctions.GenerateUserId();
                db.UserDetails.Add(new UserDetail {
                    UserId = userid,
                    first_name = userdetail.first_name,
                    last_name = userdetail.last_name,
                    fullname = userdetail.fullname,
                    pic_path = CreateNewPath,
                    company_name = userdetail.company_name,
                    city = userdetail.city,
                    phone_number = userdetail.phone_number,
                    email = userdetail.email,
                    zip_code = userdetail.zip_code,
                    nationality = userdetail.nationality,
                    sex = userdetail.sex,
                    religion = userdetail.religion,
                    blood_group = userdetail.blood_group,
                    dob = userdetail.dob,
                    user_activation_date = DateTime.Now,
                    user_active = userdetail.user_active,
                    User = new User()
                    {
                        UserId = userid,
                        password = PasswordHasher.Hash("student"),
                        level = "student"
                    }
                });
                try
                {
                    db.SaveChanges();
                    if (pic_path != null)
                    {
                        WriteImage(pic_path, MapImagePath("student", pic));
                    }
                }
                catch (System.Data.SqlClient.SqlException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    return View(userdetail);
                }
                catch (System.Data.Entity.Core.UpdateException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    return View(userdetail);
                }
                return RedirectToAction("Index");
            }

            ViewBag.user_active = MyCustomFunctions.UserActivity();
            return View(userdetail);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            UserDetail userdetail = db.UserDetails.Find(id);

            if (userdetail == null)
            {
                return NotFound();
            }

            ViewBag.user_active = MyCustomFunctions.UserActivity();
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password", userdetail.UserId);
            return View(userdetail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("id,Modifyedpic_path,fullname,first_name,last_name,pic_path,company_name,city,phone_number,email,zip_code,nationality,sex,religion,blood_group,dob,user_deactivation_date,user_active")] UserDetail userdetail, IFormFile Modifyedpic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            //find old userdetail//
            UserDetail olduserdetail = db.UserDetails.SingleOrDefault(m => m.id == userdetail.id);
            string oldPath = MapWebPath(olduserdetail.pic_path);

            if (Modifyedpic_path != null)
            {
                string error = ValidateImage(Modifyedpic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.user_active = MyCustomFunctions.UserActivity();
                    ViewBag.UserId = new SelectList(db.Users, "UserId", "password", userdetail.UserId);
                    return View(userdetail);
                }

                pic = NewImageFilename(Modifyedpic_path);
                string CreateNewPath = ImageVirtualPath("student", pic);

                olduserdetail.first_name = userdetail.first_name;
                olduserdetail.last_name = userdetail.last_name;
                olduserdetail.fullname = userdetail.fullname;
                olduserdetail.pic_path = CreateNewPath;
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
                olduserdetail.user_deactivation_date = userdetail.user_deactivation_date;
                olduserdetail.user_active = userdetail.user_active;
            }
            else
            {
                CopyListedProperties(olduserdetail, userdetail, new[] { "fullname", "first_name", "last_name", "pic_path", "company_name", "city", "phone_number", "email", "zip_code", "nationality", "sex", "religion", "blood_group", "dob", "user_deactivation_date", "user_active" });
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
                        WriteImage(Modifyedpic_path, MapImagePath("student", pic));
                    }
                    return RedirectToAction("Index");
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    return View(userdetail);
                }
                catch (System.Data.Entity.Core.UpdateException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    return View(userdetail);
                }
            }

            ViewBag.user_active = MyCustomFunctions.UserActivity();
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password", userdetail.UserId);
            return View(userdetail);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            UserDetail userdetail = db.UserDetails.Find(id);

            if (userdetail == null)
            {
                return NotFound();
            }

            return View(userdetail);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UserDetail userdetail = db.UserDetails.Find(id);
            db.UserDetails.Remove(userdetail);
            if (db.SaveChanges() > 0)
            {
                DeleteFile(userdetail.pic_path);
            }
            return RedirectToAction("Index");
        }
    }
}
