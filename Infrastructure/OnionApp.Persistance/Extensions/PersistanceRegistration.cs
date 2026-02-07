using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnionApp.Application.Contracts;
using OnionApp.Persistance.Concrete;
using OnionApp.Persistance.Context;

namespace OnionApp.Persistance.Extensions
{
    public static class PersistanceRegistration
    {
        public static void AddPersistanceService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString);
                options.UseLazyLoadingProxies();
            });

            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));// Burada içerisine gelen tipleri belirtmiyoruz, çünkü GenericRepository ve IRepository generic yapıda.
                                                                                   // Bundan dolay <> şeklinde tanımlıyoruz.
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}