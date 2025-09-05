using Microsoft.EntityFrameworkCore;
using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Data.Contexts;
using POSCelulares.Data.Repositories;

namespace POSCelulares.Data
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistenceLayer(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<PosDbContext>(options =>
            {
                if (configuration.GetValue<bool>("UseInMemoryDatabase"))
                {
                    options.UseInMemoryDatabase("PosDbInMemory");
                }
                else
                {
                    options.UseSqlServer(configuration.GetConnectionString("DevConnection"));
                }
            });

            services.AddTransient(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            services.AddTransient<IProductoRepository, ProductoRepository>();
            services.AddTransient<ICategoriaRepository, CategoriaRepository>();

            return services;
        }
    }
}
