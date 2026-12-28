using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }
	}
}