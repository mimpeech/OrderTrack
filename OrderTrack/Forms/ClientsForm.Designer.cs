namespace OrderTrack.Forms
{
    partial class ClientsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewClients;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cbClientType;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            dataGridViewClients = new System.Windows.Forms.DataGridView(); txtSearch = new System.Windows.Forms.TextBox(); btnSearch = new System.Windows.Forms.Button();
            txtFullName = new System.Windows.Forms.TextBox(); txtCompany = new System.Windows.Forms.TextBox(); txtPhone = new System.Windows.Forms.TextBox(); txtEmail = new System.Windows.Forms.TextBox();
            cbClientType = new System.Windows.Forms.ComboBox(); btnAdd = new System.Windows.Forms.Button(); btnUpdate = new System.Windows.Forms.Button(); btnDelete = new System.Windows.Forms.Button(); btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewClients)).BeginInit(); SuspendLayout();
            txtSearch.Left = 12; txtSearch.Top = 12; txtSearch.Width = 250; btnSearch.Text = "Поиск"; btnSearch.Left = 270; btnSearch.Top = 10; btnSearch.Click += new System.EventHandler(btnSearch_Click);
            txtFullName.Left = 12; txtFullName.Top = 45; txtFullName.Width = 180; txtCompany.Left = 198; txtCompany.Top = 45; txtCompany.Width = 180; txtPhone.Left = 384; txtPhone.Top = 45; txtPhone.Width = 150; txtEmail.Left = 540; txtEmail.Top = 45; txtEmail.Width = 180;
            cbClientType.Left = 726; cbClientType.Top = 45; cbClientType.Width = 120; cbClientType.Items.AddRange(new object[] { "retail", "wholesale", "vip" });
            btnAdd.Text = "Добавить"; btnAdd.Left = 860; btnAdd.Top = 43; btnAdd.Click += new System.EventHandler(btnAdd_Click);
            btnUpdate.Text = "Обновить"; btnUpdate.Left = 950; btnUpdate.Top = 43; btnUpdate.Click += new System.EventHandler(btnUpdate_Click);
            btnDelete.Text = "Удалить"; btnDelete.Left = 1040; btnDelete.Top = 43; btnDelete.Click += new System.EventHandler(btnDelete_Click);
            btnRefresh.Text = "Обновить таблицу"; btnRefresh.Left = 360; btnRefresh.Top = 10; btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
            dataGridViewClients.Left = 12; dataGridViewClients.Top = 80; dataGridViewClients.Width = 1140; dataGridViewClients.Height = 500; dataGridViewClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; dataGridViewClients.MultiSelect = false;
            ClientSize = new System.Drawing.Size(1164, 591); Text = "Клиенты"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Controls.AddRange(new System.Windows.Forms.Control[] { txtSearch, btnSearch, btnRefresh, txtFullName, txtCompany, txtPhone, txtEmail, cbClientType, btnAdd, btnUpdate, btnDelete, dataGridViewClients });
            ((System.ComponentModel.ISupportInitialize)(dataGridViewClients)).EndInit(); ResumeLayout(false);
        }
    }
}
