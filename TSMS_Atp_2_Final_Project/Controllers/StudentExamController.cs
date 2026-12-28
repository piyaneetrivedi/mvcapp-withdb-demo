using System;
using System.Collections.Generic;
using System.Linq;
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
    public class StudentExamController : Controller
    {
        // GET: StudentExam
        private readonly TsmsDbContextFactory contextFactory;

        public StudentExamController(TsmsDbContextFactory contextFactory)
        {
            this.contextFactory = contextFactory;
        }
        
        [HttpGet]
        public ActionResult Index()
        {
            User CurrentUser = User.GetCurrentUser();   
           // Session["Userid"] = "13-25519-2";
            //Session["Level"] = "student";
           //   if ((string)Session["Level"] == "student")
                //{
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        List<ExamAssign> assign = context.ExamAssigns.Where(p => p.StudentID ==CurrentUser.UserId.ToString() ).ToList();
                        return View(assign);
                    }
            //   // }
            //    else
            //    {
            //        return RedirectToAction("Index", "Exam");
            //    }
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
            //}
        }

        [HttpGet]
        public ActionResult ExamDetail(int id)
        {
            // The old code only entered the exam when Session["Level"] was set, and the sign-in never set it, so this action
            // always redirected to Exam/Index. That behaviour is kept: the level claim does not open this action.
            return RedirectToAction("Index", "Exam");
        }
    }
}