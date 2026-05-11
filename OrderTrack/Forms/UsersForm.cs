using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using OrderTrack.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class UsersForm : Form
    {
        private readonly UserService _userService = new UserService();

        public UsersForm()
        {
            InitializeComponent();
            LoadRoles();
            LoadDepartments();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                const string sql = @"SELECT u.user_id, u.login, u.full_name, u.email, r.role_name, d.name AS department, u.is_active, u.created_at
                                     FROM users u JOIN roles r ON u.role_id=r.role_id LEFT JOIN departments d ON u.department_id=d.department_id ORDER BY u.user_id DESC";
                using (var ad = new MySqlDataAdapter(sql, conn))
                {
                    var t = new DataTable(); ad.Fill(t); dataGridViewUsers.DataSource = t;
                }
            }
        }

        private void LoadRoles()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var ad = new MySqlDataAdapter("SELECT role_id, role_name FROM roles ORDER BY role_name", conn))
                {
                    var t = new DataTable(); ad.Fill(t); cbRole.DisplayMember = "role_name"; cbRole.ValueMember = "role_id"; cbRole.DataSource = t;
                }
            }
        }

        private void LoadDepartments()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var ad = new MySqlDataAdapter("SELECT department_id, name FROM departments ORDER BY name", conn))
                {
                    var t = new DataTable(); ad.Fill(t); cbDept.DisplayMember = "name"; cbDept.ValueMember = "department_id"; cbDept.DataSource = t;
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                var salt = PasswordHelper.GenerateSalt();
                var hash = PasswordHelper.HashPassword(txtPassword.Text, salt);
                _userService.RegisterUser(txtLogin.Text.Trim(), salt, hash, txtFullName.Text.Trim(), txtEmail.Text.Trim(), Convert.ToInt32(cbRole.SelectedValue), Convert.ToInt32(cbDept.SelectedValue));
                MessageBox.Show("Пользователь зарегистрирован.");
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка регистрации: {ex.Message}"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0) return;
            var id = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["user_id"].Value);
            if (MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE user_id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка удаления: {ex.Message}"); }
        }

        private void btnSetActive_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0) return;
            var id = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["user_id"].Value);
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("UPDATE users SET is_active=@active WHERE user_id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@active", chkIsActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка обновления: {ex.Message}"); }
        }
    }
}
