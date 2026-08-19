using Microsoft.EntityFrameworkCore;
using IKCO.AfterSales.EntityFrameworkCore;
using IKCO.AfterSales.Domain.Parts;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IKCO.AfterSales.Web
{
    public class AfterSalesWebModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();

            context.Services.AddDbContext<AfterSalesDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString(AfterSalesDbProperties.ConnectionStringName));
            });
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var app = context.GetApplicationBuilder();
            var env = context.GetEnvironment();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}
