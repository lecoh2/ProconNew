using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProconApp.Infra.Data.Contexts;
using ProconApp.Infra.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Extensions
{
  
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEntityFramework(this IServiceCollection services,
            IConfiguration configuration)
        {
         

            services.AddDbContext<SqlServerContext>
                (options => options.UseSqlServer(configuration.GetConnectionString("ProconApp")));
            //injeção de dependencia do UniOfWor
            services.AddTransient<UnitOfWork>();
            return services;

        }
    }
}
