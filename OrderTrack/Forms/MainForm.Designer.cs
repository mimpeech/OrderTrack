namespace OrderTrack.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new System.Windows.Forms.Label();
            btnOrders = new System.Windows.Forms.Button();
            btnClients = new System.Windows.Forms.Button();
            btnProducts = new System.Windows.Forms.Button();
            btnUsers = new System.Windows.Forms.Button();
            btnReports = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            SuspendLayout();
            lblUser.Left = 20; lblUser.Top = 20; lblUser.Width = 700;
            btnOrders.Text = "Заказы"; btnOrders.Left = 20; btnOrders.Top = 60; btnOrders.Width = 160; btnOrders.Height = 40; btnOrders.Click += new System.EventHandler(btnOrders_Click);
            btnClients.Text = "Клиенты"; btnClients.Left = 190; btnClients.Top = 60; btnClients.Width = 160; btnClients.Height = 40; btnClients.Click += new System.EventHandler(btnClients_Click);
            btnProducts.Text = "Товары"; btnProducts.Left = 360; btnProducts.Top = 60; btnProducts.Width = 160; btnProducts.Height = 40; btnProducts.Click += new System.EventHandler(btnProducts_Click);
            btnUsers.Text = "Пользователи"; btnUsers.Left = 530; btnUsers.Top = 60; btnUsers.Width = 160; btnUsers.Height = 40; btnUsers.Click += new System.EventHandler(btnUsers_Click);
            btnReports.Text = "Отчеты"; btnReports.Left = 20; btnReports.Top = 110; btnReports.Width = 160; btnReports.Height = 40; btnReports.Click += new System.EventHandler(btnReports_Click);
            btnExit.Text = "Выход"; btnExit.Left = 530; btnExit.Top = 110; btnExit.Width = 160; btnExit.Height = 40; btnExit.Click += new System.EventHandler(btnExit_Click);
            ClientSize = new System.Drawing.Size(720, 185);
            Controls.AddRange(new System.Windows.Forms.Control[] { lblUser, btnOrders, btnClients, btnProducts, btnUsers, btnReports, btnExit });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "OrderTrack - Главное меню";
            ResumeLayout(false);
        }
    }
}
