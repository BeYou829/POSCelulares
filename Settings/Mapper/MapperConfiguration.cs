using Mapster;
using POSCelulares.Entities;
using POSCelulares.Models.Categoria;

namespace POSCelulares.Settings.Mapper
{
    public static class MapperConfiguration
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Categoria, CategoriaDTO>.NewConfig();
            //TypeAdapterConfig<Employee, EmployeeDTO>
            //    .NewConfig()
            //    .Map(dto => dto.DepartmentName, entity => entity.Department.Name);
        }
    }
}
