# M-UPGRADE: appwithdb

## Job
- Application: appwithdb
- Component: MVCwithDB (TSMS_Atp_2_Final_Project)
- Stack: ASP.NET MVC
- Build tool: MSBuild (old project), dotnet SDK (new project)
- Current version: 4.5 (ASP.NET MVC 5 on .NET Framework 4.5)
- Target version: 10.0 (ASP.NET Core MVC on .NET 10)

## Analysis summary
- totalIssues: 107
- criticalIssues: 11
- highIssues: 77
- mediumIssues: 13
- lowIssues: 6
- estimatedEffort: 90-140 hours
- migrationComplexity: Complex
- deprecatedApisFound: 40
- breakingChanges: 95
- compatibilityScore: 10
- projectInfo: {"projectType": "dotnet,mvc", "currentFramework": "ASP.NET MVC 5.0 on .NET Framework 4.5", "targetFramework": "ASP.NET Core MVC on .NET 10", "packagesAnalyzed": 24, "controllersFound": 12, "viewsFound": 80}

## Analysis issues
### issue-1 (critical) Old-style .NET Framework 4.5 web application project cannot be built for net10.0
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj
- lineNumber: 16
- description: The project is a non-SDK .NET Framework 4.5 web project (OutputType Library, ProjectTypeGuids for web application, HintPath references to ../packages) that dotnet build for net10.0 cannot compile.
- remediation: Replace the old-style project with one SDK-style Microsoft.NET.Sdk.Web project targeting net10.0 and drop ProjectTypeGuids, TargetFrameworkVersion v4.5, UseIISExpress, every Reference with a HintPath into ../packages and the Content/Compile item lists, and add PackageReference items for the packages that remain (EntityFramework 6.5.x, System.Data.SqlClient) and keep the project in the solution file.

### issue-2 (medium) Solution file lists the old web application project type
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project.sln
- lineNumber: 0
- description: The solution still points at the legacy web application project, so dotnet build of the solution cannot load it.
- remediation: Replace the old project entry in TSMS_Atp_2_Final_Project.sln (type GUID 349C5851-65DF-11DA-9384-00065B846F21) with the SDK-style project entry (SDK-style project type GUID 9A19103F-16F7-4668-BE54-9A1E7A4F7556) and keep one project in the solution, and make dotnet build on the solution succeed.

### issue-3 (high) Content, Scripts and fonts are not served from the project root on ASP.NET Core
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj
- lineNumber: 0
- description: ASP.NET Core serves only files under wwwroot, so every ~/Content, ~/Scripts and ~/fonts URL used by the layouts and by pic_path values stored in the database returns 404.
- remediation: Move the Content, Scripts and fonts folders under wwwroot keeping the same sub-paths (wwwroot/Content, wwwroot/Scripts, wwwroot/fonts) and call app.UseStaticFiles() in Program.cs and create the upload folders wwwroot/Content/img/tsms/{vendor,admin,course,instructor,student} so the stored '~/Content/img/tsms/...' paths still resolve through Url.Content.

### issue-4 (critical) Microsoft.AspNet.Mvc, Razor and WebPages packages have no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 11
- description: These ASP.NET packages are net45-only and are replaced by the ASP.NET Core framework, so restore or compile fails on net10.0.
- remediation: Remove Microsoft.AspNet.Mvc 5.0.0, Microsoft.AspNet.Razor 3.0.0 and Microsoft.AspNet.WebPages 3.0.0 from packages.config and rely on the Microsoft.NET.Sdk.Web shared framework (Microsoft.AspNetCore.App) and replace System.Web.Mvc code with Microsoft.AspNetCore.Mvc.

### issue-5 (critical) Microsoft.Web.Infrastructure has no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 22
- description: The package targets net40 and depends on System.Web, which does not exist on .NET 10.
- remediation: Remove Microsoft.Web.Infrastructure 1.0.0.0 from packages.config and from the project references (it only supports System.Web dynamic module registration).

### issue-6 (critical) WebGrease has no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 26
- description: WebGrease is a net40/net45 minifier used only by System.Web.Optimization and cannot be restored for net10.0.
- remediation: Remove WebGrease 1.5.2 from packages.config and the WebGreaseLibPath property and bindingRedirect, and replace the bundling it served with LigerShark.WebOptimizer.Core or plain files.

### issue-7 (critical) Antlr 3.4.1 (WebGrease dependency) has no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 3
- description: Antlr3.Runtime 3.4.1 is a .NET Framework only assembly that exists only for WebGrease.
- remediation: Remove Antlr 3.4.1.9004 (Antlr3.Runtime, a WebGrease dependency) from packages.config and the csproj Reference.

### issue-8 (critical) Microsoft.AspNet.Web.Optimization has no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 17
- description: System.Web.Optimization depends on System.Web and WebGrease and does not exist on .NET 10.
- remediation: Remove Microsoft.AspNet.Web.Optimization 1.1.3 from packages.config and replace the bundles with LigerShark.WebOptimizer.Core (AddWebOptimizer, UseWebOptimizer) or serve the files from wwwroot directly.

### issue-9 (critical) SignalR 2.2.1 and OWIN 2.1.0 packages depend on System.Web and have no .NET 10 build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 13
- description: The OWIN SystemWeb host and SignalR 2 are .NET Framework only and cannot be restored for net10.0.
- remediation: Remove Microsoft.AspNet.SignalR (13), .Core (14), .JS (15), .SystemWeb (16), Microsoft.Owin (19), Microsoft.Owin.Host.SystemWeb (20), Microsoft.Owin.Security (21) and Owin (25) from packages.config and the csproj, because no Hub class exists in the code, and delete the unused jquery.signalR-2.2.1 scripts or add Microsoft.AspNetCore.SignalR only if a hub is later wanted.

### issue-10 (high) EntityFramework 6.1.3 has no .NET Core build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 8
- description: EF 6.1.3 is net45 only; only EF 6.3 and later (6.5.x) run on .NET 10.
- remediation: Change EntityFramework from 6.1.3 to 6.5.1 as a PackageReference (it has net6.0+ builds) and keep EF6 (no EF Core port) and register the DbConfiguration in code.

### issue-11 (medium) Newtonsoft.Json 6.0.8 has no netstandard build
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 24
- description: Version 6.0.8 restores only through the .NET Framework fallback (NU1701) and no source file uses it.
- remediation: Remove Newtonsoft.Json 6.0.8 (net45/portable only, no netstandard build, no code uses it) from packages.config and the csproj; add Newtonsoft.Json 13.0.x only if a later change needs it.

### issue-12 (medium) Client-side libraries delivered through NuGet
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/packages.config
- lineNumber: 4
- description: These packages only copy content files into Content and Scripts and are not restored by PackageReference, so their files must be placed in wwwroot at the same versions.
- remediation: Client-side NuGet packages (bootstrap 3.3.7, bootstrap.less, Bootstrap.v3.Datetimepicker, jQuery 3.1.1, jQuery.UI.Combined 1.12.1, Moment.js 2.9.0) are not .NET dependencies: remove them from packages.config and keep the same file versions under wwwroot (copy or LibMan).

### issue-13 (high) System.Data.SqlClient is not part of .NET 10
- category: package-compatibility
- filePath: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj
- lineNumber: 0
- description: The controllers reference System.Data.SqlClient.SqlException, which does not compile on net10.0 without the System.Data.SqlClient package.
- remediation: Add the System.Data.SqlClient package (PackageReference) because AdminController (167, 303, 386), AdminsController (116, 220), CourseController (97, 186), InstructorController (109, 212) and StudentsController (114, 219) catch System.Data.SqlClient.SqlException, and EF 6.5 on .NET uses the same provider.

### issue-14 (high) Connection string in web.config is not read on .NET 10
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.config
- lineNumber: 41
- description: EF6's default constructor looks the context name up in the application's config file, so TsmsDBContext finds no connection string on ASP.NET Core.
- remediation: Move the TsmsDBContext connection string to appsettings.json (ConnectionStrings:TsmsDBContext) and give TsmsDBContext a constructor taking the connection string (base(connectionString)) and pass it from IConfiguration in Program.cs or a factory, because ConfigurationManager does not read web.config on .NET 10; keep the credentials out of source (user secrets or environment variables) and no database change is needed.

### issue-15 (high) EntityFramework web.config section is ignored on .NET 10
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.config
- lineNumber: 21
- description: EF 6.5 on .NET reads its provider and factory settings from code, not from web.config.
- remediation: Replace the <entityFramework> section (LocalDbConnectionFactory default and SqlProviderServices provider) with a code-based DbConfiguration class (SetProviderServices('System.Data.SqlClient', SqlProviderServices.Instance), SetDefaultConnectionFactory) registered by [DbConfigurationType] on TsmsDBContext, and delete the section and configSections entry.

