using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularLLaptop.Data;

namespace ModularLLaptop.Service
{
    public static class DependencyLaptopService
    {
        public static IServiceCollection AddLaptopModule(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<LaptopDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}
