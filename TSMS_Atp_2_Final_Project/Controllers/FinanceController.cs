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
    public class FinanceController : BaseController
    {
        public FinanceController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            var financeofstudents = db.Financeofstudents.Include(f => f.Batche).Include(f => f.User);
            return View(financeofstudents.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Financeofstudent financeofstudent = db.Financeofstudents.Find(id);

            if (financeofstudent == null)
            {
                return NotFound();
            }

            return View(financeofstudent);
        }

        public ActionResult Create()
        {
            ViewBag.batch_code = new SelectList(db.Batches, "batch_code", "name");
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("id,UserId,batch_code,debit,credit,balance,lastTrunsaction")] Financeofstudent financeofstudent)
        {
            if (ModelState.IsValid)
            {
                db.Financeofstudents.Add(financeofstudent);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.batch_code = new SelectList(db.Batches, "batch_code", "name", financeofstudent.batch_code);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password", financeofstudent.UserId);
            return View(financeofstudent);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Financeofstudent financeofstudent = db.Financeofstudents.Find(id);
            if (financeofstudent == null)
            {
                return NotFound();
            }
            ViewBag.batch_code = new SelectList(db.Batches, "batch_code", "name", financeofstudent.batch_code);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password", financeofstudent.UserId);
            return View(financeofstudent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("id,UserId,batch_code,debit,credit,balance,lastTrunsaction")] Financeofstudent financeofstudent)
        {
            if (ModelState.IsValid)
            {
                db.Entry(financeofstudent).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.batch_code = new SelectList(db.Batches, "batch_code", "name", financeofstudent.batch_code);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "password", financeofstudent.UserId);
            return View(financeofstudent);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Financeofstudent financeofstudent = db.Financeofstudents.Find(id);

            if (financeofstudent == null)
            {
                return NotFound();
            }

            return View(financeofstudent);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Financeofstudent financeofstudent = db.Financeofstudents.Find(id);
            db.Financeofstudents.Remove(financeofstudent);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
