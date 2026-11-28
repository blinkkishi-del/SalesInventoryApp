using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class BrandRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<BrandModel> GetAll()
        {
            var brands = new List<BrandModel>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetAllBrands", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        brands.Add(new BrandModel
                        {
                            BrandId = Convert.ToInt32(reader["BrandId"]),
                            BrandName = reader["BrandName"].ToString()
                        });
                    }
                }
            }
            return brands;
        }

        public void AddBrand(string brandName)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddBrand", conn))
            {
                cmd.Parameters.AddWithValue("@BrandName", brandName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBrand(int brandId, string newName)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("UpBrand", conn))
            {
                cmd.Parameters.AddWithValue("@BrandId", brandId);
                cmd.Parameters.AddWithValue("@BrandName", newName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBrand(int brandId)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("DelBrand", conn))
            {
                cmd.Parameters.AddWithValue("@BrandId", brandId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
