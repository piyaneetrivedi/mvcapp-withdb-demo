using System;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    /// <summary>
    /// Shared base for every protected controller: per-request context, the
    /// session-scalar authentication guard, and the user/userdetail reload that
    /// feeds the layout (_Header) and views. Scalar session values only
    /// (Userid, UserDetailid) — entities are re-read from the context each request.
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected readonly TsmsDBContext db;
        protected readonly IWebHostEnvironment env;

        protected BaseController(TsmsDBContext context, IWebHostEnvironment webHostEnvironment)
        {
            db = context;
            env = webHostEnvironment;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string currentUserId = HttpContext.Session.GetString("Userid");
            if (string.IsNullOrEmpty(currentUserId))
            {
                filterContext.Result = RedirectToAction("Index", "Home");
                return;
            }

            User currentUser = db.Users.FirstOrDefault(u => u.UserId == currentUserId);
            if (currentUser == null)
            {
                HttpContext.Session.Clear();
                filterContext.Result = RedirectToAction("Index", "Home");
                return;
            }

            ViewBag.CurrentUser = currentUser;
            ViewBag.UserDetail = db.UserDetails.FirstOrDefault(d => d.UserId == currentUser.UserId);
            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// Maps a virtual path ("~/Content/img/tsms/x/y.jpg") to a physical path under wwwroot.
        /// </summary>
        internal string MapWebPath(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
            {
                return null;
            }
            string relative = virtualPath.TrimStart('~').TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(env.WebRootPath, relative);
        }

        /// <summary>
        /// Generates the stored image file name ("{guid}{extension}") for an uploaded file.
        /// </summary>
        internal static string NewImageFilename(IFormFile file)
        {
            if (file == null)
            {
                return null;
            }
            return Guid.NewGuid().ToString() + Path.GetFileName(file.FileName);
        }

        /// <summary>
        /// Maps a (folder, pic) pair to the physical path under wwwroot and ensures the directory exists.
        /// </summary>
        internal string MapImagePath(string folder, string pic)
        {
            string fullPath = Path.Combine(env.WebRootPath, "Content", "img", "tsms", folder, pic);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            return fullPath;
        }

        internal void WriteImage(IFormFile file, string fullPath)
        {
            using (var input = file.OpenReadStream())
            using (var output = new FileStream(fullPath, FileMode.Create))
            {
                input.CopyTo(output);
            }
        }

        /// <summary>
        /// The virtual path stored in the database ("~/Content/img/tsms/{folder}/{pic}").
        /// </summary>
        internal static string ImageVirtualPath(string folder, string pic)
        {
            return "~/Content/img/tsms/" + folder + "/" + pic;
        }

        internal void DeleteFile(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
            {
                return;
            }
            string fullPath = MapWebPath(virtualPath);
            if (!string.IsNullOrEmpty(fullPath) && System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        /// <summary>
        /// Returns null when the file is acceptable, otherwise the legacy error
        /// message ("Invalid File Type!" / "Max File Size Is 5 MB!").
        /// </summary>
        internal static string ValidateImage(IFormFile file, string[] allowedTypes, int maxSizeMb)
        {
            if (file == null)
            {
                return "Invalid File Type!";
            }
            string contentType = file.ContentType == null ? string.Empty : file.ContentType.ToLower();
            if (allowedTypes == null || !Array.Exists(allowedTypes, t => string.Equals(t, contentType, StringComparison.OrdinalIgnoreCase)))
            {
                return "Invalid File Type!";
            }
            if (file.Length > maxSizeMb * 1024 * 1024)
            {
                return "Max File Size Is 5 MB!";
            }
            return null;
        }
        /// <summary>
        /// Copies the given property names from <paramref name="source"/> onto
        /// <paramref name="target"/>. Replaces the classic TryUpdateModel with an
        /// include-property list.
        /// </summary>
        protected void CopyListedProperties(object target, object source, string[] propertyNames)
        {
            if (target == null || source == null)
            {
                return;
            }
            Type t = target.GetType();
            Type s = source.GetType();
            foreach (string name in propertyNames)
            {
                var tp = t.GetProperty(name);
                var sp = s.GetProperty(name);
                if (tp != null && sp != null && tp.CanWrite && sp.CanRead)
                {
                    tp.SetValue(target, sp.GetValue(source));
                }
            }
        }
    }
}