### issue-16 (medium) appSettings keys read only by System.Web.WebPages
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.config
- lineNumber: 11
- description: These keys have no effect on ASP.NET Core.
- remediation: Drop webpages:Version and webpages:Enabled and move ClientValidationEnabled and UnobtrusiveJavaScriptEnabled to appsettings-free defaults (ASP.NET Core client validation is on by default; configure with services.AddControllersWithViews().AddViewOptions(...)).

### issue-17 (low) system.web compilation and httpRuntime have no effect
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.config
- lineNumber: 17
- description: ASP.NET Core ignores <system.web>.
- remediation: Delete <system.web> compilation and httpRuntime (targetFramework 4.5); debug and runtime settings come from the SDK build configuration and Kestrel options.

### issue-18 (low) assemblyBinding redirect for WebGrease
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.config
- lineNumber: 31
- description: Binding redirects are not used on .NET 10 and the target assembly is removed.
- remediation: Delete the <runtime><assemblyBinding> WebGrease bindingRedirect because the package is removed and binding redirects do not exist on .NET 10.

### issue-19 (high) Views/web.config Razor host and namespaces not read by ASP.NET Core
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/web.config
- lineNumber: 11
- description: The Razor host factory and System.Web.Mvc namespaces are not valid on ASP.NET Core, and the namespaces imported for every view are lost.
- remediation: Delete the system.web.webPages.razor section (MvcWebRazorHostFactory, WebViewPage base type) and create Views/_ViewImports.cshtml with '@using TSMS_Atp_2_Final_Project', '@using TSMS_Atp_2_Final_Project.Models.Com.Tsms', '@using Microsoft.AspNetCore.Mvc.Rendering' and '@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers'.

### issue-20 (low) BlockViewHandler HTTP handler in Views/web.config
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Views/web.config
- lineNumber: 29
- description: The handler is System.Web only and not needed on ASP.NET Core.
- remediation: Delete the BlockViewHandler (System.Web.HttpNotFoundHandler) entry; ASP.NET Core never serves files from Views because only wwwroot is static.

### issue-21 (low) web.config transform files
- category: configuration
- filePath: TSMS_Atp_2_Final_Project/Web.Release.config
- lineNumber: 18
- description: The Release transform has no effect on ASP.NET Core configuration.
- remediation: Delete Web.Debug.config and Web.Release.config transforms: they change nothing live except RemoveAttributes(debug) (Release, line 18), and per-environment values go to appsettings.Development.json and appsettings.Production.json.

### issue-22 (critical) Global.asax application file
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Global.asax
- lineNumber: 1
- description: Global.asax with its MvcApplication code-behind is hosted by System.Web and is not run by ASP.NET Core.
- remediation: Delete Global.asax and take its Application_Start work into Program.cs (WebApplication.CreateBuilder, AddControllersWithViews, AddSession, UseStaticFiles, UseRouting, UseAuthentication, UseAuthorization, MapControllerRoute).

### issue-23 (critical) HttpApplication.Application_Start
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Global.asax.cs
- lineNumber: 16
- description: System.Web.HttpApplication, AreaRegistration, RouteTable.Routes and BundleTable do not exist on .NET 10.
- remediation: Delete the MvcApplication : System.Web.HttpApplication class and move Application_Start into Program.cs: AreaRegistration.RegisterAllAreas is dropped (no areas exist), RouteConfig becomes MapControllerRoute and BundleConfig becomes WebOptimizer or static files.

### issue-24 (high) EF6 initializer and warm-up query in Application_Start
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Global.asax.cs
- lineNumber: 18
- description: The initializer and the context warm-up run in Global.asax code that is not executed on ASP.NET Core, so the tsms database is never created or seeded.
- remediation: Move Database.SetInitializer(new DBSeeder()) into Program.cs (or the DbConfiguration constructor) before the first context use and keep DropCreateDatabaseIfModelChanges behaviour, and replace the start-up warm-up 'new TsmsDBContext().Users.ToList()' with a scope that creates the database at start; no database change is made by the upgrade.

### issue-25 (low) axd ignore route
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/App_Start/RouteConfig.cs
- lineNumber: 14
- description: The route ignores System.Web handlers that do not exist.
- remediation: Delete the IgnoreRoute('{resource}.axd/{*pathInfo}') line because .axd handlers do not exist in ASP.NET Core.

### issue-26 (high) RouteConfig default route uses System.Web.Routing
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/App_Start/RouteConfig.cs
- lineNumber: 16
- description: RouteCollection, MapRoute and UrlParameter.Optional come from System.Web.Mvc/Routing and do not compile on ASP.NET Core.
- remediation: Replace routes.MapRoute with app.MapControllerRoute(name: 'Default', pattern: '{controller=Home}/{action=Index}/{id?}') in Program.cs, with UseRouting before it, and delete RouteConfig.cs.

### issue-27 (high) ScriptBundle '~/bundles/scripts' uses System.Web.Optimization
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/App_Start/BundleConfig.cs
- lineNumber: 10
- description: BundleCollection and ScriptBundle do not exist on .NET 10.
- remediation: Replace the '~/bundles/scripts' ScriptBundle (Custom_Login.js, MyCustomFile.js, jquery-ui-1.12.1.js) with WebOptimizer AddJavaScriptBundle('/bundles/scripts', ...) over the wwwroot paths, or plain script tags in the layouts, and delete BundleConfig.cs.

### issue-28 (high) ScriptBundle '~/Bundles/js' uses System.Web.Optimization
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/App_Start/BundleConfig.cs
- lineNumber: 16
- description: The bundle type is removed and one listed file (validator.js) points at a missing path.
- remediation: Replace the '~/Bundles/js' ScriptBundle (14 files under Content/js and Content/datetimepicker) with a WebOptimizer bundle or script tags in the same order, and correct the entry '~/Content/js/plugins/validator.js' to its real location Content/js/plugins/validator/validator.js.

### issue-29 (high) StyleBundle '~/bundles/styles' uses System.Web.Optimization
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/App_Start/BundleConfig.cs
- lineNumber: 32
- description: StyleBundle does not exist on .NET 10.
- remediation: Replace the '~/bundles/styles' StyleBundle (bootstrap-theme.css, Custom_Login.css) with WebOptimizer AddCssBundle or link tags (the bundle is not referenced by any view and can be dropped).

### issue-30 (high) StyleBundle '~/Bundles/css' uses System.Web.Optimization
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/App_Start/BundleConfig.cs
- lineNumber: 37
- description: StyleBundle does not exist on .NET 10.
- remediation: Replace the '~/Bundles/css' StyleBundle (select2, datepicker3, AdminLTE, bootstrap-dialog, font-awesome, icheck blue, Custom_Admin, skin-blue, datetimepicker css) with a WebOptimizer AddCssBundle in the same order or link tags, keeping relative url() paths for fonts and images valid.

### issue-31 (medium) BundleTable.EnableOptimizations
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/App_Start/BundleConfig.cs
- lineNumber: 48
- description: BundleTable is System.Web.Optimization only.
- remediation: Remove BundleTable.EnableOptimizations under #if DEBUG and use WebOptimizer's environment setting (minify only when not Development).

### issue-32 (high) OWIN startup with MapSignalR
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/StartUp.cs
- lineNumber: 15
- description: Microsoft.Owin, Owin and IAppBuilder do not exist on .NET 10.
- remediation: Delete StartUp.cs (OwinStartup attribute and app.MapSignalR()) because no Hub exists and OWIN/SignalR 2 are System.Web only; add Microsoft.AspNetCore.SignalR with MapHub in Program.cs only if a hub is introduced.

### issue-33 (low) AssemblyInfo.cs duplicates SDK generated attributes
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Properties/AssemblyInfo.cs
- lineNumber: 0
- description: An SDK-style project generates assembly attributes itself and the old file causes CS0579 duplicate attribute errors.
- remediation: Set GenerateAssemblyInfo to false in the SDK-style project or delete Properties/AssemblyInfo.cs so assembly attributes are not defined twice.

### issue-34 (high) AdminController uses System.Web.Mvc and System.Web.Caching types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 5
- description: System.Web.Mvc, System.Web.Caching, HttpNotFound (lines 34, 332) and HttpStatusCodeResult (64, 81, 106, 195, 233, 325) do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc', replace the 'using System.Web.Caching' (line 8) that does not exist, HttpNotFound() with NotFound() and new HttpStatusCodeResult(HttpStatusCode.X) with StatusCode((int)HttpStatusCode.X), and ActionExecutingContext with Microsoft.AspNetCore.Mvc.Filters.

