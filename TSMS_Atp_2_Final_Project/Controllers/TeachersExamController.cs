using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class TeachersExamController : BaseController
    {
        public TeachersExamController(TsmsDBContext context, IWebHostEnvironment env) : base(context, env) { }

        [HttpGet]
        public ActionResult Index()
        {
            User CurrentUser = (User)ViewBag.CurrentUser;
            if (CurrentUser.level == "admin")
            {
                string user = CurrentUser.UserId.ToString();
                List<Exam> exam = db.Exams.Where(p => p.QuestionMaker == user).ToList();
                return View(exam);
            }
            else
            {
                return RedirectToAction("Index", "Admin");
            }
        }

        [HttpGet]
        public ActionResult CreateExam()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateExam(Exam exam)
        {
            exam.QuestionMaker = HttpContext.Session.GetString("Userid");
            exam.TotalQues = 0;
            db.Exams.Add(exam);
            db.SaveChanges();
            return RedirectToAction("ExamDetail", new { id = exam.Id });
        }

        [NonAction]
        public ActionResult GetCourses(string term)
        {
            List<string> courses = db.Courses.Where(x => x.name.Contains(term))
                .Select(y => y.name).ToList();
            return Json(courses);
        }

        [NonAction]
        public ActionResult GetStudents(string term)
        {
            List<string> students = db.Users.Where(x => x.UserId.StartsWith(term))
                .Select(y => y.UserId).ToList();
            return Json(students);
        }

        [HttpGet]
        public ActionResult EditExam(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(p => p.Id == id);
            return View(exam);
        }

        [HttpPost]
        public ActionResult EditExam(Exam exam)
        {
            db.Exams.Attach(exam);
            var entry = db.Entry(exam);
            entry.Property(e => e.Course).IsModified = true;
            entry.Property(e => e.Date).IsModified = true;
            entry.Property(e => e.ExamState).IsModified = true;
            entry.Property(e => e.FinishTime).IsModified = true;
            entry.Property(e => e.MarkPerQues).IsModified = true;
            entry.Property(e => e.Name).IsModified = true;
            entry.Property(e => e.StartTime).IsModified = true;
            entry.Property(e => e.Type).IsModified = true;
            db.SaveChanges();
            return RedirectToAction("ExamDetail", new { id = exam.Id });
        }

        [HttpGet]
        public ActionResult ExamDetail(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            ViewBag.QuestionMakerName = db.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
            return View(exam);
        }

        [HttpGet]
        public ActionResult DeleteExam(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            ViewBag.QuestionMakerName = db.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
            return View(exam);
        }

        [HttpPost]
        [ActionName("DeleteExam")]
        public ActionResult DeleteExamPost(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            db.Exams.Attach(exam);
            db.Exams.Remove(exam);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult CreateQuestion(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            ViewBag.ExamId = id;
            ViewBag.Total = Convert.ToInt32(exam.TotalQues);
            ViewBag.Mark = Convert.ToString(exam.MarkPerQues);
            List<Question> questions = db.Questions.Where(p => p.ExamID == id).ToList();
            return View(questions);
        }

        [HttpGet]
        public ActionResult AddQuestion(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            ViewBag.ExamId = id;
            ViewBag.Total = exam.TotalQues + 1;
            ViewBag.Mark = Convert.ToString(exam.MarkPerQues);
            return View();
        }

        [HttpPost]
        public ActionResult AddQuestion(Question question)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == question.ExamID);
            exam.TotalQues = (int)exam.TotalQues + 1;
            question.QuestionNumber = exam.TotalQues;
            db.Exams.Attach(exam);
            var entry = db.Entry(exam);
            entry.Property(e => e.TotalQues).IsModified = true;
            db.SaveChanges();

            db.Questions.Add(question);
            db.SaveChanges();

            return RedirectToAction("CreateQuestion", new { id = question.ExamID });
        }

        [HttpGet]
        public ActionResult EditQuestion(int id)
        {
            Question ques = db.Questions.SingleOrDefault(p => p.Id == id);
            return View(ques);
        }

        [HttpPost]
        public ActionResult EditQuestion(Question ques)
        {
            db.Questions.Attach(ques);
            var entry = db.Entry(ques);
            entry.Property(e => e.QuestionTitle).IsModified = true;
            entry.Property(e => e.Option1).IsModified = true;
            entry.Property(e => e.Option2).IsModified = true;
            entry.Property(e => e.Option3).IsModified = true;
            entry.Property(e => e.Option4).IsModified = true;
            entry.Property(e => e.Option5).IsModified = true;
            entry.Property(e => e.CorrectAns).IsModified = true;
            db.SaveChanges();
            return RedirectToAction("CreateQuestion", new { id = ques.ExamID });
        }

        [HttpGet]
        public ActionResult DeleteQuestion(int id)
        {
            Exam exam = db.Exams.SingleOrDefault(EId => EId.Id == id);
            Question ques = db.Questions.SingleOrDefault(p => p.ExamID == id && p.QuestionNumber == exam.TotalQues);
            return View(ques);
        }

        [HttpPost]
        [ActionName("DeleteQuestion")]
        public ActionResult DeleteQuestionPost(int id)
        {
            Question ques = db.Questions.SingleOrDefault(p => p.Id == id);
            db.Questions.Remove(ques);
            db.SaveChanges();
            Exam exam = db.Exams.SingleOrDefault(p => p.Id == ques.ExamID);
            exam.TotalQues = exam.TotalQues - 1;
            db.Exams.Attach(exam);
            var entry = db.Entry(exam);
            entry.Property(e => e.TotalQues).IsModified = true;
            db.SaveChanges();
            return RedirectToAction("CreateQuestion", new { id = ques.ExamID });
        }

        [HttpGet]
        public ActionResult ShowQuestion(int id)
        {
            User CurrentUser = (User)ViewBag.CurrentUser;
            Exam exam = db.Exams.SingleOrDefault(p => p.Id == id);
            if (CurrentUser.level == "admin")
            {
                Answer ans = db.Answers.SingleOrDefault(p => p.ExamId == id && p.StudentId == CurrentUser.UserId);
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
                    List<Question> questions = db.Questions.Where(p => p.ExamID == id).ToList();
                    return View(questions);
                }
                else
                {
                    List<Answer> answers = db.Answers.Where(p => p.ExamId == id && p.StudentId == HttpContext.Session.GetString("Userid")).ToList();
                    foreach (Answer ansob in answers)
                    {
                        db.Answers.Remove(ansob);
                        db.SaveChanges();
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
                    List<Question> questions = db.Questions.Where(p => p.ExamID == id).ToList();
                    return View(questions);
                }
            }
            else
            {
                if (exam.ExamState == "open")
                {
                    ExamAssign assign = db.ExamAssigns.SingleOrDefault(p => p.StudentID == HttpContext.Session.GetString("Userid") && p.Id == id);
                    if (assign != null)
                    {
                        Answer ans = db.Answers.SingleOrDefault(p => p.ExamId == id && p.StudentId == HttpContext.Session.GetString("Userid"));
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
                            List<Question> questions = db.Questions.Where(p => p.ExamID == id).ToList();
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

        [HttpPost]
        public ActionResult ShowQuestion(FormCollection form)
        {
            int examId = Convert.ToInt32(Request.Form["hidden"]);
            Exam exam = db.Exams.SingleOrDefault(p => p.Id == examId);
            for (int i = 1; i <= exam.TotalQues; i++)
            {
                Answer ans = new Answer();
                ans.StudentId = HttpContext.Session.GetString("Userid");
                ans.StuAns = Convert.ToInt32(Request.Form[i.ToString()]);
                ans.ExamId = examId;
                ans.QuestionId = Convert.ToInt32(Request.Form["QuesId" + i.ToString()]);
                Question ques = db.Questions.SingleOrDefault(p => p.Id == ans.QuestionId);
                if (ans.StuAns == ques.CorrectAns)
                {
                    ans.Result = true;
                }
                else
                {
                    ans.Result = false;
                }

                db.Answers.Add(ans);
                db.SaveChanges();
            }
            List<Answer> answers = db.Answers.Where(p => p.ExamId == examId && p.StudentId == HttpContext.Session.GetString("Userid")).ToList();
            float achived = 0;
            foreach (Answer answer in answers)
            {
                if (answer.Result == true)
                {
                    achived++;
                }
            }
            Exam examOb = db.Exams.SingleOrDefault(p => p.Id == examId);
            float Marks = achived * examOb.MarkPerQues;
            ExamAssign assign = db.ExamAssigns.SingleOrDefault(p => p.ExamID == examId && p.StudentID == HttpContext.Session.GetString("Userid"));
            assign.gotMark = Marks.ToString();
            db.ExamAssigns.Attach(assign);
            var entry = db.Entry(assign);
            entry.Property(e => e.gotMark).IsModified = true;
            db.SaveChanges();
            float totalmarks = examOb.TotalQues * examOb.MarkPerQues;
            return RedirectToAction("ShowResult", new { id = examId, total = totalmarks, achieved = Marks });
        }

        [HttpGet]
        public ActionResult ShowResult(int id, float total, float achieved)
        {
            ViewBag.ExamId = id;
            ViewBag.TotalMarks = total;
            ViewBag.achieved = achieved;
            return View();
        }

        [HttpGet]
        public ActionResult AssaignStudent(int id)
        {
            ViewBag.ExamId = id;
            List<ExamAssign> assaign = db.ExamAssigns.Where(p => p.ExamID == id).ToList();
            return View(assaign);
        }

        [HttpPost]
        public ActionResult AssaignStudent(FormCollection form)
        {
            List<ExamAssign> all = db.ExamAssigns.Where(p => p.StudentID == Request.Form["stuName"] && p.ExamID == Convert.ToInt32(Request.Form["ExamId"])).ToList();
            if (all == null)
            {
                ViewBag.ExamId = Convert.ToInt32(Request.Form["ExamId"]);
                ExamAssign assign = new ExamAssign();
                assign.ExamID = Convert.ToInt32(Request.Form["ExamId"]);
                assign.StudentID = Request.Form["stuName"];
                db.ExamAssigns.Add(assign);
                db.SaveChanges();
                List<ExamAssign> assaign = db.ExamAssigns.Where(p => p.ExamID == Convert.ToInt32(Request.Form["ExamId"])).ToList();
                return View(assaign);
            }
            else
            {
                ViewBag.ExamId = Convert.ToInt32(Request.Form["ExamId"]);
                List<ExamAssign> assaign = db.ExamAssigns.Where(p => p.ExamID == Convert.ToInt32(Request.Form["ExamId"])).ToList();
                return View(assaign);
            }
        }

        [HttpGet]
        public ActionResult AssaignCourse(int id)
        {
            ViewBag.ExamId = id;
            List<ExamAssign> assaign = db.ExamAssigns.Where(p => p.ExamID == id).ToList();
            return View(assaign);
        }

        [HttpPost]
        public ActionResult AssaignCourse(FormCollection form)
        {
            List<Studentassignbatche> stu = db.Studentassignbatches.Where(p => p.name == Request.Form["crsName"]).ToList();
            foreach (Studentassignbatche st in stu)
            {
                List<ExamAssign> all = db.ExamAssigns.Where(p => p.StudentID == st.UserId && p.ExamID == Convert.ToInt32(Request.Form["ExamId"])).ToList();
                if (all == null)
                {
                    ViewBag.ExamId = Convert.ToInt32(Request.Form["ExamId"]);
                    ExamAssign assign = new ExamAssign();
                    assign.ExamID = Convert.ToInt32(Request.Form["ExamId"]);
                    assign.StudentID = st.UserId;
                    db.ExamAssigns.Add(assign);
                    db.SaveChanges();
                }
            }
            ViewBag.ExamId = Convert.ToInt32(Request.Form["ExamId"]);
            List<ExamAssign> assaign = db.ExamAssigns.Where(p => p.ExamID == Convert.ToInt32(Request.Form["ExamId"])).ToList();
            return View(assaign);
        }

        [HttpGet]
        public ActionResult DeleteAssignStudent(int id)
        {
            ExamAssign assign = db.ExamAssigns.SingleOrDefault(p => p.Id == id);
            return View(assign);
        }

        [HttpPost]
        [ActionName("DeleteAssignStudent")]
        public ActionResult DeleteAssignStudentPost(int id)
        {
            ExamAssign assign = db.ExamAssigns.SingleOrDefault(p => p.Id == id);
            int examid = assign.ExamID;
            db.ExamAssigns.Remove(assign);
            db.SaveChanges();
            return RedirectToAction("AssaignCourse", new { id = examid });
        }

        [HttpGet]
        public ActionResult ExamResult(int id)
        {
            List<ExamAssign> exam = db.ExamAssigns.Where(EId => EId.ExamID == id).ToList();
            return View(exam);
        }

        [HttpGet]
        public ActionResult StudentResult()
        {
            return View();
        }

        [HttpPost]
        public ActionResult StudentResult(string a)
        {
            if (a != null)
            {
                ViewBag.Name = db.UserDetails.SingleOrDefault(p => p.UserId == a).fullname;
                List<ExamAssign> exam = db.ExamAssigns.Where(EId => EId.StudentID == a).ToList();
                return View(exam);
            }
            else
            {
                return View();
            }
        }
    }
}
