using Mapster;
using MapsterMapper;
using POSCelulares.Settings.Mapper;

namespace POSCelulares.Settings
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            MapperConfiguration.RegisterMappings();

            var config = TypeAdapterConfig.GlobalSettings;
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}
