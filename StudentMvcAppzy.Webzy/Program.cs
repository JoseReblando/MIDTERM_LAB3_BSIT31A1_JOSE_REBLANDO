using Microsoft.EntityFrameworkCore;
using StudentMvcAppzy.Datazy.Models;
using StudentMvcAppzy.Serviceszy;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// EF Core (SQLite) — note the filename studentszy.db
builder.Services.AddDbContext<StudentDbContextzy>(options =>
    options.UseSqlite("Data Source=../studentszy.db"));

// Register service
builder.Services.AddScoped<IStudentServicezy, StudentServicezy>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Make Studentszy controller the default page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Studentszy}/{action=Index}/{id?}");

app.Run();
