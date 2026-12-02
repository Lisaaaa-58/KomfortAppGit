using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Komfort.App.Data
{
    public class Database
    {
        private readonly string connectionString;

        public Database(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>Строка подключения из appsettings.json рядом с программой.</summary>
        public static string ReadConnectionString()
        {
            string settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using (JsonDocument document = JsonDocument.Parse(File.ReadAllText(settingsPath)))
            {
                return document.RootElement.GetProperty("ConnectionString").GetString();
            }
        }

        private SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public List<ProductListItem> GetProducts()
        {
            const string productsQuery = @"
                SELECT p.product_id, p.product_article, p.product_name, p.product_min_partner_price,
                       t.product_type_name, m.material_type_name
                FROM product p
                JOIN product_type t ON t.product_type_id = p.product_type_id
                JOIN material_type m ON m.material_type_id = p.material_type_id
                ORDER BY t.product_type_name, p.product_name";
            const string hoursQuery = "SELECT product_id, production_hours FROM product_workshop";

            var hoursByProduct = new Dictionary<int, List<double>>();
            var products = new List<ProductListItem>();
            using (SqlConnection connection = OpenConnection())
            {
                using (var command = new SqlCommand(hoursQuery, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = reader.GetInt32(0);
                        if (!hoursByProduct.ContainsKey(productId))
                        {
                            hoursByProduct[productId] = new List<double>();
                        }
                        hoursByProduct[productId].Add((double)reader.GetDecimal(1));
                    }
                }
                using (var command = new SqlCommand(productsQuery, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = reader.GetInt32(0);
                        hoursByProduct.TryGetValue(productId, out List<double> hours);
                        products.Add(new ProductListItem
                        {
                            ProductId = productId,
                            Article = reader.GetInt64(1),
                            Name = reader.GetString(2),
                            MinPartnerPrice = ReadDecimal(reader, 3),
                            ProductTypeName = reader.GetString(4),
                            MaterialTypeName = reader.GetString(5),
                            ManufacturingTime = ManufacturingTimeCalculator.Calculate(
                                hours ?? new List<double>())
                        });
                    }
                }
            }
            return products;
        }

        public ProductRecord GetProduct(int productId)
        {
            const string query = @"
                SELECT product_id, product_article, product_name, product_type_id,
                       material_type_id, product_min_partner_price
                FROM product WHERE product_id = @id";
            using (SqlConnection connection = OpenConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    return new ProductRecord
                    {
                        ProductId = reader.GetInt32(0),
                        Article = reader.GetInt64(1),
                        Name = reader.GetString(2),
                        ProductTypeId = reader.GetInt32(3),
                        MaterialTypeId = reader.GetInt32(4),
                        MinPartnerPrice = ReadDecimal(reader, 5)
                    };
                }
            }
        }

        public List<LookupItem> GetProductTypes()
        {
            return ReadLookup(
                "SELECT product_type_id, product_type_name FROM product_type ORDER BY product_type_name");
        }

        public List<LookupItem> GetMaterialTypes()
        {
            return ReadLookup(
                "SELECT material_type_id, material_type_name FROM material_type ORDER BY material_type_name");
        }

        public void AddProduct(ProductRecord product)
        {
            const string query = @"
                INSERT INTO product (product_article, product_name, product_type_id,
                                     material_type_id, product_min_partner_price)
                VALUES (@article, @name, @typeId, @materialId, @price)";
            ExecuteProductCommand(query, product);
        }

        public void UpdateProduct(ProductRecord product)
        {
            const string query = @"
                UPDATE product
                SET product_article = @article, product_name = @name, product_type_id = @typeId,
                    material_type_id = @materialId, product_min_partner_price = @price
                WHERE product_id = @id";
            ExecuteProductCommand(query, product);
        }

        public List<WorkshopRow> GetProductWorkshops(int productId)
        {
            const string query = @"
                SELECT w.workshop_name, w.workshop_staff_count, pw.production_hours
                FROM product_workshop pw
                JOIN workshop w ON w.workshop_id = pw.workshop_id
                WHERE pw.product_id = @id
                ORDER BY w.workshop_name";
            var workshops = new List<WorkshopRow>();
            using (SqlConnection connection = OpenConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        workshops.Add(new WorkshopRow
                        {
                            WorkshopName = reader.GetString(0),
                            StaffCount = reader.GetInt32(1),
                            Hours = (double)reader.GetDecimal(2)
                        });
                    }
                }
            }
            return workshops;
        }

        private void ExecuteProductCommand(string query, ProductRecord product)
        {
            using (SqlConnection connection = OpenConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", product.ProductId);
                command.Parameters.AddWithValue("@article", product.Article);
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@typeId", product.ProductTypeId);
                command.Parameters.AddWithValue("@materialId", product.MaterialTypeId);
                command.Parameters.Add("@price", System.Data.SqlDbType.Decimal).Value = product.MinPartnerPrice;
                command.ExecuteNonQuery();
            }
        }

        private List<LookupItem> ReadLookup(string query)
        {
            var items = new List<LookupItem>();
            using (SqlConnection connection = OpenConnection())
            using (var command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return items;
        }

        private static decimal ReadDecimal(SqlDataReader reader, int ordinal)
        {
            return reader.GetDecimal(ordinal);
        }
    }
}
