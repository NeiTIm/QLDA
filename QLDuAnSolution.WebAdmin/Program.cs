using Microsoft.AspNetCore.Authentication.Cookies;

using System.Net;
using System.Net.Security;

var builder = WebApplication.CreateBuilder(args);

// Register HttpClient services
builder.Services.AddHttpClient();

// Disable SSL certificate validation temporarily (development only)
if (builder.Environment.IsDevelopment())
{
    ServicePointManager.ServerCertificateValidationCallback =
        new RemoteCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true);
}

// Register services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Session timeout
});

// Add HttpContextAccessor for session management
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Register ApiClient for TaiKhoan
//builder.Services.AddTransient<ITaiKhoanApiClient, TaiKhoanApiClient>();

// Authentication configuration (Cookie-based)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";  // Path for login
        options.AccessDeniedPath = "/User/Forbidden/";  // Path for access denied
    });

// Add controllers and views
builder.Services.AddControllersWithViews();

// Add Razor Pages support
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline for production and development environments
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();  // Enable HSTS for production
}

app.UseHttpsRedirection();
app.UseStaticFiles();  // Serve static files

app.UseRouting();  // Use routing middleware

app.UseAuthentication();  // Enable authentication middleware
app.UseAuthorization();  // Enable authorization middleware

// Configure the default route for the application
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Run the application
app.Run();
