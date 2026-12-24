using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class InstructorController : BaseController
    {
        public InstructorController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            ViewBag.BatchTable = db.Batches.ToList();
            var instructors = db.Instructors.Include(i => i.Batche).Include(i => i.Course);
            return View(instructors.ToList());
        }

        public ActionResult Details(int id = 0, string name = null)
        {
            if (id == 0 && name == null)
            {
                return BadRequest();
            }

            Instructor instructor = db.Instructors.Where(x => x.InstructorId == id || x.faculty_name.Equals(name)).SingleOrDefault();

            if (instructor == null)
            {
                return NotFound();
            }

            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View(instructor);
        }

        public ActionResult Create()
        {
            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("pic_path,first_name,last_name,faculty_name,company_name,city,phone_number,email,zip_code,nationality,sex,religion,blood_group,dob,faculty_active")] Instructor instructor, IFormFile pic_path)
        {
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            if (ModelState.IsValid)
            {
                string error = ValidateImage(pic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }

                string pic = NewImageFilename(pic_path);
                string CreateNewPath = ImageVirtualPath("instructor", pic);
                db.Instructors.Add(new Instructor
                {
                    faculty_name = instructor.first_name + " " + instructor.last_name,
                    pic_path = CreateNewPath,
                    first_name = instructor.first_name,
                    last_name = instructor.last_name,
                    company_name = instructor.company_name,
                    city = instructor.city,
                    phone_number = instructor.phone_number,
                    email = instructor.email,
                    zip_code = instructor.zip_code,
                    nationality = instructor.nationality,
                    sex = instructor.sex,
                    religion = instructor.religion,
                    blood_group = instructor.blood_group,
                    dob = instructor.dob,
                    faculty_activation_date = DateTime.Now,
                    faculty_active = instructor.faculty_active,
                });
                try
                {
                    db.SaveChanges();
                    if (pic_path != null)
                    {
                        WriteImage(pic_path, MapImagePath("instructor", pic));
                    }
                }
                catch (System.Data.SqlClient.SqlException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }
                catch (System.Data.Entity.Core.UpdateException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }
                return RedirectToAction("Index");
            }

            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View(instructor);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Instructor instructor = db.Instructors.SingleOrDefault(m => m.InstructorId == id);

            if (instructor == null)
            {
                return NotFound();
            }

            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("Modifyedpic_path,InstructorId,pic_path,first_name,last_name,faculty_name,company_name,city,phone_number,email,zip_code,nationality,sex,religion,blood_group,dob,faculty_inactivation_date,faculty_active")] Instructor instructor, IFormFile Modifyedpic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            Instructor oldinstructor = db.Instructors.SingleOrDefault(m => m.InstructorId == instructor.InstructorId);
            string oldPath = MapWebPath(oldinstructor.pic_path);

            if (Modifyedpic_path != null)
            {
                string error = ValidateImage(Modifyedpic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }

                pic = NewImageFilename(Modifyedpic_path);
                string CreateNewPath = ImageVirtualPath("instructor", pic);

                oldinstructor.faculty_name = instructor.first_name + " " + instructor.last_name;
                oldinstructor.pic_path = CreateNewPath;
                oldinstructor.first_name = instructor.first_name;
                oldinstructor.last_name = instructor.last_name;
                oldinstructor.company_name = instructor.company_name;
                oldinstructor.city = instructor.city;
                oldinstructor.phone_number = instructor.phone_number;
                oldinstructor.email = instructor.email;
                oldinstructor.zip_code = instructor.zip_code;
                oldinstructor.nationality = instructor.nationality;
                oldinstructor.sex = instructor.sex;
                oldinstructor.religion = instructor.religion;
                oldinstructor.blood_group = instructor.blood_group;
                oldinstructor.dob = instructor.dob;
                oldinstructor.faculty_inactivation_date = instructor.faculty_inactivation_date;
                oldinstructor.faculty_active = instructor.faculty_active;
            }
            else
            {
                CopyListedProperties(oldinstructor, instructor, new[] { "pic_path", "first_name", "last_name", "faculty_name", "company_name", "city", "phone_number", "email", "zip_code", "nationality", "sex", "religion", "blood_group", "dob", "faculty_inactivation_date", "faculty_active" });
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
                        WriteImage(Modifyedpic_path, MapImagePath("instructor", pic));
                    }
                    return RedirectToAction("Index");
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }
                catch (System.Data.Entity.Core.UpdateException ex)
                {
                    ModelState.AddModelError(null, ex.ToString());
                    ViewBag.faculty_active = MyCustomFunctions.UserActivity();
                    return View(instructor);
                }
            }

            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View(instructor);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Instructor instructor = db.Instructors.SingleOrDefault(m => m.InstructorId == id);

            if (instructor == null)
            {
                return NotFound();
            }

            ViewBag.faculty_active = MyCustomFunctions.UserActivity();
            return View(instructor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Instructor instructor = db.Instructors.SingleOrDefault(m => m.InstructorId == id);
            db.Instructors.Remove(instructor);
            if (db.SaveChanges() > 0)
            {
                DeleteFile(instructor.pic_path);
            }
            return RedirectToAction("Index");
        }
    }
}