### issue-35 (high) AdminsController uses System.Web.Mvc result types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminsController.cs
- lineNumber: 9
- description: System.Web.Mvc, HttpNotFound and HttpStatusCodeResult do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and replace HttpNotFound() (43, 146, 249) with NotFound() and new HttpStatusCodeResult(...) (36, 139, 242) with StatusCode((int)HttpStatusCode.BadRequest).

### issue-36 (high) BatcheController uses System.Web.Mvc types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 8
- description: System.Web.Mvc, HttpNotFound, HttpStatusCodeResult and SelectList in System.Web.Mvc do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and replace HttpNotFound() (61, 116, 153) with NotFound() and HttpStatusCodeResult (54, 109, 146) with StatusCode((int)HttpStatusCode.BadRequest) and SelectList (71-157) with Microsoft.AspNetCore.Mvc.Rendering.SelectList.

### issue-37 (high) CourseController uses System.Web.Mvc types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/CourseController.cs
- lineNumber: 9
- description: System.Web.Mvc result types and SelectList do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and 'using Microsoft.AspNetCore.Mvc.Rendering' (SelectList at 51-200) and replace HttpNotFound() (44, 127, 215) with NotFound() and HttpStatusCodeResult (37, 120, 208) with StatusCode(400).

### issue-38 (high) ExamController uses System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/ExamController.cs
- lineNumber: 5
- description: The System.Web.Mvc namespace does not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and the OnActionExecuting override to use Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext.

### issue-39 (high) FinanceController uses System.Web.Mvc types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/FinanceController.cs
- lineNumber: 8
- description: System.Web.Mvc result types and SelectList do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and 'using Microsoft.AspNetCore.Mvc.Rendering' (SelectList 50-99) and replace HttpNotFound() (42, 80, 115) with NotFound() and HttpStatusCodeResult (35, 75, 108) with StatusCode(400).

### issue-40 (high) HomeController uses System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 5
- description: The System.Web.Mvc namespace does not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and keep the [HttpGet]/[HttpPost]/[ValidateAntiForgeryToken] attributes (same names in ASP.NET Core).

### issue-41 (high) InstructorController uses System.Web.Mvc types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/InstructorController.cs
- lineNumber: 9
- description: System.Web.Mvc result types do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and replace HttpNotFound() (45, 139, 241) with NotFound() and HttpStatusCodeResult (38, 132, 234) with StatusCode(400).

### issue-42 (high) StudentController uses System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentController.cs
- lineNumber: 5
- description: The System.Web.Mvc namespace does not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and the OnActionExecuting override to Microsoft.AspNetCore.Mvc.Filters.

### issue-43 (high) StudentExamController uses System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentExamController.cs
- lineNumber: 5
- description: The System.Web.Mvc namespace does not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and the OnActionExecuting override to Microsoft.AspNetCore.Mvc.Filters.

### issue-44 (high) StudentsController uses System.Web.Mvc types
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentsController.cs
- lineNumber: 9
- description: System.Web.Mvc result types and SelectList do not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and replace HttpNotFound() (43, 142, 247) with NotFound() and HttpStatusCodeResult (37, 135, 240) with StatusCode(400) and SelectList (146-232) with Microsoft.AspNetCore.Mvc.Rendering.SelectList.

### issue-45 (high) TeachersExamController uses System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 5
- description: The System.Web.Mvc namespace does not exist on .NET 10.
- remediation: Change 'using System.Web.Mvc' to 'using Microsoft.AspNetCore.Mvc' and the OnActionExecuting override to Microsoft.AspNetCore.Mvc.Filters, and replace JsonRequestBehavior and RedirectToAction results as listed in the other issues for this file.

### issue-46 (high) MyCustomFunctions derives from System.Web.Mvc.Controller and uses SelectListItem
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Models/Com/Tsms/MyCustomFunctions.cs
- lineNumber: 5
- description: System.Web.Mvc and System.Web.Caching do not exist on .NET 10.
- remediation: Make MyCustomFunctions a plain static class (it derives from System.Web.Mvc.Controller only by habit), delete 'using System.Web.Mvc' and 'using System.Web.Caching' (line 8), and use Microsoft.AspNetCore.Mvc.Rendering.SelectListItem for UserActivity and Day7.

### issue-47 (high) Session-based login gate in AdminController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 21
- description: The Session property does not exist on ASP.NET Core controllers, so the OnActionExecuting gate does not compile and no page is protected.
- remediation: Replace the Session[...] gate in OnActionExecuting with cookie authentication: AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie with LoginPath '/' and put [Authorize] on the controller, and sign in at login with SignInAsync (see HomeController issue); if a Session gate is kept, add AddSession and UseSession and read HttpContext.Session.GetString('Userid').

### issue-48 (high) Session-based login gate in AdminsController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminsController.cs
- lineNumber: 20
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-49 (high) Session-based login gate in BatcheController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 19
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-50 (high) Session-based login gate in CourseController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/CourseController.cs
- lineNumber: 20
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-51 (high) Session-based login gate in ExamController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/ExamController.cs
- lineNumber: 15
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-52 (high) Session-based login gate in FinanceController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/FinanceController.cs
- lineNumber: 19
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-53 (high) Session-based login gate in InstructorController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/InstructorController.cs
- lineNumber: 20
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-54 (high) Session-based login gate in StudentController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentController.cs
- lineNumber: 13
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-55 (high) Session-based login gate in StudentExamController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentExamController.cs
- lineNumber: 15
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession), and read (string)Session['Level'] at line 49 from the user's role claim.

### issue-56 (high) Session-based login gate in StudentsController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentsController.cs
- lineNumber: 20
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession).

### issue-57 (high) Session-based login gate in TeachersExamController
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 16
- description: The Session property does not exist on ASP.NET Core controllers.
- remediation: Replace the Session['Userid'] and Session['Password'] gate with [Authorize] on the controller under cookie authentication (or HttpContext.Session after AddSession/UseSession), and replace the many (string)Session['Userid'] reads (73, 536, 564, 567, 622, 639, 650) with User.Identity.Name or a claim.

### issue-58 (high) AdminController [Bind(Include=...)] and TryUpdateModel
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 89
- description: BindAttribute.Include and the synchronous TryUpdateModel(model, string[]) do not exist in ASP.NET Core, so the controller does not compile.
- remediation: Change [Bind(Include = "password,password0,password1")] to [Bind("password")] (ASP.NET Core Bind takes the property list as a string argument) and replace TryUpdateModel(olduser, new string[]{"password"}) (116) with await TryUpdateModelAsync(olduser, '', u => u.password), and repeat for the Bind at 131, 243, 339 and TryUpdateModel at 285, 368 with the same property lists, making the actions async.

### issue-59 (high) AdminsController [Bind(Include=...)] and TryUpdateModel
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminsController.cs
- lineNumber: 58
- description: BindAttribute.Include and synchronous TryUpdateModel do not exist in ASP.NET Core.
- remediation: Change [Bind(Include = "...")] at lines 58 and 155 to [Bind("...")] with the same property list and replace TryUpdateModel(olduserdetail, new string[]{...}) (201) with await TryUpdateModelAsync(olduserdetail, '', includeExpressions) in an async action.

### issue-60 (high) BatcheController [Bind(Include=...)]
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 79
- description: BindAttribute.Include does not exist in ASP.NET Core.
- remediation: Change [Bind(Include="...")] at lines 79 and 128 to [Bind("batch_code,name,batch_starting_date,admission_last_date,room_number,faculty_name,amount,details,routine")].

### issue-61 (high) CourseController [Bind(Include=...)] and TryUpdateModel
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/CourseController.cs
- lineNumber: 57
- description: BindAttribute.Include and synchronous TryUpdateModel do not exist in ASP.NET Core.
- remediation: Change [Bind(Include="...")] at lines 57 and 136 to [Bind("...")] and replace TryUpdateModel(oldcourse, new string[]{...}) (168) with await TryUpdateModelAsync in an async action.

### issue-62 (high) FinanceController [Bind(Include=...)]
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/FinanceController.cs
- lineNumber: 57
- description: BindAttribute.Include does not exist in ASP.NET Core.
- remediation: Change [Bind(Include="...")] at lines 57 and 89 to [Bind("id,UserId,batch_code,debit,credit,balance,lastTrunsaction")].

### issue-63 (high) HomeController [Bind(Include=...)]
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 24
- description: BindAttribute.Include does not exist in ASP.NET Core.
- remediation: Change [Bind(Include = "UserId,password")] to [Bind("UserId,password")].

