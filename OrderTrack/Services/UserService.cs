using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using System;
using System.Data;

namespace OrderTrack.Services
{
    public class UserService
    {
        public DataRow Authenticate(string login)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                const string sql = @"SELECT u.user_id, u.full_name, u.password_salt, u.password_hash, r.role_name
                                     FROM users u
                                     JOIN roles r ON u.role_id = r.role_id
                                     WHERE u.login = @login AND u.is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table.Rows.Count > 0 ? table.Rows[0] : null;
                    }
                }
            }
        }

        public void RegisterUser(string login, string salt, string hash, string fullName, string email, int roleId, int departmentId)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("sp_register_user", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_login", login);
                    cmd.Parameters.AddWithValue("p_salt", salt);
                    cmd.Parameters.AddWithValue("p_hash", hash);
                    cmd.Parameters.AddWithValue("p_fullname", fullName);
                    cmd.Parameters.AddWithValue("p_email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("p_role_id", roleId);
                    cmd.Parameters.AddWithValue("p_dept_id", departmentId > 0 ? (object)departmentId : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
