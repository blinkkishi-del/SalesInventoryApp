using Microsoft.Data.SqlClient;
using System.Data;

namespace BusinessLogic.Repository
{
    public class StockAdjustmentRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public string SaveAdjustment(string productId, string action, int quantity,
                                     string reason, string remarks, string adjustedBy)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddStockAdjustment", conn))
            {
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@Reason", reason);
                cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(remarks) ? DBNull.Value : remarks);
                cmd.Parameters.AddWithValue("@AdjustedBy", (object)adjustedBy ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "";
            }
        }

        public DataTable GetHistory(DateTime from, DateTime to)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetStockAdjustmentHistory", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                return StoredProc.Fill(cmd);
            }
        }
    }
}
