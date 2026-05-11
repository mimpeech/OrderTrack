using OrderTrack.Infrastructure;
using OrderTrack.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class OrdersForm : Form
    {
        private readonly OrderService _service = new OrderService();

        public OrdersForm()
        {
            InitializeComponent();
            cbStatusFilter.Items.AddRange(new object[] { "", "new", "confirmed", "processing", "shipped", "delivered", "cancelled", "closed" });
            cbNewStatus.Items.AddRange(new object[] { "new", "confirmed", "processing", "shipped", "delivered", "cancelled", "closed" });
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dataGridViewOrders.DataSource = _service.GetOrders(cbStatusFilter.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private int GetSelectedOrderId()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0) throw new InvalidOperationException("Выберите заказ.");
            return Convert.ToInt32(dataGridViewOrders.SelectedRows[0].Cells["order_id"].Value);
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadOrders();
        private void cbStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadOrders();

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            using (var f = new NewOrderForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            try
            {
                var orderId = GetSelectedOrderId();
                if (string.IsNullOrWhiteSpace(cbNewStatus.Text))
                {
                    MessageBox.Show("Выберите новый статус.");
                    return;
                }
                _service.UpdateOrderStatus(orderId, cbNewStatus.Text);
                MessageBox.Show("Статус обновлен.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статуса: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var orderId = GetSelectedOrderId();
                if (MessageBox.Show($"Удалить заказ №{orderId}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
                _service.DeleteOrder(orderId);
                MessageBox.Show("Заказ удален.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new OrderDetailForm(GetSelectedOrderId()))
                {
                    f.ShowDialog();
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
