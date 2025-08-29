using Mapster;
using POSCelulares.Entities;
using POSCelulares.Models.Categoria;
using POSCelulares.Models.Producto;

namespace POSCelulares.Settings.Mapper
{
    public static class MapperConfiguration
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Categoria, CategoriaDTO>.NewConfig();

            TypeAdapterConfig<Producto, ProductoDTO>
                .NewConfig()
                .Map(dest => dest.Estado, src => src.Estado.ToString())  // Enum → string
                .Map(dest => dest.NombreCategoria, src => src.Categoria.Nombre);

            TypeAdapterConfig<SaveProductoDTO, Producto>.NewConfig();
            TypeAdapterConfig<Producto, SaveProductoDTO>.NewConfig();

        }
    }
}
