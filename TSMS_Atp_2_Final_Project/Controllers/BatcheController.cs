using System;
using Microsoft.AspNetCore.Hosting;
using System.Data.Entity;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class BatcheController : BaseController
    {
        public BatcheController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            ViewBag.StudentAssignBatches = db.Studentassignbatches.ToList();
            ViewBag.UserDetails = db.UserDetails.ToList();
            var batches = db.Batches.Include(b => b.Course);
            return View(batches.ToList());
        }

        [HttpPost]
        public JsonResult Getdata(string batchcode)
        {
            var studentid = (from a in db.Studentassignbatches
                             where a.batch_code == batchcode
                             select new { a.UserId });
            return Json(studentid);
        }

        [HttpPost]
        public JsonResult UserDetailsAsUserId(string UserId)
        {
            var UserDetails = db.UserDetails.SingleOrDefault(x => x.UserId == UserId);
            return Json(UserDetails);
        }

        [HttpGet]
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            ViewBag.CoursesName = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
            return View(batche);
        }

        public ActionResult Create()
        {
            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("batch_code,name,batch_starting_date,admission_last_date,room_number,faculty_name,amount,details,routine")] Batche batche)
        {
            if (ModelState.IsValid)
            {
                if (batche.admission_last_date >= batche.batch_starting_date)
                {
                    ModelState.AddModelError("admission_last_date", "Admission Last Date Cant Be Same As Batch Starting Date Or Greater Than Batch Starting Date!");
                    ViewBag.Day7 = MyCustomFunctions.Day7();
                    ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
                    ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
                    ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);
                    return View(batche);
                }
                db.Batches.Add(batche);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);

            return View(batche);
        }

        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_headingList = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_nameList = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.nameList = new SelectList(db.Courses, "name", "name", batche.name);
            return View(batche);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("batch_code,name,batch_starting_date,admission_last_date,room_number,faculty_name,amount,details,routine")] Batche batche)
        {
            if (ModelState.IsValid)
            {
                db.Entry(batche).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);
            return View(batche);
        }

        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            ViewBag.CoursesName = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
            ViewBag.vendor_headingList = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            return View(batche);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Batche batche = db.Batches.Find(id);
            db.Batches.Remove(batche);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
