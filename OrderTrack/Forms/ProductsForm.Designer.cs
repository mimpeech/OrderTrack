namespace OrderTrack.Forms
{
    partial class ProductsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewProducts;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtSku;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            dataGridViewProducts = new System.Windows.Forms.DataGridView(); txtName = new System.Windows.Forms.TextBox(); txtSku = new System.Windows.Forms.TextBox(); txtCategory = new System.Windows.Forms.TextBox();
            numPrice = new System.Windows.Forms.NumericUpDown(); numCost = new System.Windows.Forms.NumericUpDown(); numStock = new System.Windows.Forms.NumericUpDown(); chkActive = new System.Windows.Forms.CheckBox();
            btnAdd = new System.Windows.Forms.Button(); btnUpdate = new System.Windows.Forms.Button(); btnDelete = new System.Windows.Forms.Button(); btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewProducts)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(numPrice)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(numCost)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(numStock)).BeginInit(); SuspendLayout();
            txtName.Left = 12; txtName.Top = 12; txtName.Width = 180; txtSku.Left = 198; txtSku.Top = 12; txtSku.Width = 130; txtCategory.Left = 334; txtCategory.Top = 12; txtCategory.Width = 130;
            numPrice.Left = 470; numPrice.Top = 12; numPrice.Maximum = 100000000; numPrice.DecimalPlaces = 2; numCost.Left = 590; numCost.Top = 12; numCost.Maximum = 100000000; numCost.DecimalPlaces = 2;
            numStock.Left = 710; numStock.Top = 12; numStock.Maximum = 1000000; chkActive.Left = 810; chkActive.Top = 14; chkActive.Text = "Активен"; chkActive.Checked = true;
            btnAdd.Text = "Добавить"; btnAdd.Left = 900; btnAdd.Top = 10; btnAdd.Click += new System.EventHandler(btnAdd_Click);
            btnUpdate.Text = "Обновить"; btnUpdate.Left = 990; btnUpdate.Top = 10; btnUpdate.Click += new System.EventHandler(btnUpdate_Click);
            btnDelete.Text = "Удалить"; btnDelete.Left = 1080; btnDelete.Top = 10; btnDelete.Click += new System.EventHandler(btnDelete_Click);
            btnRefresh.Text = "Обновить таблицу"; btnRefresh.Left = 12; btnRefresh.Top = 42; btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
            dataGridViewProducts.Left = 12; dataGridViewProducts.Top = 76; dataGridViewProducts.Width = 1140; dataGridViewProducts.Height = 505; dataGridViewProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            ClientSize = new System.Drawing.Size(1164, 593); Text = "Товары (admin)"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Controls.AddRange(new System.Windows.Forms.Control[] { txtName, txtSku, txtCategory, numPrice, numCost, numStock, chkActive, btnAdd, btnUpdate, btnDelete, btnRefresh, dataGridViewProducts });
            ((System.ComponentModel.ISupportInitialize)(dataGridViewProducts)).EndInit(); ((System.ComponentModel.ISupportInitialize)(numPrice)).EndInit(); ((System.ComponentModel.ISupportInitialize)(numCost)).EndInit(); ((System.ComponentModel.ISupportInitialize)(numStock)).EndInit(); ResumeLayout(false);
        }
    }
}
