using Model;
using Microsoft.Data.SqlClient;

namespace BusinessLogic.Repository
{
    public class UserRepository
    {
        private readonly string connectionString =
          "Server=KHARL2005\\SQLEXPRESS02;Initial Catalog=SALESINVENTORY;Trusted_Connection=True;TrustServerCertificate=True;";

        public UserModel GetByUsername(string username)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetUserByUsername", conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserModel
                        {
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                    }
                }
            }
            return null;
        }

        public List<string> GetUsernamesByRole(string role)
        {
            var usernames = new List<string>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetUsernamesByRole", conn))
            {
                cmd.Parameters.AddWithValue("@Role", role);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        usernames.Add(reader["Username"].ToString());
                }
            }
            return usernames;
        }

        public List<UserModel> GetAll()
        {
            var users = new List<UserModel>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("GetAllUsers", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new UserModel
                        {
                            Username = reader["Username"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Role = reader["Role"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return users;
        }

        public void AddUser(UserModel user)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("AddUser", conn))
            {
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(string username, bool isActive)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("SetUserActive", conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetPassword(string username, string passwordHash)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = StoredProc.Create("SetUserPassword", conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", passwordHash);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
