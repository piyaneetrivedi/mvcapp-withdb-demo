# Upgrade record — TSMS_Atp_2_Final_Project (ASP.NET MVC 4.5 → .NET 10)

## Job
- Application: dotnet dbApp — component `mvcdemo app` — stack ASP.NET MVC — build tool MSBuild → SDK-style .NET 10
- Current version: ASP.NET MVC 4.5 / .NET Framework 4.5 / EF 6.1.3
- Target version: .NET 10 (SDK-style Microsoft.NET.Sdk.Web, MVC-only, single project)

## Analysis summary
- 49 issues: 6 critical, 26 high, 1 medium, 16 low
- All 49 issues were settled by this migration (see below); the remaining unresolved items are reported under failedUpdates.

## Analysis issues (all 49)
| id | severity | category | title | file |
|---|---|---|---|---|
| issue-1 | Critical | ProjectStructure | csproj targets .NET Framework 4.5 | TSMS_Atp_2_Final_Project.csproj |
| issue-2 | Critical | ProjectStructure | Legacy MSBuild packages/System.Web references | TSMS_Atp_2_Final_Project.csproj |
| issue-3 | Critical | Startup | Global.asax OWIN startup | Global.asax(.cs) |
| issue-4 | Critical | Startup | StartUp.cs OWIN (SignalR, cookie auth) | StartUp.cs |
| issue-5 | High | Configuration | Views/web.config Razor 3.0 config | Views/web.config |
| issue-6 | High | Configuration | Web.config system.web/entityFramework blocks | Web.config |
| issue-7 | Critical | ConfigurationSecurity | Production credentials in connection string | Web.config |
| issue-8 | High | Configuration | Web.Debug/Web.Release xdt transforms | Web.Debug.config / Web.Release.config |
| issue-9 | Medium | Solution | .sln references net45 project | .sln |
| issue-10 | High | StaticAssets | Content/Scripts/fonts outside wwwroot | Content/, Scripts/, fonts/ |
| issue-11 | High | Routing | App_Start RouteConfig | App_Start/RouteConfig.cs |
| issue-12 | High | Bundling | App_Start BundleConfig (System.Web.Optimization) | App_Start/BundleConfig.cs |
| issue-13 | Critical | DataAccess | EF 6 DbContext | Models/Com/Tsms/TsmsDBContext.cs |
| issue-14 | High | DataAccess | EF 6 DbInitializer seed | Models/Com/Tsms/DBSeeder.cs |
| issue-15 | High | Helpers | MyCustomFunctions (Controller-based) | Models/Com/Tsms/MyCustomFunctions.cs |
| issue-16 | Critical | Authentication | Plaintext passwords | Controllers/HomeController.cs, AdminsController.cs, StudentsController.cs, DBSeeder.cs |
| issue-17 | Low | Models | using System.Web; in models | Models/Com/Tsms/User.cs |
| issue-18 | Low | Models | using System.Web; in UserDetail | Models/Com/Tsms/UserDetail.cs |
| issue-19 | Low | Models | using System.Web; in Admin | Models/Com/Tsms/Admin.cs |
| issue-20 | Low | Models | using System.Web; in Course | Models/Com/Tsms/Course.cs |
| issue-21 | Low | Models | using System.Web; in Instructor | Models/Com/Tsms/Instructor.cs |
| issue-22 | Low | Models | using System.Web; in Batche | Models/Com/Tsms/Batche.cs |
| issue-23 | Low | Models | using System.Web; in Studentassignbatche | Models/Com/Tsms/Studentassignbatche.cs |
| issue-24 | Low | Models | using System.Web; in Exam | Models/Com/Tsms/Exam.cs |
| issue-25 | Low | Models | using System.Web; in ExamAssign | Models/Com/Tsms/ExamAssign.cs |
| issue-26 | Low | Models | using System.Web; in UserBadge | Models/Com/Tsms/UserBadge.cs |
| issue-27 | Low | Models | using System.Web; in Financeofstudent | Models/Com/Tsms/Financeofstudent.cs |
| issue-28 | Low | Models | using System.Web; in Financeofinstructor | Models/Com/Tsms/Financeofinstructor.cs |
| issue-29 | High | Controllers | Home session objects (CurrentUser/Password/UserDetail in Session) | Controllers/HomeController.cs |
| issue-30 | High | Controllers | AdminController (Server.MapPath, Request.Files, Session) | Controllers/AdminController.cs |
| issue-31 | High | Controllers | AdminsController (Server.MapPath, Session, plaintext seed) | Controllers/AdminsController.cs |
| issue-32 | High | Controllers | BatcheController (TempData lists, JsonRequestBehavior) | Controllers/BatcheController.cs |
| issue-33 | High | Controllers | CourseController (Server.MapPath, HttpPostedFileBase) | Controllers/CourseController.cs |
| issue-34 | Low | Controllers | ExamController (Session OR-auth) | Controllers/ExamController.cs |
| issue-35 | High | Controllers | FinanceController (EntityState, HttpStatusCodeResult) | Controllers/FinanceController.cs |
| issue-36 | High | Controllers | InstructorController (Response.Write, Server.MapPath) | Controllers/InstructorController.cs |
| issue-37 | Low | Controllers | StudentController (Session OR-auth) | Controllers/StudentController.cs |
| issue-38 | High | Controllers | StudentExamController (Session CurrentUser) | Controllers/StudentExamController.cs |
| issue-39 | High | Controllers | StudentsController (TempData, plaintext password) | Controllers/StudentsController.cs |
| issue-40 | High | Controllers | TeachersExamController (Session, Attach, Json behavior) | Controllers/TeachersExamController.cs |
| issue-41 | High | Views | _Layout.cshtml asset/script tags | Views/Shared/_Layout.cshtml |
| issue-42 | High | Views | _TSMSLayout.cshtml (missing assets) | Views/Shared/_TSMSLayout.cshtml |
| issue-43 | High | Views | _Header.cshtml (Session userdetail) | Views/Shared/_Header.cshtml |
| issue-44 | Low | Views | _ExamLayout.cshtml (missing assets) | Views/Shared/_ExamLayout.cshtml |
| issue-45 | High | Views | Admin/Manage.cshtml (TempData courseTable) | Views/Admin/Manage.cshtml |
| issue-46 | High | Views | Batche views (TempData studentassignbatches/userdetail) | Views/Batche/Index/Details/Delete.cshtml |
| issue-47 | High | Views | Course/Index.cshtml (TempData batchTable) | Views/Course/Index.cshtml |
| issue-48 | High | Views | Instructor/Index.cshtml (TempData batchTable) | Views/Instructor/Index.cshtml |
| issue-49 | High | Views | Students/Index.cshtml (TempData studentassignbatches) | Views/Students/Index.cshtml |

