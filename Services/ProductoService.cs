using ClosedXML.Excel;
using Mapster;
using Microsoft.EntityFrameworkCore;
using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Data.Contexts;
using POSCelulares.Entities;
using POSCelulares.Models.Producto;
using POSCelulares.Shared;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Text;

namespace POSCelulares.Services
{
    public class ProductoService(IProductoRepository productoRepository, PosDbContext context)
        : GenericService<int, SaveProductoDTO, ProductoDTO, Producto>(productoRepository), IProductoService
    {

        public override async Task<Result> AddAsync(SaveProductoDTO entity)
        {
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var producto = entity.Adapt<Producto>();

                // Generar SKU dentro de la transacción
                producto.SKU = await GenerarSkuAsync(producto.CategoriaId);

                context.Productos.Add(producto);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Result.Ok();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Result.Failure($"Error al crear producto: {ex.Message}");
            }
        }
        public async Task<Result<decimal>> GetProductsTotalValue()
        {
            var products = await GetAllAsync();

            if (!products.Success || products.Value == null)
                return Result<decimal>.Failure("No se pudo sacar las cuentas");

            var total = products.Value.Sum(p => p.Precio);

            return Result<decimal>.Ok(total);
        }
        private async Task<string> GenerarSkuAsync(int categoriaId)
        {
            // Contar productos actuales en la categoría
            int count = await context.Productos
            .Where(p => p.CategoriaId == categoriaId)
            .CountAsync();

            // Ejemplo de formato: CAT-002-0007
            return $"CAT-{categoriaId:D3}-{(count + 1):D4}";
        }
        public async Task<byte[]> GenerarReporteAsync(string formato)
        {
            var products = await GetAllAsync();

            if (formato.Equals("csv", StringComparison.OrdinalIgnoreCase))
            {
                var templateProduct = new ProductoDTO();

                var sb = new StringBuilder();

                // Generando cabecera
                foreach (var prop in templateProduct.GetType().GetProperties())
                {
                    if (prop.Name == "CategoriaId" || prop.Name == "NombreCategoria") continue;
                    sb.Append(prop.Name + ",");
                }
                // Salto de línea
                sb.AppendLine();

                //Datos
                foreach (var p in products.Value)
                {
                    sb.AppendLine($"{p.Id},{p.Marca},{p.Modelo},{p.SKU},{p.Precio},{p.IMEI},{p.Estado}");
                }

                var bytes = Encoding.UTF8.GetPreamble()
                                         .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                                         .ToArray();
                return bytes;
            }
            else if (formato.Equals("pdf", StringComparison.OrdinalIgnoreCase))
            {
                QuestPDF.Settings.License = LicenseType.Community;
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header()
                            .Text("Inventario de productos")
                            .AlignCenter()
                            .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);

                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(); //SKU
                                c.RelativeColumn(); //Marca
                                c.RelativeColumn(1.5f); //Modelo
                                c.RelativeColumn(); //Precio
                                c.RelativeColumn(); //Estado
                                c.RelativeColumn(1.5f); //IMEI
                            });
                            table.Header(header =>
                            {
                                header.Cell().BorderBottom(2).Padding(8).Text("SKU").FontSize(14);
                                header.Cell().BorderBottom(2).Padding(8).Text("Marca").FontSize(14);
                                header.Cell().BorderBottom(2).Padding(8).Text("Modelo").FontSize(14);
                                header.Cell().BorderBottom(2).Padding(8).Text("Precio").FontSize(14);
                                header.Cell().BorderBottom(2).Padding(8).Text("Estado").FontSize(14);
                                header.Cell().BorderBottom(2).Padding(8).Text("IMEI").FontSize(14);
                            });
                            if (products.Success && products.Value != null)
                            {
                                foreach (var p in products.Value)
                                {
                                    table.Cell().Text(p.SKU).Black();
                                    table.Cell().AlignCenter().Text(p.Marca);
                                    table.Cell().Text(p.Modelo);
                                    table.Cell().AlignRight().Text(p.Precio.ToString("C", CultureInfo.CreateSpecificCulture("es-DO")));
                                    table.Cell().AlignCenter().Text(p.Estado);
                                    table.Cell().AlignRight().Text(p.IMEI);
                                }
                            }
                            else
                            {
                                table.Cell().ExtendHorizontal().Text("No se encontraron productos");
                            }
                        });
                    });
                }).GeneratePdf();
                return pdf;
            }
            else
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Productos");

                // Cabeceras
                worksheet.Cell(1, 1).Value = "Id";
                worksheet.Cell(1, 2).Value = "Marca";
                worksheet.Cell(1, 3).Value = "Modelo";
                worksheet.Cell(1, 4).Value = "SKU";
                worksheet.Cell(1, 5).Value = "Precio";
                worksheet.Cell(1, 6).Value = "IMEI";
                worksheet.Cell(1, 7).Value = "Estado";

                // Datos
                int row = 2;
                foreach (var p in products.Value)
                {
                    worksheet.Cell(row, 1).Value = p.Id;
                    worksheet.Cell(row, 2).Value = p.Marca;
                    worksheet.Cell(row, 3).Value = p.Modelo;
                    worksheet.Cell(row, 4).Value = p.SKU;
                    worksheet.Cell(row, 5).Value = p.Precio;
                    worksheet.Cell(row, 6).Value = p.IMEI;
                    worksheet.Cell(row, 7).Value = p.Estado;
                    row++;
                }

                // Ajustar columnas
                worksheet.Columns().AdjustToContents();

                // Guardar en memoria
                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
        public async Task<Result<ICollection<ProductoDTO>>> GetProductsFilterBy(string filter)
        {
            var products = await base.GetAllAsync();

            if (!products.Success || products.Value == null)
                return Result<ICollection<ProductoDTO>>.Failure("No se encontraron resultados");

            var filteredProducts = products.Value?
                .Where(fp => fp.SKU.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                             fp.Marca.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                             fp.Modelo.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

            return Result<ICollection<ProductoDTO>>.Ok(filteredProducts.Adapt<ICollection<ProductoDTO>>());
        }
    }
}
