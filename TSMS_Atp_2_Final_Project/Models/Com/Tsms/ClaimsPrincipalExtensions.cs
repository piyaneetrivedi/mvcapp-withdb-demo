using System;
using System.Globalization;
using System.Security.Claims;

namespace TSMS_Atp_2_Final_Project.Models.Com.Tsms
{
    /// <summary>
    /// Reads the values the old Forms/Session login kept in Session (Userid, level of CurrentUser and UserDetailid)
    /// from the claims written to the authentication cookie at sign-in.
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Claim type that carries UserDetail.id of the signed-in user (old Session["UserDetailid"]).</summary>
        public const string UserDetailIdClaimType = "UserDetailid";

        /// <summary>The signed-in user's id (old Session["Userid"]).</summary>
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        /// <summary>The signed-in user's level, "admin", "Admin", "student" or "Student" (old CurrentUser.level).</summary>
        public static string GetLevel(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Role)?.Value;
        }

        /// <summary>UserDetail.id of the signed-in user (old Session["UserDetailid"]).</summary>
        public static int GetUserDetailId(this ClaimsPrincipal principal)
        {
            return int.Parse(principal.FindFirst(UserDetailIdClaimType).Value, CultureInfo.InvariantCulture);
        }

        /// <summary>The part of the old Session["CurrentUser"] object the controllers read: UserId and level.</summary>
        public static User GetCurrentUser(this ClaimsPrincipal principal)
        {
            return new User { UserId = principal.GetUserId(), level = principal.GetLevel() };
        }
    }
}
