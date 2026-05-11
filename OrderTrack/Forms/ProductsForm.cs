using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using System;
using System.Data;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var ad = new MySqlDataAdapter("SELECT product_id, name, sku, category, price, cost_price, stock_qty, is_active FROM products ORDER BY name", conn))
                    {
                        var t = new DataTable(); ad.Fill(t); dataGridViewProducts.DataSource = t;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadProducts();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "INSERT INTO products(name, sku, category, price, cost_price, stock_qty, is_active) VALUES(@name,@sku,@cat,@price,@cost,@qty,@active)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@sku", txtSku.Text.Trim());
                        cmd.Parameters.AddWithValue("@cat", txtCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", numPrice.Value);
                        cmd.Parameters.AddWithValue("@cost", numCost.Value);
                        cmd.Parameters.AddWithValue("@qty", (int)numStock.Value);
                        cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0) return;
            var id = Convert.ToInt32(dataGridViewProducts.SelectedRows[0].Cells["product_id"].Value);
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE products SET name=@name, sku=@sku, category=@cat, price=@price, cost_price=@cost, stock_qty=@qty, is_active=@active WHERE product_id=@id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@sku", txtSku.Text.Trim());
                        cmd.Parameters.AddWithValue("@cat", txtCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", numPrice.Value);
                        cmd.Parameters.AddWithValue("@cost", numCost.Value);
                        cmd.Parameters.AddWithValue("@qty", (int)numStock.Value);
                        cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0) return;
            var id = Convert.ToInt32(dataGridViewProducts.SelectedRows[0].Cells["product_id"].Value);
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM products WHERE product_id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
