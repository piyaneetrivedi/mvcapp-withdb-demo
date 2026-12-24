using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class ExamController : BaseController
    {
        public ExamController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        public ActionResult Index()
        {
            return View();
        }
    }
}
