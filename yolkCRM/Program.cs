using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using yolkCRM.Helper;
using yolkCRM.IService;
using yolkCRM.Models.Context;
using yolkCRM.Service;

namespace yolkCRM
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<YolkTPEContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<ICommonService, CommonService>();
            builder.Services.AddScoped<JwtHelper>();
            builder.Services
                .AddAuthentication("Bearer")
                .AddScheme<AuthenticationSchemeOptions, JwtAuthenticationHandler>("Bearer", null);
            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Login}/{id?}");
            app.MapControllers();

            app.Run();
        }
    }
}
