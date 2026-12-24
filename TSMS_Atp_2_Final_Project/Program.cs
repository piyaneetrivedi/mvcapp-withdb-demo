using System;
using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

var builder = WebApplication.CreateBuilder(args);

// MVC-only (Controllers, Views, no Razor Pages)
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // Old ASP.NET MVC serialized JSON with the property names as declared,
        // not camelCased. Keep that contract for the client-side JS.
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// EF 6 data layer (same provider and schema as the legacy app).
// The context stays on the legacy EntityFramework 6.5.x package (net10.0-compatible build)
// with the connection string from the new configuration.
var tsmsConnection = builder.Configuration.GetConnectionString("TsmsDBContext");
builder.Services.AddTransient<TsmsDBContext>(_ => new TsmsDBContext(tsmsConnection));

// Session: scalar values only (UserId, UserDetailid) serialized by the in-memory store
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".Tsms.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});

var app = builder.Build();

// Startup-time seeding (create schema if missing, seed only when empty).
// Only on Development, where CreateIfNotExists is safe by design.
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<TsmsDBContext>();
        db.Database.CreateIfNotExists();
        DBSeeder.Seed(db);
    }
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Keep the legacy URL contract: {controller}/{action}/{id?}, default Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