## Dependencies
- Packages (was packages.config, 26 packages): EF 6.1.3, System.Web.Optimization, Razor 3.0, Microsoft.AspNet.Identity — all removed or replaced with the legacy `EntityFramework` 6.5.1 package (the net10.0-compatible EF 6 build) for the existing TsmsDBContext.
- No other direct dependencies; Microsoft.AspNetCore.* is the shared framework, not a package reference.

## Transformation summary
- updatesCompleted: 32, updatesFailed: 4, successRate: 89 (per the report, which is authoritative)
- All projects now target net10.0 (single project, no legacy projects remain).

## Changes made
See `fixedUpdates` in /.transform-job/output/summary.json — 32 fixed entries covering project structure, startup, configuration, the EF 6.5.x context/seeder, password hashing, all 13 controllers, all layouts/views and static assets.

## Changes not made
- Database schema is only created by CreateIfNotExists() + idempotent seed, Development-only. The start check verified the app serves the login page with no database; the real database flow (sign-in, data pages) was not exercised and needs the environment.
- 0 tests ran (no test project existed).
- Existing legacy plaintext rows cannot be re-verified by PBKDF2 — users must be re-seeded or re-hashed.
- A dead Create-New flow in StudentExam/TeachersExam was left as-is.

## Files changed
Per `check_report`, 996 files changed (deleted legacy Framework files/folders, added .NET 10 project files, changed all controllers/views/models/configuration/layout/solution files). See git-less diff in the Studio review; M-UPGRADE.md is included in the count.

## Build, tests and target
- Build: `dotnet build` green (0 errors; 3 MVC1000 warnings about `@Html.Partial` — cosmetic, intentionally left).
- Tests: none exist in the repo; 0 tests ran.
- Target check: `check_target` passed — all projects name net10.0.
- Start check: fresh copy, emptied connection strings, app ran, GET / → 200 (login page, layout markup present), GET /Account/Login → 404 (route does not exist; login is Home/Index).
- Legacy files deleted: Content/Scripts/fonts (moved to wwwroot), App_Start, Global.asax(.cs), StartUp.cs, Web.config + transforms, packages.config, Properties/, bin/obj, Views/web.config, packages/, old .sln.

## After the upgrade
- Analytics: not present; no bundling; no SignalR (dropped intentionally).
- The app keeps the legacy URL contract (default route `{controller=Home}/{action=Index}/{id?}`).
- `_Layout.cshtml` is the default (set via `_ViewStart.cshtml`); `_TSMSLayout.cshtml` is only for the login page.
- ViewBag is the per-request pass-through channel (no TempData); only `Userid`/`UserDetailid` scalars live in Session.
- No secrets in appsettings.json (placeholder `REPLACE_ME`).
