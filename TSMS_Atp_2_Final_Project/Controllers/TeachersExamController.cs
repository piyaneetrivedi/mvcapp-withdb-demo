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
    public class TeachersExamController : Controller
    {
        // GET: TeachersExam
        private readonly TsmsDbContextFactory contextFactory;

        public TeachersExamController(TsmsDbContextFactory contextFactory)
        {
            this.contextFactory = contextFactory;
        }

        /// <summary>The id of the signed-in user (old Session["Userid"]).</summary>
        private string CurrentUserId
        {
            get { return User.GetUserId(); }
        }

        /// <summary>Reads an integer from the posted form (old FormInt(key)): 0 when the key is missing.</summary>
        private int FormInt(string key)
        {
            string value = Request.Form[key].ToString();
            return Request.Form.ContainsKey(key) ? Convert.ToInt32(value) : 0;
        }


        public ActionResult Index()
        {
            User CurrentUser = User.GetCurrentUser();

            if (CurrentUser.level == "admin")
            {
                using (TsmsDBContext context = contextFactory.Create())
                {
                    string user = CurrentUser.UserId.ToString();
                    List<Exam> exam = context.Exams.Where(p => p.QuestionMaker == user).ToList();
                    return View(exam);
                }
            }
            else
            {
                return RedirectToAction("Index", "Admin");
            }
        }

        [HttpGet]
        public ActionResult CreateExam()
        {
            User CurrentUser = User.GetCurrentUser();
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    return View();
            //    }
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
        [HttpPost]
        public ActionResult CreateExam(Exam exam)
        {
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    //if (ModelState.IsValid)
                    //{
                       using (TsmsDBContext context = contextFactory.Create())
                        {
                            exam.QuestionMaker = CurrentUserId;
                            exam.TotalQues = 0;
                            context.Exams.Add(exam);
                            context.SaveChanges();
                            return RedirectToAction("ExamDetail", new { id = exam.Id });
                        }
        //            }
        //            else
        //            {
        //                return View();
        //            }
        //        }
        //        else
        //        {
        //            return RedirectToAction("Index", "Exam");
        //        }
        //    }
        //    else
        //    {
        //        return RedirectToAction("Index", "Exam");
         }
        

        [NonAction]
        public ActionResult GetCourses(string term)
        {
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        List<string> courses = context.Courses.Where(x => x.name.Contains(term)).
                            Select(y => y.name).ToList();
                        return Json(courses);
                    }

            //    }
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
        [NonAction]
        public ActionResult GetStudents(string term)
        {
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        List<string> students = context.Users.Where(x => x.UserId.StartsWith(term)).
                            Select(y => y.UserId).ToList();
                        return Json(students);
                    }

            //    }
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
        public ActionResult EditExam(int id)
        {
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(p => p.Id == id);
                        return View(exam);
                    }
            //    }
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
        [HttpPost]
        public ActionResult EditExam(Exam exam)
        {
            //if (Session["Userid"] != null && Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        context.Exams.Attach(exam);
                        var entry = context.Entry(exam);
                        entry.Property(e => e.Course).IsModified = true;
                        entry.Property(e => e.Date).IsModified = true;
                        entry.Property(e => e.ExamState).IsModified = true;
                        entry.Property(e => e.FinishTime).IsModified = true;
                        entry.Property(e => e.MarkPerQues).IsModified = true;
                        entry.Property(e => e.Name).IsModified = true;
                        entry.Property(e => e.StartTime).IsModified = true;
                        entry.Property(e => e.Type).IsModified = true;
                        context.SaveChanges();
                        return RedirectToAction("ExamDetail", new { id = exam.Id });
                    }
            //    }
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
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        ViewBag.QuestionMakerName = context.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
                        return View(exam);
                    }
            //    }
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
        public ActionResult DeleteExam(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        ViewBag.QuestionMakerName = context.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
                        return View(exam);
                    }
               // }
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

        [HttpPost]
        [ActionName("DeleteExam")]
        public ActionResult DeleteExamPost(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        context.Exams.Attach(exam);
                        context.Exams.Remove(exam);
                        context.SaveChanges();
                        return RedirectToAction("Index");
                    }
            //    }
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
        //Create Question
        [HttpGet]
        public ActionResult CreateQuestion(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        //if (exam.QuestionMaker == CurrentUserId)
                        //{

                            ViewBag.ExamId = id;
                            ViewBag.Total = Convert.ToInt32(exam.TotalQues);
                            ViewBag.Mark = Convert.ToString(exam.MarkPerQues);
                            List<Question> questions = context.Questions.Where(p => p.ExamID == id).ToList();
                            return View(questions);
                        //}
                        //else
                        //{
                        //    return RedirectToAction("Index", "Exam");
                        //}
                    }

            //    }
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
        public ActionResult AddQuestion(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                       // if (exam.QuestionMaker == CurrentUserId)
                       // {
                            ViewBag.ExamId = id;
                            ViewBag.Total = exam.TotalQues + 1;
                            ViewBag.Mark = Convert.ToString(exam.MarkPerQues);
                            return View();
                        //}
                        //else
                        //{
                        //    return RedirectToAction("Index", "Exam");
                        //}
                    }

               // }
               // else
            //    {
            //        return RedirectToAction("Index", "Exam");
            //    }
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
            //}

        }

        [HttpPost]
        public ActionResult AddQuestion(Question question)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == question.ExamID);
                        exam.TotalQues = (int)exam.TotalQues+1;
                        question.QuestionNumber = exam.TotalQues;
                        context.Exams.Attach(exam);
                        var entry = context.Entry(exam);
                        entry.Property(e => e.TotalQues).IsModified = true;
                        context.SaveChanges();
                       
                        context.Questions.Add(question);
                        context.SaveChanges();

                       
                        return RedirectToAction("CreateQuestion", new { id = question.ExamID });
                    }
            //    }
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
        public ActionResult EditQuestion(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Question ques = context.Questions.SingleOrDefault(p => p.Id == id);
                        return View(ques);
                    }
            //    }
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

        [HttpPost]
        public ActionResult EditQuestion(Question ques)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        context.Questions.Attach(ques);
                        var entry = context.Entry(ques);
                        entry.Property(e => e.QuestionTitle).IsModified = true;
                        entry.Property(e => e.Option1).IsModified = true;
                        entry.Property(e => e.Option2).IsModified = true;
                        entry.Property(e => e.Option3).IsModified = true;
                        entry.Property(e => e.Option4).IsModified = true;
                        entry.Property(e => e.Option5).IsModified = true;
                        entry.Property(e => e.CorrectAns).IsModified = true;
                        context.SaveChanges();
                        return RedirectToAction("CreateQuestion", new { id = ques.ExamID });
                    }
            //    }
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
        public ActionResult DeleteQuestion(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        Question ques = context.Questions.SingleOrDefault(p => p.ExamID == id && p.QuestionNumber == exam.TotalQues);
                        return View(ques);
                    }
            //    }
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
        [HttpPost]
        [ActionName("DeleteQuestion")]
        public ActionResult DeleteQuestionPost(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        Question ques = context.Questions.SingleOrDefault(p => p.Id == id);
                        context.Questions.Remove(ques);
                        context.SaveChanges();
                        Exam exam = context.Exams.SingleOrDefault(p => p.Id == ques.ExamID);
                        exam.TotalQues = exam.TotalQues - 1;
                        context.Exams.Attach(exam);
                        var entry = context.Entry(exam);
                        entry.Property(e => e.TotalQues).IsModified = true;
                        context.SaveChanges();
                        return RedirectToAction("CreateQuestion", new { id = ques.ExamID });
                    }
            //    }
            //    else
            //    {
            //        return RedirectToAction("Index", "Exam");
            //    }
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
           // }
        }
        //Show Question
        [HttpGet]
        public ActionResult ShowQuestion(int id)
        {
            User CurrentUser = User.GetCurrentUser();
            //if (Session["Userid"] != null)
            //{
                using (TsmsDBContext context = contextFactory.Create())
                {
                    Exam exam = context.Exams.SingleOrDefault(p => p.Id == id);
                    if (CurrentUser.level == "admin")
                    {

                        Answer ans = context.Answers.SingleOrDefault(p => p.ExamId == id && p.StudentId == CurrentUser.UserId);
                        if (ans == null)
                        {
                            ViewBag.ExamId = id;

                            ViewBag.Total = exam.TotalQues;
                            var src = DateTime.Now;
                            string hour = src.Hour.ToString();
                            string min = src.Minute.ToString();
                            string end = exam.FinishTime;
                            char[] d = { ' ', ':' };
                            string[] words = end.Split(d, System.StringSplitOptions.RemoveEmptyEntries);
                            string endHour = words[0];
                            string endMin = words[1];
                            ViewBag.duration = ((Convert.ToInt32(endHour) * 60 + Convert.ToInt32(endMin)) - (Convert.ToInt32(hour) * 60 + Convert.ToInt32(min))) * 60 * 1000;
                            ViewBag.CountDown = exam.Date + " " + end + ":00";
                            List<Question> questions = context.Questions.Where(p => p.ExamID == id).ToList();
                            return View(questions);
                        }
                        else
                        {
                            List<Answer> answers = context.Answers.Where(p => p.ExamId == id && p.StudentId == CurrentUserId).ToList();
                            foreach (Answer ansob in answers)
                            {
                                context.Answers.Attach(ansob);
                                context.Answers.Remove(ansob);
                                context.SaveChanges();
                            }
                            ViewBag.ExamId = id;

                            ViewBag.Total = exam.TotalQues;
                            var src = DateTime.Now;
                            string hour = src.Hour.ToString();
                            string min = src.Minute.ToString();
                            string end = exam.FinishTime;
                            char[] d = { ' ', ':' };
                            string[] words = end.Split(d, System.StringSplitOptions.RemoveEmptyEntries);
                            string endHour = words[0];
                            string endMin = words[1];
                            ViewBag.duration = ((Convert.ToInt32(endHour) * 60 + Convert.ToInt32(endMin)) - (Convert.ToInt32(hour) * 60 + Convert.ToInt32(min))) * 60 * 1000;
                            ViewBag.CountDown = exam.Date + " " + end + ":00";
                            List<Question> questions = context.Questions.Where(p => p.ExamID == id).ToList();
                            return View(questions);
                        }
                    }
                    else
                    {
                        if (exam.ExamState == "open")
                        {
                            ExamAssign assign = context.ExamAssigns.SingleOrDefault(p => p.StudentID == CurrentUserId && p.Id == id);
                            if (assign != null)
                            {
                                Answer ans = context.Answers.SingleOrDefault(p => p.ExamId == id && p.StudentId == CurrentUserId);
                                if (ans == null)
                                {
                                    ViewBag.ExamId = id;

                                    ViewBag.Total = exam.TotalQues;
                                    var src = DateTime.Now;
                                    string hour = src.Hour.ToString();
                                    string min = src.Minute.ToString();
                                    string end = exam.FinishTime;
                                    char[] d = { ' ', ':' };
                                    string[] words = end.Split(d, System.StringSplitOptions.RemoveEmptyEntries);
                                    string endHour = words[0];
                                    string endMin = words[1];
                                    ViewBag.duration = ((Convert.ToInt32(endHour) * 60 + Convert.ToInt32(endMin)) - (Convert.ToInt32(hour) * 60 + Convert.ToInt32(min))) * 60 * 1000;
                                    ViewBag.CountDown = exam.Date + " " + end + ":00";
                                    List<Question> questions = context.Questions.Where(p => p.ExamID == id).ToList();
                                    return View(questions);
                                }
                                else
                                {
                                    return RedirectToAction("Index", "Exam");
                                }
                            }
                            else
                            {
                                return RedirectToAction("Index", "Exam");
                            }
                        }
                        else
                        {
                            return RedirectToAction("Index", "Exam");
                        }
                    }
                }
           // }
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
            //}
        }
        [HttpPost]
        public ActionResult ShowQuestion(IFormCollection form)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
               using (TsmsDBContext context = contextFactory.Create())
                {

                    int examId = FormInt("hidden");
                    Exam exam = context.Exams.SingleOrDefault(p => p.Id == examId);
                    for (int i = 1; i <= exam.TotalQues; i++)
                    {

                        Answer ans = new Answer();
                        ans.StudentId = CurrentUserId;
                        ans.StuAns = FormInt(i.ToString());
                        ans.ExamId = examId;
                        ans.QuestionId = FormInt("QuesId" + i.ToString());
                        Question ques = context.Questions.SingleOrDefault(p => p.Id == ans.QuestionId);
                        if (ans.StuAns == ques.CorrectAns)
                        {
                            ans.Result = true;
                        }
                        else
                        {
                            ans.Result = false;
                        }

                        context.Answers.Add(ans);
                        context.SaveChanges();
                    }
                    List<Answer> answers = context.Answers.Where(p => p.ExamId == examId && p.StudentId == CurrentUserId).ToList();
                    float achived = 0;
                    foreach (Answer answer in answers)
                    {
                        if (answer.Result == true)
                        {
                            achived++;
                        }
                    }
                    Exam examOb = context.Exams.SingleOrDefault(p => p.Id == examId);
                    float Marks = achived * examOb.MarkPerQues;
                    ExamAssign assign = context.ExamAssigns.SingleOrDefault(p => p.ExamID == examId && p.StudentID == CurrentUserId);
                    assign.gotMark = Marks.ToString();
                    context.ExamAssigns.Attach(assign);
                    var entry = context.Entry(assign);
                    entry.Property(e => e.gotMark).IsModified = true;
                    context.SaveChanges();
                    float totalmarks = examOb.TotalQues * examOb.MarkPerQues;
                    return RedirectToAction("ShowResult", new { id = examId, total = totalmarks, achieved = Marks });
                }
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
            //}
        }

        [HttpGet]
        public ActionResult ShowResult(int id, float total, float achieved)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        ViewBag.ExamId = id;
                        ViewBag.TotalMarks = total;
                        ViewBag.achieved = achieved;
                        return View();
                    }
               // }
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



        //Assign Student
        [HttpGet]
        public ActionResult AssaignStudent(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {

                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        ViewBag.ExamId = id;
                        List<ExamAssign> assaign = context.ExamAssigns.Where(p => p.ExamID == id).ToList();
                        return View(assaign);
                    }
            //    }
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
        [HttpPost]
        public ActionResult AssaignStudent(IFormCollection form)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {

                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        string stuName = Request.Form["stuName"];
                        int formExamId = FormInt("ExamId");
                        List<ExamAssign> all = context.ExamAssigns.Where(p => p.StudentID == stuName && p.ExamID == formExamId).ToList();
                        if (all == null)
                        {
                            ViewBag.ExamId = formExamId;
                            ExamAssign assign = new ExamAssign();
                            assign.ExamID = formExamId;
                            assign.StudentID = stuName;
                            context.ExamAssigns.Add(assign);
                            context.SaveChanges();
                            List<ExamAssign> assaign = context.ExamAssigns.Where(p => p.ExamID == formExamId).ToList();
                            return View(assaign);
                        }
                        else
                        {
                            ViewBag.ExamId = formExamId;
                            List<ExamAssign> assaign = context.ExamAssigns.Where(p => p.ExamID == formExamId).ToList();
                            return View(assaign);
                        }
                    }
            //    }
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
        public ActionResult AssaignCourse(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {

                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        ViewBag.ExamId = id;
                        List<ExamAssign> assaign = context.ExamAssigns.Where(p => p.ExamID == id).ToList();
                        return View(assaign);
                    }
            //    }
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
        [HttpPost]
        public ActionResult AssaignCourse(IFormCollection form)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {

                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        string crsName = Request.Form["crsName"];
                        int formExamId = FormInt("ExamId");

                        List<Studentassignbatche> stu = context.Studentassignbatches.Where(p => p.name == crsName).ToList();
                        foreach (Studentassignbatche st in stu)
                        {
                            string stuId = st.UserId;
                            List<ExamAssign> all = context.ExamAssigns.Where(p => p.StudentID == stuId && p.ExamID == formExamId).ToList();
                            if (all == null)
                            {
                                ViewBag.ExamId = formExamId;
                                ExamAssign assign = new ExamAssign();
                                assign.ExamID = formExamId;
                                assign.StudentID = st.UserId;
                                context.ExamAssigns.Add(assign);
                                context.SaveChanges();
                            }
                        }
                        ViewBag.ExamId = formExamId;
                        List<ExamAssign> assaign = context.ExamAssigns.Where(p => p.ExamID == formExamId).ToList();
                        return View(assaign);
                    }
            //    }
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
        public ActionResult DeleteAssignStudent(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        ExamAssign assign = context.ExamAssigns.SingleOrDefault(p => p.Id == id);
                        return View(assign);
                    }
            //    }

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
        [HttpPost]
        [ActionName("DeleteAssignStudent")]
        public ActionResult DeleteAssignStudentPost(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        ExamAssign assign = context.ExamAssigns.SingleOrDefault(p => p.Id == id);
                        int examid = assign.ExamID;
                        context.ExamAssigns.Remove(assign);
                        context.SaveChanges();
                        return RedirectToAction("AssaignCourse", new { id = examid });
                    }
            //    }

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
        public ActionResult ExamResult(int id)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    using (TsmsDBContext context = contextFactory.Create())
                    {
                        List<ExamAssign> exam = context.ExamAssigns.Where(EId => EId.ExamID == id).ToList();
                        return View(exam);
                    }
            //    }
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
        public ActionResult StudentResult()
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    return View();

            //    }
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
        [HttpPost]
        public ActionResult StudentResult(string a)
        {
            //if (CurrentUserId != null && (string)Session["Level"] != null)
            //{
            //    if ((string)Session["Level"] == "admin")
            //    {
                    if (a != null)
                    {
                        using (TsmsDBContext context = contextFactory.Create())
                        {
                            ViewBag.Name = context.UserDetails.SingleOrDefault(p => p.UserId == a).fullname;
                            List<ExamAssign> exam = context.ExamAssigns.Where(EId => EId.StudentID == a).ToList();
                            return View(exam);
                        }
                    }
                    else
                    {
                        return View();
                    }
        //        }
        //        else
        //        {
        //            return RedirectToAction("Index", "Exam");
        //        }
        //    }
        //    else
        //    {
        //        return RedirectToAction("Index", "Exam");
        //    }
        }
    }
}