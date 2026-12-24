using System;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class StudentExamController : BaseController
    {
        public StudentExamController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        [HttpGet]
        public ActionResult Index()
        {
            User currentUser = (User)ViewBag.CurrentUser;

            List<ExamAssign> assign = db.ExamAssigns.Where(p => p.StudentID == currentUser.UserId.ToString()).ToList();
            return View(assign);
        }

        [HttpGet]
        public ActionResult ExamDetail(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            ViewBag.QuestionMakerName = db.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
            return View(exam);
        }
    }
}
