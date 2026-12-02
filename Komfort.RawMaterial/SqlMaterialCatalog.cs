using System;
using Microsoft.Data.SqlClient;

namespace Komfort.RawMaterial
{
    /// <summary>Читает коэффициенты и проценты потерь из SQL Server.</summary>
    public class SqlMaterialCatalog : IMaterialCatalog
    {
        private readonly string connectionString;

        public SqlMaterialCatalog(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public double? GetProductTypeCoefficient(int productTypeId)
        {
            return ReadValue(
                "SELECT product_type_coefficient FROM product_type WHERE product_type_id = @id",
                productTypeId);
        }

        public double? GetMaterialLossPercent(int materialTypeId)
        {
            return ReadValue(
                "SELECT material_loss_percent FROM material_type WHERE material_type_id = @id",
                materialTypeId);
        }

        private double? ReadValue(string query, int identifier)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", identifier);
                connection.Open();
                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    return null;
                }
                return Convert.ToDouble(result);
            }
        }
    }
}
