namespace OrderTrack.Forms
{
    partial class UsersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cbRole;
        private System.Windows.Forms.ComboBox cbDept;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnSetActive;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            dataGridViewUsers = new System.Windows.Forms.DataGridView(); txtLogin = new System.Windows.Forms.TextBox(); txtPassword = new System.Windows.Forms.TextBox(); txtFullName = new System.Windows.Forms.TextBox(); txtEmail = new System.Windows.Forms.TextBox();
            cbRole = new System.Windows.Forms.ComboBox(); cbDept = new System.Windows.Forms.ComboBox(); chkIsActive = new System.Windows.Forms.CheckBox(); btnRegister = new System.Windows.Forms.Button(); btnSetActive = new System.Windows.Forms.Button(); btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewUsers)).BeginInit(); SuspendLayout();
            txtLogin.Left = 12; txtLogin.Top = 12; txtLogin.Width = 120; txtPassword.Left = 138; txtPassword.Top = 12; txtPassword.Width = 120; txtPassword.UseSystemPasswordChar = true;
            txtFullName.Left = 264; txtFullName.Top = 12; txtFullName.Width = 180; txtEmail.Left = 450; txtEmail.Top = 12; txtEmail.Width = 180;
            cbRole.Left = 636; cbRole.Top = 12; cbRole.Width = 120; cbDept.Left = 762; cbDept.Top = 12; cbDept.Width = 170; chkIsActive.Left = 938; chkIsActive.Top = 15; chkIsActive.Text = "is_active"; chkIsActive.Checked = true;
            btnRegister.Text = "Регистрация (sp_register_user)"; btnRegister.Left = 12; btnRegister.Top = 42; btnRegister.Width = 240; btnRegister.Click += new System.EventHandler(btnRegister_Click);
            btnSetActive.Text = "Обновить active"; btnSetActive.Left = 260; btnSetActive.Top = 42; btnSetActive.Click += new System.EventHandler(btnSetActive_Click);
            btnDelete.Text = "Удалить"; btnDelete.Left = 380; btnDelete.Top = 42; btnDelete.Click += new System.EventHandler(btnDelete_Click);
            dataGridViewUsers.Left = 12; dataGridViewUsers.Top = 78; dataGridViewUsers.Width = 1140; dataGridViewUsers.Height = 500; dataGridViewUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            ClientSize = new System.Drawing.Size(1164, 590); Text = "Пользователи (admin)"; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Controls.AddRange(new System.Windows.Forms.Control[] { txtLogin, txtPassword, txtFullName, txtEmail, cbRole, cbDept, chkIsActive, btnRegister, btnSetActive, btnDelete, dataGridViewUsers });
            ((System.ComponentModel.ISupportInitialize)(dataGridViewUsers)).EndInit(); ResumeLayout(false);
        }
    }
}
