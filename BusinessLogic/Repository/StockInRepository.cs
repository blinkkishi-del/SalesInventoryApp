using Microsoft.Data.SqlClient;
using Model;
using System.Data;

namespace BusinessLogic.Repository
{
    public class StockInRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";
        public string SaveStockIn(string supplierId, string stockInBy, IEnumerable<StockInLineModel> lines)
        {
            var items = lines.ToList();
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                string referenceNo;
                using (var next = StoredProc.Create("GetNextStockInReferenceNo", conn, tx))
                    referenceNo = next.ExecuteScalar()?.ToString() ?? "";

                foreach (var line in items)
                {
                    using var cmd = StoredProc.Create("AddStockInLine", conn, tx);
                    cmd.Parameters.AddWithValue("@ReferenceNo", referenceNo);
                    cmd.Parameters.AddWithValue("@ProductId", line.ProductId);
                    cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                    cmd.Parameters.AddWithValue("@Quantity", line.Quantity);
                    cmd.Parameters.AddWithValue("@StockInBy", (object)stockInBy ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return referenceNo;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public DataTable GetHistory(DateTime from, DateTime to)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetStockInHistory", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                return StoredProc.Fill(cmd);
            }
        }
    }
}