### issue-64 (high) InstructorController [Bind(Include=...)] and TryUpdateModel
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/InstructorController.cs
- lineNumber: 60
- description: BindAttribute.Include and synchronous TryUpdateModel do not exist in ASP.NET Core.
- remediation: Change [Bind(Include="...")] at lines 60 and 148 to [Bind("...")] and replace TryUpdateModel(oldinstructor, new string[]{...}) (193) with await TryUpdateModelAsync in an async action.

### issue-65 (high) StudentsController [Bind(Include=...)] and TryUpdateModel
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentsController.cs
- lineNumber: 59
- description: BindAttribute.Include and synchronous TryUpdateModel do not exist in ASP.NET Core.
- remediation: Change [Bind(Include="...")] at lines 59 and 152 to [Bind("...")] and replace TryUpdateModel(olduserdetail, new string[]{...}) (200) with await TryUpdateModelAsync in an async action.

### issue-66 (high) AdminController file upload uses HttpPostedFileBase, Server.MapPath and Request.MapPath
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 131
- description: HttpPostedFileBase, Controller.Server and Request.MapPath do not exist on ASP.NET Core.
- remediation: Replace HttpPostedFileBase with IFormFile in Add (131), EditUserProfile (243) and Edit (339) and ContentType stays, ContentLength becomes Length (142, 258, 354), SaveAs(path) becomes await file.CopyToAsync(stream) on a FileStream (164, 299, 382), Server.MapPath('~/Content/img/tsms/vendor/') (163, 298, 381) becomes Path.Combine(IWebHostEnvironment.WebRootPath, 'Content/img/tsms/...') and Request.MapPath(pic_path) (212, 214, 248, 345) becomes the same with the '~/' prefix removed; inject IWebHostEnvironment.

### issue-67 (high) AdminsController file upload uses HttpPostedFileBase, Server.MapPath and Request.MapPath
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminsController.cs
- lineNumber: 58
- description: HttpPostedFileBase, Controller.Server and Request.MapPath do not exist on ASP.NET Core.
- remediation: Replace HttpPostedFileBase with IFormFile in Create (58) and Edit (155), ContentLength (71, 172) with Length, SaveAs (113, 216) with CopyToAsync, Server.MapPath (112, 215) and Request.MapPath (162, 263, 265) with Path.Combine(IWebHostEnvironment.WebRootPath, ...).

### issue-68 (high) CourseController file upload uses HttpPostedFileBase, Server.MapPath and Request.MapPath
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/CourseController.cs
- lineNumber: 57
- description: HttpPostedFileBase, Controller.Server and Request.MapPath do not exist on ASP.NET Core.
- remediation: Replace HttpPostedFileBase with IFormFile in Create (57) and Edit (136), ContentLength (70, 151) with Length, SaveAs (94, 182) with CopyToAsync, Server.MapPath (93, 181) and Request.MapPath (141, 229, 231) with Path.Combine(IWebHostEnvironment.WebRootPath, ...).

### issue-69 (high) InstructorController file upload uses HttpPostedFileBase, Server.MapPath and Request.MapPath
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/InstructorController.cs
- lineNumber: 60
- description: HttpPostedFileBase, Controller.Server and Request.MapPath do not exist on ASP.NET Core.
- remediation: Replace HttpPostedFileBase with IFormFile in Create (60) and Edit (148), ContentLength (72, 164) with Length, SaveAs (106, 208) with CopyToAsync, Server.MapPath (105, 207) and Request.MapPath (154, 256, 258) with Path.Combine(IWebHostEnvironment.WebRootPath, ...).

### issue-70 (high) StudentsController file upload uses HttpPostedFileBase, Server.MapPath and Request.MapPath
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentsController.cs
- lineNumber: 59
- description: HttpPostedFileBase, Controller.Server and Request.MapPath do not exist on ASP.NET Core.
- remediation: Replace HttpPostedFileBase with IFormFile in Create (59) and Edit (152), ContentLength (71, 170) with Length, SaveAs (111, 215) with CopyToAsync, Server.MapPath (110, 214) and Request.MapPath (159, 261, 263) with Path.Combine(IWebHostEnvironment.WebRootPath, ...).

### issue-71 (high) MyCustomFunctions.ValidateFile takes HttpPostedFileBase
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Models/Com/Tsms/MyCustomFunctions.cs
- lineNumber: 16
- description: HttpPostedFileBase does not exist on ASP.NET Core.
- remediation: Change ValidateFile(HttpPostedFileBase file, ...) to take IFormFile and use file.Length instead of ContentLength (27) and file.ContentType and file.FileName as before.

### issue-72 (high) AdminController stores an entity query in TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 224
- description: ASP.NET Core TempData cannot store an IQueryable and throws InvalidOperationException when it is saved.
- remediation: Replace TempData['course'] = course (an IQueryable of Course) with a typed view model or ViewBag/ViewData list (course.ToList()) because ASP.NET Core TempData serializes only simple types and throws on entity lists.

### issue-73 (high) BatcheController stores entity lists in TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 27
- description: ASP.NET Core TempData cannot serialize List<Studentassignbatche> or List<UserDetail> and throws when the request ends.
- remediation: Replace the TempData lists at 27 and 28 (Studentassignbatches, UserDetails) with ViewBag or a view model, and keep the TempData string values at 64 and 156 (simple strings are supported).

### issue-74 (high) CourseController stores an entity list in TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/CourseController.cs
- lineNumber: 28
- description: ASP.NET Core TempData cannot serialize List<Batche> and throws when the request ends.
- remediation: Replace TempData['batches'] = db.Batches.ToList() with ViewBag or a view model.

### issue-75 (high) InstructorController stores an entity list in TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/InstructorController.cs
- lineNumber: 28
- description: ASP.NET Core TempData cannot serialize List<Batche> and throws when the request ends.
- remediation: Replace TempData['Batches'] = db.Batches.ToList() with ViewBag or a view model.

### issue-76 (high) StudentsController stores an entity list in TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentsController.cs
- lineNumber: 28
- description: ASP.NET Core TempData cannot serialize List<Studentassignbatche> and throws when the request ends.
- remediation: Replace TempData['studentassignbatches'] = db.Studentassignbatches.ToList() with ViewBag or a view model.

### issue-77 (medium) Admin/Manage view reads an entity list from TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Admin/Manage.cshtml
- lineNumber: 37
- description: After the controller stops using TempData the cast yields null and the course table is empty.
- remediation: Read the course list from ViewBag (set in AdminController.Manage) instead of TempData['course'].

### issue-78 (medium) Batche/Index view reads entity lists from TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Batche/Index.cshtml
- lineNumber: 54
- description: After the controller stops using TempData the casts yield null.
- remediation: Read studentassignbatches, userdetails and the Courses list from ViewBag (lines 54-56) as set by BatcheController, not from TempData.

### issue-79 (medium) Course/Index view reads an entity list from TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Course/Index.cshtml
- lineNumber: 43
- description: After the controller stops using TempData the cast yields null.
- remediation: Read the batches list from ViewBag set by CourseController.Index instead of TempData['batches'] (the cast at line 43 throws NullReference-style errors on null).

### issue-80 (medium) Instructor/Index view reads an entity list from TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Instructor/Index.cshtml
- lineNumber: 77
- description: After the controller stops using TempData the cast yields null.
- remediation: Read the batches list from ViewBag set by InstructorController.Index instead of TempData['Batches'].

### issue-81 (medium) Students/Index view reads an entity list from TempData
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Students/Index.cshtml
- lineNumber: 76
- description: After the controller stops using TempData the cast yields null.
- remediation: Read studentassignbatches from ViewBag set by StudentsController.Index instead of TempData.

### issue-82 (high) BatcheController.Getdata JsonRequestBehavior and JSON body binding
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 39
- description: JsonRequestBehavior does not exist, JSON bodies are not bound without [FromBody], and the default camelCase output would rename UserId.
- remediation: Change Getdata to accept a body model ([FromBody] class with string batchcode) because the page posts application/json, replace Json(studentid, JsonRequestBehavior.DenyGet) with Json(studentid) or Ok(studentid) and configure AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null) so the property stays 'UserId' as MyCustomFile.js expects.

### issue-83 (high) BatcheController.UserDetailsAsUserId JSON result
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs
- lineNumber: 46
- description: JsonRequestBehavior does not exist and serializing the EF entity can loop on navigation properties.
- remediation: Change UserDetailsAsUserId to bind from a [FromBody] model with UserId, replace JsonRequestBehavior.DenyGet with a plain Json(UserDetails) and project to a DTO (UserDetail has navigation properties that create reference loops), keeping the property names unchanged (PropertyNamingPolicy = null).

