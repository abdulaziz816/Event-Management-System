using Campus.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CampusContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CampusEvents")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.Cookie.Name = "CampusLogin";
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Account}/{action=Login}/{id?}");
app.Run();
