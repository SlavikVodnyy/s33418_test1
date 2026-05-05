using APBD_TEST_TEMPLATE.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;

namespace APBD_TEST_TEMPLATE.Repositories
{
    public class ManufacturerRepository : IManufacturerRepository
    {
        private readonly string _connectionString;

        public ManufacturerRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Missing 'Default' connection string.");
        }
        public async Task<GetManufacturer?> GetManufacturer(int manufacturerId)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string name;
            await using (var command = new SqlCommand("""
                SELECT name FROM Makers WHERE id = @manufacturerId;
                """, connection))
            {
                command.Parameters.AddWithValue("@manufacturerId", manufacturerId);
                await using var manufacturerReader = await command.ExecuteReaderAsync();
                if (!await manufacturerReader.ReadAsync())
                {
                    return null;
                }


                name = manufacturerReader.GetString(0);
                manufacturerReader.Close();

                var productsById = new Dictionary<int, GetProduct>();

                await using (var productsCommand = new SqlCommand("""
                    SELECT p.id, p.name, p.description, p.stickerPrice, pt.id, pt.name 
                    FROM Products p
                    JOIN ProductTypes pt ON pt.id = p.ProductTypeId
                    JOIN Makers m ON p.MakerId = m.id
                    JOIN VendorProducts vp ON vp.productId = p.id
                    JOIN vendors v ON v.code = vp.VendorCode
                    WHERE p.id = @manufacturerId;
                    """, connection))
                {
                    productsCommand.Parameters.AddWithValue("@manufacturerId", manufacturerId);
                    await using var reader = await productsCommand.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var productId = reader.GetInt32(0);

                        if (!productsById.TryGetValue(productId, out var product))
                        {
                            product = new GetProduct
                            {
                                IdProduct = productId,
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                Price = reader.GetDecimal(3),
                                ProductType = new List<GetProductType>(),
                                Vendors = new List<GetVendors>()
                            };
                            productsById.Add(productId, product);



                            if (!reader.IsDBNull(4))
                            {
                                product.ProductType.Add(new GetProductType
                                {
                                    IdProductType = reader.GetInt32(4),
                                    Name = reader.GetString(5)
                                });
                            }
                            if (!reader.IsDBNull(5)) {
                                product.Vendors.Add(new GetVendors
                                {
                                    Code = reader.GetString(0),
                                    Name = reader.GetString(1),
                                    Amount = reader.GetInt32(2),
                                    PricePerUnit = reader.GetDecimal(3),
                                });
                            }
                        }
                        reader.Close();
                        
                    }
                }
                return new GetManufacturer
                {
                    Name = name,
                    Products = productsById.Values.ToList()
                };
               
            }

        }

    }
}
