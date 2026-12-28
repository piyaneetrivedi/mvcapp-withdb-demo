using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    [Authorize]
    public class BatcheController : Controller
    {
        private readonly TsmsDBContext db;

        public BatcheController(TsmsDBContext db)
        {
            this.db = db;
        }


        public ActionResult Index()
        {
            ViewBag.studentassignbatches = db.Studentassignbatches.ToList();
            ViewBag.userdetails = db.UserDetails.ToList();
            var batches = db.Batches.Include(b => b.Course);
            return View(batches.ToList());
        }

        /// <summary>Body of the JSON request posted by ShowBatchCode() in MyCustomFile.js.</summary>
        public class BatchCodeRequest
        {
            public string batchcode { get; set; }
        }

        /// <summary>Body of the JSON request posted by addStudentToTable() in MyCustomFile.js.</summary>
        public class UserIdRequest
        {
            public string UserId { get; set; }
        }

        [HttpPost]
        public JsonResult Getdata([FromBody] BatchCodeRequest request)
        {
            string batchcode = request?.batchcode;
            var studentid = (from a in db.Studentassignbatches
                             where a.batch_code == batchcode
                             select new { a.UserId }).ToList();
            return Json(studentid);
        }

        [HttpPost]
        public JsonResult UserDetailsAsUserId([FromBody] UserIdRequest request)
        {
            string UserId = request?.UserId;
            var UserDetails = db.UserDetails.SingleOrDefault(x => x.UserId == UserId);
            return Json(UserDetails);
        }

        [HttpGet]
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return StatusCode((int)HttpStatusCode.BadRequest);
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            TempData["Courses"] = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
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
                if(batche.admission_last_date >= batche.batch_starting_date)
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
                return StatusCode((int)HttpStatusCode.BadRequest);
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
                return StatusCode((int)HttpStatusCode.BadRequest);
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            TempData["Courses"] = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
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
