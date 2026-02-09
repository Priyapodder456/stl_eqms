using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EQMS.Hubs;
using EQMS.IOC;
using Microsoft.AspNetCore.Authentication.Cookies;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
var mvcBuilder = builder.Services.AddControllersWithViews();

//builder.Services.AddWebOptimizer(pipeline =>
//{
//    //pipeline.MinifyJsFiles("ScriptsNg/ChangeControl/RaiseCC/RaiseCCCtrl.js", "ScriptsNg/ChangeControl/RaiseCC/RaiseCCService.js");
//    pipeline.AddJavaScriptBundle("ScriptsNg/ChangeControl/RaiseCC/RaiseCCBundle.js", "ScriptsNg/ChangeControl/RaiseCC/RaiseCCCtrl.js", "ScriptsNg/ChangeControl/RaiseCC/RaiseCCService.js").MinifyJavaScript();
//});

if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
    //builder.Services.AddWebOptimizer(minifyJavaScript: false, minifyCss: false);
}

mvcBuilder.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    options.SerializerSettings.ContractResolver = null;
});


builder.Services.RegisterServiceInstance(builder.Configuration);

builder.Services.AddSignalR();


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(x => x.LoginPath = "/Security/Login/Index");


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1440);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
//app.UseWebOptimizer();
app.UseStaticFiles();
app.UseSession();

app.UseCookiePolicy(new CookiePolicyOptions()
{
    MinimumSameSitePolicy = SameSiteMode.Strict
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "MyArea",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationhub");

app.Run();
