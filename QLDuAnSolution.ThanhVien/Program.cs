using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Data.EF;

var builder = WebApplication.CreateBuilder(args);
// Thêm dịch vụ DbContext
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QLDuAnDatabase")));

// Add services to the container.
builder.Services.AddControllersWithViews();
// Thêm dịch vụ NhanVienService
builder.Services.AddScoped<INhanVienService, NhanVienService>();


// Thêm dịch vụ session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Thời gian timeout cho session
    options.Cookie.HttpOnly = true; // Chỉ cho phép truy cập cookie qua HTTP
    options.Cookie.IsEssential = true; // Cookie là cần thiết cho ứng dụng
});


builder.Services.AddHttpClient(); // Thêm dịch vụ HttpClient


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Sử dụng session middleware
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
   pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
