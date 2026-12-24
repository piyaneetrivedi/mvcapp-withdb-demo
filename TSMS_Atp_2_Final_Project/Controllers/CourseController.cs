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
    public class CourseController : BaseController
    {
        public CourseController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            ViewBag.BatchTable = db.Batches.ToList();
            var courses = db.Courses.Include(c => c.Vendor);
            return View(courses.ToList());
        }

        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Course course = db.Courses.Find(id);

            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }

        public ActionResult Create()
        {
            ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("name,vendor_heading,code,pic_path,adding_date,details")] Course course, IFormFile pic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };

            if (ModelState.IsValid)
            {
                string error = ValidateImage(pic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }

                pic = NewImageFilename(pic_path);
                string CreateNewPath = ImageVirtualPath("course", pic);

                db.Courses.Add(new Course {
                    name = course.name,
                    vendor_heading = course.vendor_heading,
                    code = course.code,
                    pic_path = CreateNewPath,
                    adding_date = DateTime.Now,
                    details = course.details
                });
                try
                {
                    db.SaveChanges();
                    if (pic_path != null)
                    {
                        WriteImage(pic_path, MapImagePath("course", pic));
                    }
                }
                catch (System.Data.SqlClient.SqlException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }
                catch (System.Data.Entity.Core.UpdateException e)
                {
                    ModelState.AddModelError(null, e.ToString());
                    ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }
                return RedirectToAction("Index");
            }

            ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
            return View(course);
        }

        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Course course = db.Courses.Find(id);

            if (course == null)
            {
                return NotFound();
            }

            ViewBag.vendor_headingList = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("Modifyedpic_path,name,vendor_heading,code,pic_path,details")] Course course, IFormFile Modifyedpic_path)
        {
            string pic = null;
            var SupportFileType = new[] { "image/gif", "image/x-png", "image/jpeg", "image/png" };
            Course oldcourse = db.Courses.SingleOrDefault(m => m.name == course.name);
            string oldPath = MapWebPath(oldcourse.pic_path);

            if (Modifyedpic_path != null)
            {
                string error = ValidateImage(Modifyedpic_path, SupportFileType, 5);
                if (error != null)
                {
                    ModelState.AddModelError("pic_path", error);
                    ViewBag.vendor_headingList = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }

                pic = NewImageFilename(Modifyedpic_path);

                oldcourse.vendor_heading = course.vendor_heading;
                oldcourse.code = course.code;
                oldcourse.pic_path = ImageVirtualPath("course", pic);
                oldcourse.details = course.details;
            }
            else
            {
                CopyListedProperties(oldcourse, course, new[] { "name", "vendor_heading", "code", "pic_path", "details" });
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
                        WriteImage(Modifyedpic_path, MapImagePath("course", pic));
                    }
                    return RedirectToAction("Index");
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.ToString());
                    ViewBag.vendor_headingList = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }
                catch (System.Data.Entity.Core.UpdateException ex)
                {
                    ModelState.AddModelError("", ex.ToString());
                    ViewBag.vendor_headingList = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
                    return View(course);
                }
            }

            ViewBag.vendor_heading = new SelectList(db.Vendors, "heading", "heading", course.vendor_heading);
            return View(course);
        }

        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Course course = db.Courses.Find(id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Course course = db.Courses.Find(id);
            db.Courses.Remove(course);
            if (db.SaveChanges() > 0)
            {
                DeleteFile(course.pic_path);
            }
            return RedirectToAction("Index");
        }
    }
}
