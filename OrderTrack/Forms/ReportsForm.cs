using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var ad = new MySqlDataAdapter("SELECT user_id, manager_name, department, total_orders, total_revenue, avg_order_value, unique_clients FROM v_manager_stats ORDER BY total_revenue DESC", conn))
                    {
                        var t = new DataTable(); ad.Fill(t); dataGridViewReports.DataSource = t;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadStats();
    }
}
