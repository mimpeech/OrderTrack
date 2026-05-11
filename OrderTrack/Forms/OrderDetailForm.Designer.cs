namespace OrderTrack.Forms
{
    partial class OrderDetailForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewItems;
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewItems = new System.Windows.Forms.DataGridView();
            cbProduct = new System.Windows.Forms.ComboBox();
            numQty = new System.Windows.Forms.NumericUpDown();
            numDiscount = new System.Windows.Forms.NumericUpDown();
            btnAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numDiscount)).BeginInit();
            SuspendLayout();
            dataGridViewItems.Left = 12; dataGridViewItems.Top = 54; dataGridViewItems.Width = 860; dataGridViewItems.Height = 380;
            cbProduct.Left = 12; cbProduct.Top = 14; cbProduct.Width = 340;
            numQty.Left = 360; numQty.Top = 14; numQty.Width = 80; numQty.Minimum = 1; numQty.Maximum = 1000; numQty.Value = 1;
            numDiscount.Left = 450; numDiscount.Top = 14; numDiscount.Width = 80; numDiscount.Minimum = 0; numDiscount.Maximum = 100;
            btnAdd.Text = "Добавить товар"; btnAdd.Left = 540; btnAdd.Top = 12; btnAdd.Width = 130; btnAdd.Click += new System.EventHandler(btnAdd_Click);
            ClientSize = new System.Drawing.Size(884, 450);
            Controls.AddRange(new System.Windows.Forms.Control[] { dataGridViewItems, cbProduct, numQty, numDiscount, btnAdd });
            Text = "Позиции заказа"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(dataGridViewItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numDiscount)).EndInit();
            ResumeLayout(false);
        }
    }
}
