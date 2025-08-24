using POSCelulares.Abstractions.Interfaces.Services;

namespace POSCelulares.Services
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServicesLayer(this IServiceCollection services)
        {
            services.AddTransient(typeof(IGenericService<,,,>), typeof(GenericService<,,,>));
            services.AddTransient<IProductoService, ProductoService>();
            services.AddTransient<ICategoriaService, CategoriaService>();

            return services;
        }
    }
}
