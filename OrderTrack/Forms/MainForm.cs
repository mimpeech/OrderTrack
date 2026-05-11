using OrderTrack.Infrastructure;
using System;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            lblUser.Text = $"Пользователь: {AppSession.UserName} | Роль: {AppSession.RoleName}";
            ApplyRoleUi();
        }

        private void ApplyRoleUi()
        {
            var role = (AppSession.RoleName ?? string.Empty).ToLowerInvariant();
            btnOrders.Visible = role == "admin" || role == "manager";
            btnClients.Visible = role == "admin" || role == "manager";
            btnProducts.Visible = role == "admin";
            btnUsers.Visible = role == "admin";
            btnReports.Visible = role == "admin" || role == "analyst";
        }

        private void btnOrders_Click(object sender, EventArgs e) => new OrdersForm().ShowDialog();
        private void btnClients_Click(object sender, EventArgs e) => new ClientsForm().ShowDialog();
        private void btnProducts_Click(object sender, EventArgs e) => new ProductsForm().ShowDialog();
        private void btnUsers_Click(object sender, EventArgs e) => new UsersForm().ShowDialog();
        private void btnReports_Click(object sender, EventArgs e) => new ReportsForm().ShowDialog();

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
