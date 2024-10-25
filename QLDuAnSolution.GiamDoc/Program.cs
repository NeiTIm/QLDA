using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.EF;

var builder = WebApplication.CreateBuilder(args);
// Thêm d?ch v? DbContext
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QLDuAnDatabase")));
builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider(); // Thêm dòng này

builder.Services.AddSession(); // Thêm d?ch v? Session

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

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DuAn}/{action=Index}/{id?}");

app.Run();
