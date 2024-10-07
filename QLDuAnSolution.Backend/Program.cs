using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Application.Common;
using QLDuAnSolution.Application.System.User;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Constans;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
 options.UseSqlServer(builder.Configuration.GetConnectionString(SystemConstans.MainConnectionString)));
builder.Services.AddScoped<IStorageService, FileStorageService>();
builder.Services.AddScoped<IPublicDuAnService, PublicDuAnService>();
builder.Services.AddScoped<IManageDuAnService, ManageDuAnService>();

builder.Services.AddScoped<IUserService,UserService>();

builder.Services.AddControllersWithViews();
// Cấu hình Swagger
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Swagger DuAn Solution", Version = "v1" }));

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
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Swagger DuAn Solution V1");
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
