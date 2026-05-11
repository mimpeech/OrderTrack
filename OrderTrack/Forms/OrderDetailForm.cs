using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using OrderTrack.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class OrderDetailForm : Form
    {
        private readonly int _orderId;
        private readonly OrderService _service = new OrderService();

        public OrderDetailForm(int orderId)
        {
            _orderId = orderId;
            InitializeComponent();
            LoadProducts();
            LoadItems();
        }

        private void LoadProducts()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var adapter = new MySqlDataAdapter("SELECT product_id, name FROM products WHERE is_active = 1 ORDER BY name", conn))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    cbProduct.DisplayMember = "name";
                    cbProduct.ValueMember = "product_id";
                    cbProduct.DataSource = table;
                }
            }
        }

        private void LoadItems()
        {
            dataGridViewItems.DataSource = _service.GetOrderItems(_orderId);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AddOrderItem(_orderId, Convert.ToInt32(cbProduct.SelectedValue), (int)numQty.Value, numDiscount.Value);
                MessageBox.Show("Позиция добавлена.");
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления позиции: {ex.Message}");
            }
        }
    }
}
