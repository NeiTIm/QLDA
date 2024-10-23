using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.EF;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Application.Catalog.BaoCao;

var builder = WebApplication.CreateBuilder(args);


// Thêm d?ch v? DbContext
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QLDuAnDatabase")));

// Thêm các d?ch v? khác
builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddControllersWithViews();
// Thêm d?ch v? PublicDuAnService
builder.Services.AddScoped<IPublicDuAnService, PublicDuAnService>();

// Thêm d?ch v? NhanVienService
builder.Services.AddScoped<INhanVienService, NhanVienService>();

builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();
// Thêm d?ch v? session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Th?i gian timeout cho session
    options.Cookie.HttpOnly = true; // Ch? cho phép truy c?p cookie qua HTTP
    options.Cookie.IsEssential = true; // Cookie là c?n thi?t cho ?ng d?ng
});


builder.Services.AddHttpClient(); // Thêm d?ch v? HttpClient


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// S? d?ng session middleware
app.UseSession();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
