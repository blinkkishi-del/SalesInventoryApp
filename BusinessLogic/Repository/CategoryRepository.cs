using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class CategoryRepository
    {
        private readonly string connectionString =
        "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<CategoryModel> GetAll()
        {
            var categories = new List<CategoryModel>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetAllCategories", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new CategoryModel
                        {
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryName = reader["CategoryName"].ToString()
                        });
                    }
                }
            }
            return categories;
        }

        public void AddCategory(string categoryName)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddCategory", conn))
            {
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCategory(int categoryId, string newName)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("UpCategory", conn))
            {
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@CategoryName", newName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int categoryId)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("DelCategory", conn))
            {
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
