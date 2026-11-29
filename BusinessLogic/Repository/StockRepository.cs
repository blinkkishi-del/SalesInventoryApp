using Microsoft.Data.SqlClient;
using System.Data;

namespace BusinessLogic.Repository
{
    public class StockRepository
    {
        private readonly string connectionString =
        "Server=DESKTOP-SMD1DHH;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public DataTable GetInventoryList(int lowStockThreshold, bool criticalOnly)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetInventoryList", conn))
            {
                cmd.Parameters.AddWithValue("@LowStockThreshold", lowStockThreshold);
                cmd.Parameters.AddWithValue("@CriticalOnly", criticalOnly);
                return StoredProc.Fill(cmd);
            }
        }

        public DataTable GetRecentMovements(int count)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetRecentStockMovements", conn))
            {
                cmd.Parameters.AddWithValue("@Count", count);
                return StoredProc.Fill(cmd);
            }
        }
    }
}
