using System;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

var builder = WebApplication.CreateBuilder(args);

// The connection string comes from appsettings.json / user secrets / the ConnectionStrings__TsmsDBContext environment variable
// (it replaces the connectionStrings section of the old Web.config).
string connectionString = builder.Configuration.GetConnectionString("TsmsDBContext");

// MVC. The old ASP.NET MVC serialized JSON with the property names as they are in the C# classes, so camelCase is switched off.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Entity Framework 6 context: one per request, and a factory for the exam controllers that open short-lived contexts.
builder.Services.AddScoped(_ => new TsmsDBContext(connectionString));
builder.Services.AddSingleton(_ => new TsmsDbContextFactory(connectionString));

// The Session based sign-in of the old application is replaced by cookie authentication. The old filter sent every request
// without a signed-in user to Home/Index, which is the login page at "/".
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/";
        options.AccessDeniedPath = "/";
        options.Cookie.HttpOnly = true;
        // The old ASP.NET session lasted 20 minutes from the last request.
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Global.asax Application_Start: the database seeder, then a first query that creates the database.
Database.SetInitializer(new DBSeeder());
if (!string.IsNullOrWhiteSpace(connectionString))
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<TsmsDBContext>();
        db.Users.ToList();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
