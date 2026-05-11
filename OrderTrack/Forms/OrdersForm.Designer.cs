namespace OrderTrack.Forms
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.ComboBox cbStatusFilter;
        private System.Windows.Forms.ComboBox cbNewStatus;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewOrders = new System.Windows.Forms.DataGridView();
            cbStatusFilter = new System.Windows.Forms.ComboBox();
            cbNewStatus = new System.Windows.Forms.ComboBox();
            btnCreateOrder = new System.Windows.Forms.Button();
            btnChangeStatus = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            btnDetails = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewOrders)).BeginInit();
            SuspendLayout();
            dataGridViewOrders.Left = 12; dataGridViewOrders.Top = 52; dataGridViewOrders.Width = 1160; dataGridViewOrders.Height = 520; dataGridViewOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; dataGridViewOrders.MultiSelect = false;
            cbStatusFilter.Left = 12; cbStatusFilter.Top = 12; cbStatusFilter.Width = 140; cbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cbStatusFilter.SelectedIndexChanged += new System.EventHandler(cbStatusFilter_SelectedIndexChanged);
            btnCreateOrder.Text = "Создать заказ"; btnCreateOrder.Left = 170; btnCreateOrder.Top = 10; btnCreateOrder.Width = 135; btnCreateOrder.Click += new System.EventHandler(btnCreateOrder_Click);
            cbNewStatus.Left = 320; cbNewStatus.Top = 12; cbNewStatus.Width = 140;
            btnChangeStatus.Text = "Изменить статус"; btnChangeStatus.Left = 470; btnChangeStatus.Top = 10; btnChangeStatus.Width = 145; btnChangeStatus.Click += new System.EventHandler(btnChangeStatus_Click);
            btnDelete.Text = "Удалить"; btnDelete.Left = 625; btnDelete.Top = 10; btnDelete.Width = 100; btnDelete.Click += new System.EventHandler(btnDelete_Click);
            btnDetails.Text = "Позиции заказа"; btnDetails.Left = 735; btnDetails.Top = 10; btnDetails.Width = 130; btnDetails.Click += new System.EventHandler(btnDetails_Click);
            btnRefresh.Text = "Обновить"; btnRefresh.Left = 875; btnRefresh.Top = 10; btnRefresh.Width = 100; btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
            ClientSize = new System.Drawing.Size(1184, 591);
            Controls.AddRange(new System.Windows.Forms.Control[] { dataGridViewOrders, cbStatusFilter, cbNewStatus, btnCreateOrder, btnChangeStatus, btnDelete, btnDetails, btnRefresh });
            Text = "OrderTrack - Заказы"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(dataGridViewOrders)).EndInit();
            ResumeLayout(false);
        }
    }
}
