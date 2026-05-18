using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityGame.Data;

namespace UnityGame.Service
{
    public static class DependencyPlayerService
    {
        public static IServiceCollection AddPlayerModule(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<UnityGameDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}
