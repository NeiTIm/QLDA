using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Data.EF;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QLDuAnDatabase")));

// Add services to the container.
builder.Services.AddControllersWithViews();
// Thêm d?ch v? NhanVienService
builder.Services.AddScoped<INhanVienService, NhanVienService>();


// Thêm d?ch v? session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Th?i gian timeout cho session
    options.Cookie.HttpOnly = true; // Ch? cho phép truy c?p cookie qua HTTP
    options.Cookie.IsEssential = true; // Cookie là c?n thi?t cho ?ng d?ng
});
builder.Services.AddHttpClient(); // Thêm d?ch v? HttpClient
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
   pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