### issue-84 (high) TeachersExamController.GetCourses JsonRequestBehavior
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 107
- description: JsonRequestBehavior does not exist in ASP.NET Core.
- remediation: Replace Json(courses, JsonRequestBehavior.AllowGet) with Json(courses) (the list of strings serializes the same).

### issue-85 (high) TeachersExamController.GetStudents JsonRequestBehavior
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 132
- description: JsonRequestBehavior does not exist in ASP.NET Core.
- remediation: Replace Json(students, JsonRequestBehavior.AllowGet) with Json(students).

### issue-86 (medium) MyCustomFile.js depends on Pascal-case JSON and Microsoft date format
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Scripts/MyCustomFile.js
- lineNumber: 64
- description: ASP.NET Core returns camelCase names and ISO dates by default, so obj.UserId is undefined and ToJavaScriptDate fails on dob and user_activation_date.
- remediation: Read obj.UserId and the other fields from the JSON with the same names (keep PropertyNamingPolicy = null on the server) and replace ToJavaScriptDate, which parses the old '/Date(123)/' format, with new Date(value) because System.Text.Json writes ISO 8601 dates.

### issue-87 (medium) MyCustomFile.js ShowBatchCode reads UserId and posts a JSON body
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Scripts/MyCustomFile.js
- lineNumber: 86
- description: The call posts application/json to an action that needs [FromBody] and reads obj.UserId from the answer.
- remediation: Update the call at line 86 (obj.UserId) and the ajax url 'Batche/Getdata' to match the server property naming kept by AddJsonOptions and use an absolute url (Url.Action) so it resolves from any page path.

### issue-88 (high) Request.Form values converted with Convert.ToInt32 in the exam submission
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 616
- description: Request.Form[key] is StringValues on ASP.NET Core, so Convert.ToInt32(object) throws InvalidCastException.
- remediation: Replace Convert.ToInt32(Request.Form['hidden']) (616), Request.Form[i.ToString()] (623) and Request.Form['QuesId' + i] (625) with Convert.ToInt32(Request.Form[...].ToString()) or int.Parse(Request.Form[...]) because Request.Form returns StringValues, which Convert.ToInt32(object) cannot convert.

### issue-89 (high) Request.Form in EF lambdas when assigning students to an exam
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 730
- description: Convert.ToInt32(Request.Form[...]) throws InvalidCastException on StringValues.
- remediation: Read stuName and ExamId into local variables before the LINQ queries (730-745): string stu = Request.Form['stuName']; int examId = int.Parse(Request.Form['ExamId']) and use them in the lambdas, because Convert.ToInt32(StringValues) throws and the call cannot be translated into SQL.

### issue-90 (high) Request.Form in EF lambdas when assigning a course to an exam
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 796
- description: Convert.ToInt32(Request.Form[...]) throws InvalidCastException on StringValues.
- remediation: Read crsName and ExamId into local variables before the LINQ queries (796-811) and convert with int.Parse, because Convert.ToInt32(StringValues) throws.

### issue-91 (high) HomeController login stores entity objects in Session
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 37
- description: Session['CurrentUser'] = CurrentUser stores a User object, which ISession cannot hold.
- remediation: Do not store User and UserDetail objects in Session: sign in with SignInAsync and claims (UserId, level, UserDetailid) and read them with User.FindFirst; ASP.NET Core ISession stores only strings, ints and byte arrays, so Session['CurrentUser'] = CurrentUser (37), Session['userdetail'] = userdetail (50) fail to compile, and Session['UserDetailid'] becomes a claim or HttpContext.Session.SetInt32.

### issue-92 (high) AdminController keeps UserDetail object in Session
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 37
- description: A UserDetail object cannot be stored in ASP.NET Core Session.
- remediation: Replace Session['userdetail'] = userdetail with a claim or a ViewBag value and read the id from a claim: HttpContext.Session.GetInt32('UserDetailid') or User.FindFirst('UserDetailid') for (int)Session['UserDetailid'] at lines 29, 57, 74 and 98.

### issue-93 (high) StudentExamController reads a User object from Session
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/StudentExamController.cs
- lineNumber: 24
- description: No User object is available in ASP.NET Core Session.
- remediation: Replace (User)Session['CurrentUser'] with a lookup of the signed-in user by User.Identity.Name from the database.

### issue-94 (high) TeachersExamController reads a User object from Session (Index)
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 24
- description: No User object is available in ASP.NET Core Session.
- remediation: Replace (User)Session['CurrentUser'] with a lookup by User.Identity.Name.

### issue-95 (high) TeachersExamController reads a User object from Session (second action)
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 44
- description: No User object is available in ASP.NET Core Session.
- remediation: Replace (User)Session['CurrentUser'] with a lookup by User.Identity.Name.

### issue-96 (high) TeachersExamController reads a User object from Session (student exam action)
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs
- lineNumber: 506
- description: No User object is available in ASP.NET Core Session.
- remediation: Replace (User)Session['CurrentUser'] with a lookup by User.Identity.Name.

### issue-97 (high) Header view reads a UserDetail object from Session
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_Header.cshtml
- lineNumber: 5
- description: Session is not available in views as a property and cannot hold a UserDetail object.
- remediation: Remove 'using System.Web' and 'using System.Web.Mvc' and replace 'Session["userdetail"] as UserDetail' with a lookup of the signed-in user's UserDetail through a claim or an injected service (@inject TsmsDBContext), and the no-op 'new RedirectResult("~/home/index")' with a redirect in the controller.

### issue-98 (high) Batche/Index view reads a UserDetail object from Session
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Views/Batche/Index.cshtml
- lineNumber: 148
- description: Session is not available in ASP.NET Core views as a property.
- remediation: Replace Session['userdetail'] as UserDetail with the signed-in user's detail from a claim or injected service, as in _Header.cshtml.

### issue-99 (high) View(viewName, masterName) overload does not exist (GET login)
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 19
- description: The string '_TSMSLayout' would be passed as the model and the login page would render with the default layout.
- remediation: Replace View('Index', '_TSMSLayout') with View() and set Layout = '~/Views/Shared/_TSMSLayout.cshtml' in Views/Home/Index.cshtml, because in ASP.NET Core the second string argument is the model, not the master page.

### issue-100 (high) View(viewName, masterName, model) overload does not exist (empty fields)
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 29
- description: ASP.NET Core has no three-argument View overload, so it does not compile.
- remediation: Replace View('Index', '_TSMSLayout', user) with View('Index', user) and set the layout in Views/Home/Index.cshtml.

### issue-101 (high) View(viewName, masterName, model) overload does not exist (invalid login)
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 58
- description: ASP.NET Core has no three-argument View overload, so it does not compile.
- remediation: Replace View('Index', '_TSMSLayout', user) with View('Index', user) and set the layout in Views/Home/Index.cshtml.

### issue-102 (critical) Home login is a custom Session login with plain-text password comparison
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- lineNumber: 31
- description: The Session-based login cannot run on ASP.NET Core (no Session property, no object storage) and no authentication middleware exists.
- remediation: Replace the login that fills Session with cookie authentication: AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => o.LoginPath = '/') in Program.cs, build a ClaimsPrincipal with claims UserId, role (CurrentUser.level) and UserDetailid after the user lookup, call await HttpContext.SignInAsync(...), use UseAuthentication and UseAuthorization, and mark the other controllers [Authorize(Roles = 'admin,Admin')] where the level matters; the passwords are stored as plain text in the User table (column password), so hashing them is separate database work on table User that the upgrade does not do.

### issue-103 (critical) Logout uses Session.Abandon
- category: authentication
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs
- lineNumber: 46
- description: Session.Abandon and Session.Clear on the System.Web session do not exist on ASP.NET Core.
- remediation: Replace Session.Clear() and Session.Abandon() (50-51) and the null assignments (48-49) with await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme) and redirect to Home/Index.

### issue-104 (high) TsmsDBContext relies on the web.config connection name
- category: data-access
- filePath: TSMS_Atp_2_Final_Project/Models/Com/Tsms/TsmsDBContext.cs
- lineNumber: 10
- description: The class has no constructor, so EF6 resolves the 'TsmsDBContext' name from an app config that ASP.NET Core does not provide.
- remediation: Add a constructor TsmsDBContext(string connectionString) : base(connectionString) (and keep a parameterless one only for tooling), register the context with DI (AddScoped) using the connection string from appsettings.json, and inject it into the controllers instead of 'new TsmsDBContext()' field initializers (12 controllers).

