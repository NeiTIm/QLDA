using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QLDuAnSolution.Application.Catalog.BaoCao;
using QLDuAnSolution.Application.Catalog.BaoCaoTienDo;
using QLDuAnSolution.Application.Catalog.ChiPhi;
using QLDuAnSolution.Application.Catalog.CongViec;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Application.Catalog.NhomPhatTrien;
using QLDuAnSolution.Application.Catalog.PhanCongCongViec;
using QLDuAnSolution.Application.Common;
using QLDuAnSolution.Application.System.User;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Constans;

using System.Net.Http.Headers;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<QLDuAnDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString(SystemConstans.MainConnectionString)));

// Đăng ký các dịch vụ
builder.Services.AddScoped<IBaoCaoTienDoService, BaoCaoTienDoService>();
builder.Services.AddScoped<IStorageService, FileStorageService>();
builder.Services.AddScoped<IPublicDuAnService, PublicDuAnService>();
builder.Services.AddScoped<IManageDuAnService, ManageDuAnService>();
builder.Services.AddScoped<IGiaiDoanService, GiaiDoanService>();
builder.Services.AddScoped<ICongViecService, CongViecService>();
builder.Services.AddScoped<INhomPhatTrienService, NhomPhatTrienService>();
builder.Services.AddScoped<IChiPhiService, ChiPhiService>();
builder.Services.AddScoped<INhanVienService, NhanVienService>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPhanCongCongViecService, PhanCongCongViecService>();




// Đăng ký HttpClient
builder.Services.AddHttpClient();  // Đăng ký HttpClient chung cho toàn ứng dụng



// Cấu hình TokenService
var issuer = builder.Configuration.GetValue<string>("Tokens:Issuer");
var signingKey = builder.Configuration.GetValue<string>("Tokens:Key");
builder.Services.AddSingleton<TokenService>(new TokenService(signingKey));

// Cấu hình xác thực JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Chỉ nên đặt true ở môi trường sản xuất
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = issuer,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ClockSkew = System.TimeSpan.Zero
    };
});

// Cấu hình Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Swagger DuAn Solution", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Nhập 'Bearer' [space] và token của bạn vào đây",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }, new string[] {}
        }
    });
});

// Cấu hình CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Swagger DuAn Solution V1");
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
