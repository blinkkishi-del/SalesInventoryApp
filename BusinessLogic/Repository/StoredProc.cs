using Microsoft.Data.SqlClient;
using System.Data;

namespace BusinessLogic.Repository
{
    internal static class StoredProc
    {
        public static SqlCommand Create(string name, SqlConnection conn, SqlTransaction? tx = null)
            => new SqlCommand(name, conn, tx) { CommandType = CommandType.StoredProcedure };

        public static DataTable Fill(SqlCommand cmd)
        {
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }
    }
}