### issue-105 (medium) _Header.cshtml imports System.Web.Mvc
- category: mvc-migration
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_Header.cshtml
- lineNumber: 3
- description: The System.Web.Mvc namespace does not exist and the Razor compilation fails.
- remediation: Remove '@using System.Web' and '@using System.Web.Mvc' (the namespaces are not present) and keep '@using TSMS_Atp_2_Final_Project.Models.Com.Tsms' or move it to _ViewImports.cshtml.

### issue-106 (high) _Layout.cshtml uses Scripts.Render and Styles.Render
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_Layout.cshtml
- lineNumber: 16
- description: System.Web.Optimization does not exist, so the main layout does not compile.
- remediation: Remove '@using System.Web.Optimization' (line 1) and replace @Styles.Render('~/Bundles/css') (16) and @Scripts.Render('~/Bundles/js') (17) and @Scripts.Render('~/bundles/scripts') (18) with the WebOptimizer tag-helper links (<link href='/bundles/css'>, <script src='/bundles/js'>) or the individual files in the same order.

### issue-107 (high) _TSMSLayout.cshtml uses Scripts.Render
- category: system-web
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_TSMSLayout.cshtml
- lineNumber: 7
- description: System.Web.Optimization does not exist, so the login layout does not compile.
- remediation: Remove '@using System.Web.Optimization' (line 1) and replace @Scripts.Render('~/bundles/scripts') (7) with the WebOptimizer script link or the individual files.

## Dependencies
- upgradeable:
  - {"groupId": "EntityFramework", "artifactId": "EntityFramework", "currentVersion": "6.1.3"}
  - {"groupId": "Newtonsoft.Json", "artifactId": "Newtonsoft.Json", "currentVersion": "6.0.8"}
  - {"groupId": "bootstrap", "artifactId": "bootstrap", "currentVersion": "3.3.7"}
  - {"groupId": "jQuery", "artifactId": "jQuery", "currentVersion": "3.1.1"}
  - {"groupId": "jQuery.UI.Combined", "artifactId": "jQuery.UI.Combined", "currentVersion": "1.12.1"}
  - {"groupId": "Moment.js", "artifactId": "Moment.js", "currentVersion": "2.9.0"}
  - {"groupId": "Bootstrap.v3.Datetimepicker", "artifactId": "Bootstrap.v3.Datetimepicker", "currentVersion": "4.17.45"}

## Transformation summary
- updatesCompleted: 27
- updatesFailed: 2
- filesModified: 940
- successRate: 93
- description: Migrated the single ASP.NET MVC 5 / .NET Framework 4.5 project to an SDK-style ASP.NET Core MVC project on net10.0 (EF 6.5.1 kept): Program.cs, appsettings.json, wwwroot, cookie authentication with claims replacing the Session login, injected TsmsDBContext, IFormFile uploads, ViewBag instead of TempData for entity lists, plain script/style tags instead of bundles, and the legacy Global.asax, Web.config, App_Start, packages.config and packages folder were deleted. The project builds with 0 errors and 0 warnings and targets net10.0; the application starts without a database and serves the login page. There is no test project, so no tests ran; pages that read data, signing in and uploads were not run because no SQL Server is available here. Pre-existing gaps kept as they were: the exam layout links /Style and /Script files that were not in the old project either, and stored passwords are still plain text.

## Changes made
### Project converted to an SDK-style net10.0 web project
- filePath: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj (Line 4)
- severity: Critical
- category: mvc-migration
- impact: The old .NET Framework 4.5 project file (ProjectTypeGuids, HintPath references, Content/Compile lists) is replaced by a Microsoft.NET.Sdk.Web project with EntityFramework 6.5.1 and System.Data.SqlClient package references, so the application builds with dotnet build.
- issueIds: issue-1, issue-10, issue-13, issue-33
- originalCode: `<TargetFrameworkVersion>v4.5</TargetFrameworkVersion>`
- fixedCode: `<TargetFramework>net10.0</TargetFramework>`

### Old NuGet packages removed (MVC, Razor, WebPages, Web.Optimization, WebGrease, Antlr, SignalR, OWIN, Newtonsoft 6.0.8)
- filePath: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj (Line 13)
- severity: Critical
- category: package-compatibility
- impact: packages.config and the root packages folder are deleted; only EntityFramework 6.5.1 and System.Data.SqlClient remain as PackageReference items. ASP.NET Core supplies MVC and Razor, the client libraries live in wwwroot, and SignalR/OWIN had no use in the code.
- issueIds: issue-4, issue-5, issue-6, issue-7, issue-8, issue-9, issue-11, issue-12
- originalCode: `<package id="Microsoft.AspNet.Mvc" version="5.0.0" targetFramework="net45" />`
- fixedCode: `<PackageReference Include="EntityFramework" Version="6.5.1" />`

### Solution entry uses the SDK project type
- filePath: TSMS_Atp_2_Final_Project.sln (Line 6)
- severity: Medium
- category: mvc-migration
- impact: The solution lists the web project with the SDK-style project type GUID, so Visual Studio and dotnet open it as an SDK project.
- issueIds: issue-2
- originalCode: `Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = ...`
- fixedCode: `Project("{9A19103F-16F7-4668-BE54-9A1E7A4F7556}") = "TSMS_Atp_2_Final_Project"`

### Content, Scripts and fonts moved to wwwroot and served as static files
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 56)
- severity: High
- category: mvc-migration
- impact: Content, Scripts and fonts are now under wwwroot with the same relative paths, so every /Content, /Scripts and /fonts URL is unchanged. The upload folders wwwroot/Content/img/tsms/{vendor,admin,course,instructor,student} exist.
- issueIds: issue-3
- originalCode: `<Content Include="Content\..." /> in the old project file`
- fixedCode: `app.UseStaticFiles();`

### Connection string moved from Web.config to configuration
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 15)
- severity: High
- category: configuration
- impact: The connectionStrings section of Web.config is replaced by ConnectionStrings:TsmsDBContext in appsettings.json (the password is no longer in source: supply it with user secrets or ConnectionStrings__TsmsDBContext). Web.config, Web.Debug.config, Web.Release.config and their sections (appSettings, system.web, assemblyBinding) are deleted.
- issueIds: issue-14, issue-16, issue-17, issue-18, issue-21
- originalCode: `<connectionStrings><add name="TsmsDBContext" connectionString="..." /></connectionStrings>`
- fixedCode: `string connectionString = builder.Configuration.GetConnectionString("TsmsDBContext");`

### EF6 configuration in code and the context registered with dependency injection
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 25)
- severity: High
- category: data-access
- impact: The entityFramework section of Web.config is replaced by a code-based DbConfiguration (default connection factory and SqlProviderServices), the context takes the connection string in its constructor, and Program.cs registers it (scoped) so controllers get it by injection instead of new TsmsDBContext().
- issueIds: issue-15, issue-104
- originalCode: `<entityFramework><defaultConnectionFactory type="System.Data.Entity.Infrastructure.LocalDbConnectionFactory, EntityFramework">`
- fixedCode: `builder.Services.AddScoped(_ => new TsmsDBContext(connectionString));`

### Views/web.config replaced by _ViewImports.cshtml
- filePath: TSMS_Atp_2_Final_Project/Views/_ViewImports.cshtml (Line 4)
- severity: High
- category: mvc-migration
- impact: Namespaces and tag helpers for all views come from _ViewImports.cshtml. Views/web.config (Razor host, namespaces, BlockViewHandler) is deleted.
- issueIds: issue-19, issue-20
- originalCode: `<host factoryType="System.Web.Mvc.MvcWebRazorHostFactory" /> (Views/web.config)`
- fixedCode: `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`

### Global.asax, RouteConfig and OWIN startup moved to Program.cs
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 63)
- severity: Critical
- category: mvc-migration
- impact: Program.cs builds the host, sets the DBSeeder initializer, runs the warm-up query, registers the default route Home/Index/{id?} and the middleware. Global.asax(.cs), App_Start/RouteConfig.cs, App_Start/BundleConfig.cs and StartUp.cs (SignalR) are deleted; the .axd ignore route has no meaning on Kestrel.
- issueIds: issue-22, issue-23, issue-25, issue-26, issue-32
- originalCode: `routes.MapRoute(name: "Default", url: "{controller}/{action}/{id}", ...)`
- fixedCode: `pattern: "{controller=Home}/{action=Index}/{id?}");`

### EF6 database initializer and warm-up query kept at start-up
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 46)
- severity: High
- category: mvc-migration
- impact: DBSeeder still runs and db.Users.ToList() still creates the database at start when a connection string is configured.
- issueIds: issue-24
- originalCode: `Database.SetInitializer(new DBSeeder()); (Global.asax.cs)`
- fixedCode: `Database.SetInitializer(new DBSeeder());`

