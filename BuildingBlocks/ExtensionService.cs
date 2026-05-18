using Microsoft.Extensions.DependencyInjection;
using ModularLLaptop.Service;
using ModularProduct.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks
{
    public static class ExtensionService
    {
        public static IServiceCollection AddModuleServices(this IServiceCollection services)
        {
            services.AddScoped<ProductService>();
            services.AddScoped<LaptopService>();
  

            return services;
        }
    }
}
