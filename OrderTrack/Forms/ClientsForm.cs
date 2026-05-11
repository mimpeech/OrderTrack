using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class ClientsForm : Form
    {
        public ClientsForm()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients(string search = null)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    var sql = "SELECT client_id, full_name, company, phone, email, client_type, registered_at FROM clients";
                    if (!string.IsNullOrWhiteSpace(search)) sql += " WHERE full_name LIKE @s OR company LIKE @s OR phone LIKE @s OR email LIKE @s";
                    sql += " ORDER BY full_name";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                        using (var ad = new MySqlDataAdapter(cmd))
                        {
                            var t = new DataTable(); ad.Fill(t); dataGridViewClients.DataSource = t;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadClients(txtSearch.Text.Trim());
        private void btnRefresh_Click(object sender, EventArgs e) => LoadClients();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "INSERT INTO clients(full_name,company,phone,email,client_type) VALUES(@full,@company,@phone,@email,@type)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@full", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@company", string.IsNullOrWhiteSpace(txtCompany.Text) ? (object)DBNull.Value : txtCompany.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@type", cbClientType.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadClients();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка добавления: {ex.Message}"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0) return;
            try
            {
                var id = Convert.ToInt32(dataGridViewClients.SelectedRows[0].Cells["client_id"].Value);
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE clients SET full_name=@full, company=@company, phone=@phone, email=@email, client_type=@type WHERE client_id=@id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@full", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@company", string.IsNullOrWhiteSpace(txtCompany.Text) ? (object)DBNull.Value : txtCompany.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@type", cbClientType.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadClients();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка обновления: {ex.Message}"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count == 0) return;
            var id = Convert.ToInt32(dataGridViewClients.SelectedRows[0].Cells["client_id"].Value);
            if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM clients WHERE client_id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadClients();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка удаления: {ex.Message}"); }
        }
    }
}
