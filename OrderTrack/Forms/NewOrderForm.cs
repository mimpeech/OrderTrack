using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using OrderTrack.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class NewOrderForm : Form
    {
        private readonly OrderService _service = new OrderService();

        public NewOrderForm()
        {
            InitializeComponent();
            LoadClients();
            cbPayment.Items.AddRange(new object[] { "card", "transfer", "online", "cash" });
        }

        private void LoadClients()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var adapter = new MySqlDataAdapter("SELECT client_id, full_name FROM clients ORDER BY full_name", conn))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    cbClient.DisplayMember = "full_name";
                    cbClient.ValueMember = "client_id";
                    cbClient.DataSource = table;
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                var newId = _service.CreateOrder(
                    Convert.ToInt32(cbClient.SelectedValue),
                    AppSession.UserId,
                    cbPayment.Text,
                    txtAddress.Text.Trim(),
                    txtNotes.Text.Trim());

                MessageBox.Show($"Заказ №{newId} создан.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
