using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Utilities.Constans;

namespace QLDuAnSolution.Backend
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }


        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<QLDuAnDBContext>(options =>
      options.UseSqlServer(Configuration.GetConnectionString(SystemConstans.MainConnectionString)));
            // Đăng ký dịch vụ
            services.AddScoped<IPublicDuAnService, PublicDuAnService>();

            // Đăng ký các dịch vụ khác
            services.AddControllersWithViews();

       
        }

            public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.UseSwagger();
          
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }

}
