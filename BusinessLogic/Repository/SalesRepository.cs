using Microsoft.Data.SqlClient;
using System.Data;

namespace BusinessLogic.Repository
{
    public class SalesRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public string GetNextReceiptNo()
        {
            using var conn = new SqlConnection(connectionString);
            using var cmd = StoredProc.Create("GetNextReceiptNo", conn);
            conn.Open();
            object result = cmd.ExecuteScalar();
            long next = result == null || result == DBNull.Value ? 1L : Convert.ToInt64(result);
            return "INV-" + next.ToString("D6");
        }

        public DataTable GetSalesHistory(DateTime from, DateTime to, string cashier, string keyword)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetSalesHistory", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                cmd.Parameters.AddWithValue("@Cashier", string.IsNullOrEmpty(cashier) ? DBNull.Value : cashier);
                cmd.Parameters.AddWithValue("@Keyword", keyword ?? "");
                return StoredProc.Fill(cmd);
            }
        }

        public DataTable GetSoldItemsSummary(DateTime from, DateTime to)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetSoldItemsSummary", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                return StoredProc.Fill(cmd);
            }
        }

        public DataTable GetTopSelling(DateTime from, DateTime to)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetTopSelling", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                return StoredProc.Fill(cmd);
            }
        }

        public int GetSalesCountByDate(DateTime date)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetSalesCountByDate", conn))
            {
                cmd.Parameters.AddWithValue("@Date", date.Date);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DataTable GetRecentSales(int count)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetRecentSales", conn))
            {
                cmd.Parameters.AddWithValue("@Count", count);
                return StoredProc.Fill(cmd);
            }
        }

        public decimal GetOrderDiscountTotal(DateTime from, DateTime to)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetOrderDiscountTotal", conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetTotalSalesByDate(DateTime date)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetTotalSalesByDate", conn))
            {
                cmd.Parameters.AddWithValue("@Date", date.Date);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public string Checkout(DateTime salesDate, IEnumerable<(string ProductId, int Quantity, decimal Price, decimal DiscountAmount)> lines,
            string cashierUsername = null, decimal orderDiscountPercent = 0)
        {
            var items = lines.ToList();
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                decimal subtotal = items.Sum(l => l.Quantity * l.Price - l.DiscountAmount);
                decimal orderDiscount = Math.Round(subtotal * orderDiscountPercent / 100m, 2);
                decimal total = subtotal - orderDiscount;
                int salesId;
                string receiptNo;

                using (var sale = StoredProc.Create("AddSale", conn, tx))
                {
                    sale.Parameters.AddWithValue("@SalesDate", salesDate);
                    sale.Parameters.AddWithValue("@TotalAmount", total);
                    sale.Parameters.AddWithValue("@CashierUsername", (object)cashierUsername ?? DBNull.Value);
                    sale.Parameters.AddWithValue("@OrderDiscountPercent", orderDiscountPercent);
                    sale.Parameters.AddWithValue("@OrderDiscountAmount", orderDiscount);
                    using var reader = sale.ExecuteReader();
                    reader.Read();
                    salesId = Convert.ToInt32(reader["SalesId"]);
                    receiptNo = reader["ReceiptNo"].ToString();
                }

                foreach (var (productId, quantity, price, discountAmount) in items)
                {
                    using var detail = StoredProc.Create("AddSaleDetail", conn, tx);
                    detail.Parameters.AddWithValue("@SalesId", salesId);
                    detail.Parameters.AddWithValue("@ProductId", productId);
                    detail.Parameters.AddWithValue("@Quantity", quantity);
                    detail.Parameters.AddWithValue("@TotalPrice", quantity * price - discountAmount);
                    detail.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                    detail.ExecuteNonQuery();
                }

                // empty the cashier's cart with the sale, so the same cart can never be paid twice
                if (!string.IsNullOrEmpty(cashierUsername))
                {
                    using var clear = StoredProc.Create("ClearOrderProducts", conn, tx);
                    clear.Parameters.AddWithValue("@Cashier", cashierUsername);
                    clear.ExecuteNonQuery();
                }

                tx.Commit();
                return receiptNo;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public DataTable GetLast7DaysSales()
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetLast7DaysSales", conn))
            {
                return StoredProc.Fill(cmd);
            }
        }
    }
}
