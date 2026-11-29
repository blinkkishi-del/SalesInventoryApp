using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class ProductOrderRepository
    {
        private readonly string connectionString =
    "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AddOrUpdate(OrderProductModel order, string cashier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddOrUpdateOrderProduct", conn))
            {
                cmd.Parameters.AddWithValue("@ProductName", order.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", order.Price);
                cmd.Parameters.AddWithValue("@Cashier", (object)cashier ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<OrderProductModel> GetAll(string cashier)
        {
            var orders = new List<OrderProductModel>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetOrderProducts", conn))
            {
                cmd.Parameters.AddWithValue("@Cashier", (object)cashier ?? DBNull.Value);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new OrderProductModel
                        {
                            ItemName = reader["ProductName"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Price = Convert.ToDecimal(reader["UnitPrice"]),
                            DiscountPercent = Convert.ToDecimal(reader["DiscountPercent"])
                        });
                    }
                }
            }
            return orders;
        }

        public void SetDiscount(string productName, decimal discountPercent, string cashier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("SetOrderProductDiscount", conn))
            {
                cmd.Parameters.AddWithValue("@ProductName", productName);
                cmd.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                cmd.Parameters.AddWithValue("@Cashier", (object)cashier ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(string productName, string cashier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("DelOrderProduct", conn))
            {
                cmd.Parameters.AddWithValue("@ProductName", productName);
                cmd.Parameters.AddWithValue("@Cashier", (object)cashier ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ClearAll(string cashier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("ClearOrderProducts", conn))
            {
                cmd.Parameters.AddWithValue("@Cashier", (object)cashier ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
