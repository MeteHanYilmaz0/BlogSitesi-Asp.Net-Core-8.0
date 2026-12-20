//using DataAccessLayer.Concrete;
//using EntityLayer.Concrete;
//using FluentAssertions.Common;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.Authorization;
//using Microsoft.Data.SqlClient;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();



////auth servisi benim eklediðim
//builder.Services.AddMvc(config =>
//{
//    var policy = new AuthorizationPolicyBuilder()
//					.RequireAuthenticatedUser()
//					.Build();
//config.Filters.Add(new AuthorizeFilter(policy));
//});



//builder.Services.AddSession();

//builder.Services.AddMvc();
////Auth olmadan yaptýðým iþlemlerde beni login urle geri döndürmesi için eklediðim metot
//builder.Services.AddAuthentication(
//    CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(x => { x.LoginPath = "/Login/Index"; }
//    );

//builder.Services.AddDbContext<Context>();

//builder.Services.AddIdentity<AppUser, AppRole>(x =>
//{
//    x.Password.RequireUppercase=false;
//    x.Password.RequireNonAlphanumeric=false;

//})
//	.AddEntityFrameworkStores<Context>();

//var app = builder.Build();



//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/ErrorPage/Errorr");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
//app.UseStatusCodePagesWithReExecute("/ErrorPage/Errorr","?code={0}");


//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseAuthentication();

//app.UseSession();

//app.UseRouting();

//app.UseAuthorization();


////app.MapControllerRoute(
////    name: "Admin",
////    pattern: "{area:exists}/{controller=Chart}/{action=CategoryChart}/{id?}");


//app.MapControllerRoute(
//  name: "Admin",
//  pattern: "{area:exists}/{controller=Category}/{action=Index}/{id?}");



//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");



//app.Run();
/*
using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(config =>
{
	var policy = new AuthorizationPolicyBuilder()
					.RequireAuthenticatedUser()
					.Build();
	config.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddSession();
builder.Services.AddMvc(config =>
{
	var policy = new AuthorizationPolicyBuilder()
					.RequireAuthenticatedUser()
					.Build();
	config.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.LoginPath = "/Login/Index"; // Kimlik doðrulama gerektiðinde yönlendirilecek URL
		options.AccessDeniedPath = "/Login/Index"; // Yetkisiz eriþimde yönlendirilecek URL
	});

builder.Services.AddDbContext<Context>();

builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
	options.Password.RequireUppercase = false; // Þifre büyük harf zorunluluðu kapatýldý
	options.Password.RequireNonAlphanumeric = false; // Þifre özel karakter zorunluluðu kapatýldý
})
	.AddEntityFrameworkStores<Context>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/ErrorPage/Errorr");
	app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/ErrorPage/Errorr", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.UseRouting();

app.MapControllerRoute(
	name: "Admin",
	pattern: "{area:exists}/{controller=Category}/{action=Index}/{id?}");

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();  */

using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(config =>
{
    var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
    config.Filters.Add(new AuthorizeFilter(policy));
});

// Session servisini ekle
builder.Services.AddSession();

// MVC yapýlandýrmasý
builder.Services.AddMvc(config =>
{
    var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
    config.Filters.Add(new AuthorizeFilter(policy));
});

// Cookie Authentication yapýlandýrmasý
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Kimlik doðrulama gerektiðinde yönlendirilecek URL
        options.AccessDeniedPath = "/Login/Index"; // Yetkisiz eriþimde yönlendirilecek URL
    });

// DbContext yapýlandýrmasý
builder.Services.AddDbContext<Context>();

// Identity yapýlandýrmasý
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.Password.RequireUppercase = false; // Þifre büyük harf zorunluluðu kapatýldý
    options.Password.RequireNonAlphanumeric = false; // Þifre özel karakter zorunluluðu kapatýldý
})
.AddEntityFrameworkStores<Context>();

// Cookie konfigürasyonu
builder.Services.ConfigureApplicationCookie(opts =>
{
    // Cookie settings
    opts.Cookie.HttpOnly = true;
    opts.ExpireTimeSpan = TimeSpan.FromMinutes(100);
    opts.AccessDeniedPath = new PathString("/Login/Index/");
    opts.LoginPath = "/Login/Index/";
    opts.SlidingExpiration = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/ErrorPage/Errorr");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/ErrorPage/Errorr", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Area yapýsý için yönlendirme
app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");



// Varsayýlan yönlendirme
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();