### Bundles ~/Bundles/css and ~/Bundles/js and ~/bundles/scripts replaced by plain tags in _Layout
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_Layout.cshtml (Line 24)
- severity: High
- category: system-web
- impact: System.Web.Optimization is gone. The same 9 style files and 14 + 3 script files are linked in the bundle order. ~/bundles/styles was not used by any view and is dropped; the wrong validator path of the old bundle now points to the existing Content/js/plugins/validator/validator.js. The partials are rendered with Html.PartialAsync.
- issueIds: issue-27, issue-28, issue-29, issue-30, issue-31, issue-106
- originalCode: `@Scripts.Render("~/Bundles/js")`
- fixedCode: `<script src="~/Content/js/plugins/jquery/jquery-2.2.4.js"></script>`

### _TSMSLayout bundle replaced by plain script tags
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_TSMSLayout.cshtml (Line 6)
- severity: High
- category: system-web
- impact: The login layout links Custom_Login.js, MyCustomFile.js and jquery-ui-1.12.1.js directly, in the old bundle order.
- issueIds: issue-107
- originalCode: `@Scripts.Render("~/bundles/scripts")`
- fixedCode: `<script src="~/Scripts/Custom_Login.js"></script>`

### Controllers moved to Microsoft.AspNetCore.Mvc
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs (Line 8)
- severity: High
- category: mvc-migration
- impact: All 12 controllers use Microsoft.AspNetCore.Mvc (and Rendering): HttpNotFound() became NotFound(), HttpStatusCodeResult became StatusCode((int)HttpStatusCode.X), System.Web.Caching usings were removed, and the DbContext is injected through the constructor (the Dispose overrides are gone because the container owns the context).
- issueIds: issue-34, issue-35, issue-36, issue-37, issue-38, issue-39, issue-40, issue-41, issue-42, issue-43, issue-44, issue-45
- originalCode: `using System.Web.Mvc;`
- fixedCode: `using Microsoft.AspNetCore.Mvc;`

### MyCustomFunctions is a static helper without System.Web
- filePath: TSMS_Atp_2_Final_Project/Models/Com/Tsms/MyCustomFunctions.cs (Line 14)
- severity: High
- category: mvc-migration
- impact: The class no longer derives from System.Web.Mvc.Controller; ValidateFile takes IFormFile and uses Length. MapPath(IWebHostEnvironment, virtualPath) and SaveFile(IFormFile, path) replace Server.MapPath and SaveAs.
- issueIds: issue-46, issue-71
- originalCode: `public class MyCustomFunctions : Controller`
- fixedCode: `public static class MyCustomFunctions`

### Session login gate replaced by cookie authentication and [Authorize]
- filePath: TSMS_Atp_2_Final_Project/Program.cs (Line 32)
- severity: High
- category: authentication
- impact: Every controller except HomeController carries [Authorize]; a request without a signed-in user is redirected to the login page at "/" (Home/Index), as the old OnActionExecuting did. The cookie lasts 20 minutes with sliding expiry like the old session. No role check was added: the old gate had none.
- issueIds: issue-47, issue-48, issue-49, issue-50, issue-51, issue-52, issue-53, issue-54, issue-55, issue-56, issue-57
- originalCode: `if (Session["Userid"] != null || Session["Password"] != null) base.OnActionExecuting(filterContext); else filterContext.Result = RedirectToAction("Index", "Home");`
- fixedCode: `.AddCookie(options =>`

### Login signs in with claims instead of Session objects
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs (Line 83)
- severity: Critical
- category: authentication
- impact: The user id, the user's level (as ClaimTypes.Role) and the UserDetail id are written as claims. The credential check (plain comparison with the stored value) and the admin/student redirect are unchanged.
- issueIds: issue-91, issue-102
- originalCode: `Session["CurrentUser"] = CurrentUser; Session["Userid"] = CurrentUser.UserId; Session["UserDetailid"] = userdetail.id;`
- fixedCode: `await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));`

### Logout signs the cookie out
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs (Line 53)
- severity: Critical
- category: authentication
- impact: Session.Clear/Abandon is replaced by SignOutAsync; the redirect to Home/Index is kept. UserDetail is read from the database by the claim instead of being kept in Session.
- issueIds: issue-92, issue-103
- originalCode: `Session.Clear(); Session.Abandon();`
- fixedCode: `await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);`

### Controllers read the user from claims (Session objects removed)
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs (Line 26)
- severity: High
- category: authentication
- impact: ClaimsPrincipalExtensions (GetUserId, GetLevel, GetUserDetailId, GetCurrentUser) give the old Session["CurrentUser"], Session["Userid"] and Session["UserDetailid"] values to TeachersExamController, StudentExamController and AdminController.
- issueIds: issue-93, issue-94, issue-95, issue-96
- originalCode: `(User)Session["CurrentUser"]`
- fixedCode: `get { return User.GetUserId(); }`

### Header and Batche views read UserDetail from the database
- filePath: TSMS_Atp_2_Final_Project/Views/Shared/_Header.cshtml (Line 5)
- severity: High
- category: authentication
- impact: _Header loads the signed-in user's UserDetail through an injected TsmsDBContext; the unused Session read in Batche/Index was removed. The System.Web usings of _Header are gone.
- issueIds: issue-97, issue-98, issue-105
- originalCode: `UserDetail UserDetail = Session["userdetail"] as UserDetail;`
- fixedCode: `UserDetail UserDetail = User.Identity.IsAuthenticated ? Db.UserDetails.Find(User.GetUserDetailId()) : null;`

### [Bind(Include=...)] and TryUpdateModel moved to the Core forms
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs (Line 118)
- severity: High
- category: mvc-migration
- impact: All Bind(Include="...") attributes became Bind("..."); TryUpdateModel(obj, string[]) became await TryUpdateModelAsync(obj, "", filter) in async actions. Bind lists and updated properties are unchanged.
- issueIds: issue-58, issue-59, issue-60, issue-61, issue-62, issue-63, issue-64, issue-65
- originalCode: `TryUpdateModel(olduser, new string[] { "password" });`
- fixedCode: `await TryUpdateModelAsync(olduser, "", m => new string[] { "password" }.Contains(m.PropertyName));`

### File uploads use IFormFile and wwwroot paths
- filePath: TSMS_Atp_2_Final_Project/Controllers/AdminController.cs (Line 172)
- severity: High
- category: system-web
- impact: HttpPostedFileBase became IFormFile, SaveAs became SaveFile, and Server.MapPath/Request.MapPath became MapPath(IWebHostEnvironment, ...) under wwwroot in Admin, Admins, Course, Instructor and Students controllers. The stored pic_path values ("~/Content/img/tsms/...") are unchanged. The Required check of the string pic_path property no longer fails when the file field has the same name.
- issueIds: issue-66, issue-67, issue-68, issue-69, issue-70
- originalCode: `pic_path.SaveAs(path);`
- fixedCode: `MyCustomFunctions.SaveFile(pic_path, path);`

### Entity lists passed to views in ViewBag instead of TempData
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs (Line 30)
- severity: High
- category: mvc-migration
- impact: TempData cannot hold entity lists or queries on ASP.NET Core. Admin, Batche, Course, Instructor and Students controllers use ViewBag, and the Manage, Batche/Index, Course/Index, Instructor/Index and Students/Index views read ViewBag.
- issueIds: issue-72, issue-73, issue-74, issue-75, issue-76
- originalCode: `TempData["studentassignbatches"] = db.Studentassignbatches.ToList();`
- fixedCode: `ViewBag.studentassignbatches = db.Studentassignbatches.ToList();`

### Views read the lists from ViewBag
- filePath: TSMS_Atp_2_Final_Project/Views/Batche/Index.cshtml (Line 54)
- severity: Medium
- category: mvc-migration
- impact: Same lists, now read from ViewBag in the five views.
- issueIds: issue-77, issue-78, issue-79, issue-80, issue-81
- originalCode: `TempData["studentassignbatches"] as IEnumerable<Studentassignbatche>`
- fixedCode: `ViewBag.studentassignbatches as IEnumerable<Studentassignbatche>`

### Batche JSON actions bind the JSON body
- filePath: TSMS_Atp_2_Final_Project/Controllers/BatcheController.cs (Line 49)
- severity: High
- category: mvc-migration
- impact: MyCustomFile.js posts application/json, so the two actions bind it with [FromBody]. JsonRequestBehavior is removed. Program.cs turns off camelCase (PropertyNamingPolicy = null) so the response names stay UserId, pic_path, fullname and so on.
- issueIds: issue-82, issue-83
- originalCode: `public JsonResult Getdata(string batchcode)`
- fixedCode: `public JsonResult Getdata([FromBody] BatchCodeRequest request)`

