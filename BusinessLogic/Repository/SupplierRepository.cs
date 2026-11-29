using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class SupplierRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AddSupplier(SupplierModel supplier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddSupplier", conn))
            {
                AddSupplierFields(cmd, supplier);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSupplier(SupplierModel supplier)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("UpSupplier", conn))
            {
                cmd.Parameters.AddWithValue("@SupplierId", supplier.SupplierId);
                AddSupplierFields(cmd, supplier);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddSupplierFields(SqlCommand cmd, SupplierModel supplier)
        {
            cmd.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
            cmd.Parameters.AddWithValue("@Address", supplier.Address ?? string.Empty);
            cmd.Parameters.AddWithValue("@ContactPerson", supplier.ContactPerson ?? string.Empty);
            cmd.Parameters.AddWithValue("@PhoneNumber", supplier.PhoneNumber ?? string.Empty);
            cmd.Parameters.AddWithValue("@EmailAddress", supplier.EmailAddress ?? string.Empty);
        }

        public void DeleteSupplier(string supplierId)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("DelSupplier", conn))
            {
                cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<SupplierModel> GetAll()
        {
            var suppliers = new List<SupplierModel>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetAllSuppliers", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new SupplierModel
                        {
                            SupplierId = reader["SupplierId"].ToString(),
                            SupplierName = reader["SupplierName"].ToString(),
                            Address = reader["Address"]?.ToString(),
                            ContactPerson = reader["ContactPerson"]?.ToString(),
                            PhoneNumber = reader["PhoneNumber"]?.ToString(),
                            EmailAddress = reader["EmailAddress"]?.ToString()
                        });
                    }
                }
            }
            return suppliers;
        }
    }
}