### Json calls without JsonRequestBehavior in TeachersExamController
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs (Line 124)
- severity: High
- category: mvc-migration
- impact: Json(x, JsonRequestBehavior.AllowGet) became Json(x) in GetCourses and GetStudents (both are [NonAction]).
- issueIds: issue-84, issue-85
- originalCode: `return Json(courses, JsonRequestBehavior.AllowGet);`
- fixedCode: `return Json(courses);`

### MyCustomFile.js reads ISO dates and uses absolute URLs
- filePath: TSMS_Atp_2_Final_Project/wwwroot/Scripts/MyCustomFile.js (Line 68)
- severity: Medium
- category: mvc-migration
- impact: ToJavaScriptDate accepts the ISO 8601 dates ASP.NET Core writes (and still the /Date()/ form); the Ajax URLs are /Batche/Getdata and /Batche/UserDetailsAsUserId; the image path gets a leading slash.
- issueIds: issue-86, issue-87
- originalCode: `var dt = new Date(parseFloat(results[1]));`
- fixedCode: `var dt = results ? new Date(parseFloat(results[1])) : new Date(value);`

### Posted form values read without Convert.ToInt32(StringValues)
- filePath: TSMS_Atp_2_Final_Project/Controllers/TeachersExamController.cs (Line 32)
- severity: High
- category: system-web
- impact: Convert.ToInt32(Request.Form[...]) (which fails on StringValues) is replaced by FormInt(key), and the values used in EF queries are read into locals before the lambdas (stuName, crsName, formExamId).
- issueIds: issue-88, issue-89, issue-90
- originalCode: `Convert.ToInt32(Request.Form["ExamId"])`
- fixedCode: `private int FormInt(string key)`

### View(viewName, masterName, model) replaced by the layout set in the view
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs (Line 41)
- severity: High
- category: mvc-migration
- impact: The login view sets Layout = "~/Views/Shared/_TSMSLayout.cshtml" itself; the controller returns View("Index") or View("Index", user).
- issueIds: issue-99, issue-100, issue-101
- originalCode: `return View("Index", "_TSMSLayout", user);`
- fixedCode: `return View("Index", user);`

## Changes not made
### Not needed: stored passwords stay plain text
- filePath: TSMS_Atp_2_Final_Project/Controllers/HomeController.cs
- severity: Critical
- category: authentication
- failureReason: Not needed: the sign-in compares the typed password with the stored value as before. Hashing would change the password format in the database and the check the old code made, which this migration must keep; no code fails on .NET 10 because of it.
- suggestedApproach: Plan a separate data migration that hashes the passwords in the Users table and move the check to ASP.NET Core Identity's PasswordHasher.
- issueIds: issue-102

### Started with no database: the login page and static files answer, pages that read data were not reached
- filePath: TSMS_Atp_2_Final_Project/Program.cs
- severity: Medium
- category: runtime-verification
- failureReason: No test project exists in the repository, so 0 tests ran, 0 passed and 0 failed. The application was started from a throwaway copy with every connection string emptied (ASPNETCORE_ENVIRONMENT=StartCheck, start-3.log): it ended 'start check: running' with no exception; GET / and GET /Home/Index answered 200 with the _TSMSLayout markup (title, script and stylesheet links, login form), GET /Admin and GET /Student answered 302 to the login page, and /Scripts/MyCustomFile.js and /Content/css/AdminLTE.css answered 200. It could not show signing in, the database seeding at start (skipped when no connection string is set), any page that reads data, the _Layout pages (header and sidebar read the user from the database), file uploads, or the JSON actions. The first start (start-1.log) failed only because the emptied connection string made the context constructor throw; the context now falls back to its own name like the old parameterless context. The machine's ASP.NET Core runtime is 10.0.14.
- suggestedApproach: Set ConnectionStrings:TsmsDBContext (user secrets or the ConnectionStrings__TsmsDBContext environment variable, including the SQL Server password that was removed from source), start the application against SQL Server, sign in with an admin and a student account and open each menu page, an upload and the Batche student list.
- issueIds: 

## Files changed
- Added: TSMS_Atp_2_Final_Project/Program.cs, appsettings.json, appsettings.Development.json, Views/_ViewImports.cshtml, Models/Com/Tsms/TsmsDbConfiguration.cs, TsmsDbContextFactory.cs, ClaimsPrincipalExtensions.cs, M-UPGRADE.md
- Rewritten: TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj (SDK style, net10.0), TSMS_Atp_2_Final_Project.sln (project type GUID)
- Modified: all 12 controllers, Models/Com/Tsms/MyCustomFunctions.cs, TsmsDBContext.cs and the other model files (System.Web using removed), Views/Shared/_Layout.cshtml, _TSMSLayout.cshtml, _Header.cshtml, Views/Home/Index.cshtml, Views/Batche/Index.cshtml, Views/Admin/Manage.cshtml, Views/Course/Index.cshtml, Views/Instructor/Index.cshtml, Views/Students/Index.cshtml, wwwroot/Scripts/MyCustomFile.js, README.md
- Moved: Content, Scripts and fonts into TSMS_Atp_2_Final_Project/wwwroot (same relative paths)
- Deleted: Global.asax, Global.asax.cs, StartUp.cs, App_Start/RouteConfig.cs, App_Start/BundleConfig.cs, Web.config, Web.Debug.config, Web.Release.config, Views/web.config, packages.config, TSMS_Atp_2_Final_Project.csproj.user, the root packages/ folder
- Kept as they were: the committed legacy bin/ and obj/ output of the old build, and Properties/AssemblyInfo.cs (GenerateAssemblyInfo is false)

## Build, tests and target
- The project compiles with compile_code (dotnet build TSMS_Atp_2_Final_Project/TSMS_Atp_2_Final_Project.csproj): 0 errors, 0 warnings. Razor views are compiled by that build.
- Nothing was left out of the compile.
- Tests: the repository has no test project, so 0 tests ran, 0 passed, 0 failed.
- Target check: the only project names net10.0 (check_target answered that the target holds).
- Start check: started from a throwaway copy with empty connection strings; it ended 'start check: running'; / and /Home/Index answered 200 with the login layout, /Admin and /Student answered 302 to the login page. Pages that read data, signing in and uploads were not run (no SQL Server here).
- Not compiled or tested here: anything that needs the SQL Server database.

## After the upgrade
- Set the SQL Server connection string: appsettings.json holds ConnectionStrings:TsmsDBContext without the password of the old Web.config. Supply the full value with user secrets or the ConnectionStrings__TsmsDBContext environment variable.
- System.Web.Mvc was replaced by Microsoft.AspNetCore.Mvc: HttpNotFound() -> NotFound(), HttpStatusCodeResult -> StatusCode((int)HttpStatusCode.X), [Bind(Include=...)] -> [Bind("...")], TryUpdateModel -> await TryUpdateModelAsync with a property filter, View(view, master, model) -> a Layout set in the view.
- Session -> cookie authentication: Session["Userid"], Session["CurrentUser"], Session["UserDetailid"] and Session["userdetail"] are now claims (name, role = user level, UserDetailid) read with ClaimsPrincipalExtensions, or a lookup of UserDetail by that id. Logout is SignOutAsync. The cookie lasts 20 minutes with sliding expiry like the old session; every controller except Home requires a signed-in user and redirects to / otherwise, and no role check was added.
- HttpPostedFileBase / Server.MapPath / Request.MapPath -> IFormFile / IWebHostEnvironment.WebRootPath (MyCustomFunctions.MapPath and SaveFile). Uploaded pictures are saved under wwwroot/Content/img/tsms/<kind>; the stored '~/Content/img/tsms/...' paths did not change.
- JsonRequestBehavior removed; JSON property names are kept as written in C# (PropertyNamingPolicy = null). JSON dates are now ISO 8601 instead of /Date()/, and MyCustomFile.js reads both.
- TempData no longer carries entity lists; the controllers pass them in ViewBag. System.Web.Optimization bundles were replaced by plain link/script tags in the same order; WebOptimizer can be added later for minification.
- Stored passwords are still compared as plain text, as before. Plan a data migration to hashed passwords (ASP.NET Core Identity PasswordHasher).
- TeachersExam/AssaignStudent|AssaignCourse and the exam views link /Style and /Script files that do not exist in the repository (also missing before); StudentExam/ExamDetail always redirected to Exam/Index because Session["Level"] was never set, and that is kept. InstructorController.Details no longer writes a debug line (Response.Write) in front of the page, because ASP.NET Core cannot write to the body before a view result.
- SignalR and OWIN (StartUp.cs) were removed because nothing used a hub; add ASP.NET Core SignalR if real-time features are wanted.
