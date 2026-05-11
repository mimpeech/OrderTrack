namespace OrderTrack.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lbl1.Text = "Логин"; this.lbl1.Left = 25; this.lbl1.Top = 25;
            this.txtLogin.Left = 25; this.txtLogin.Top = 45; this.txtLogin.Width = 280;
            this.lbl2.Text = "Пароль"; this.lbl2.Left = 25; this.lbl2.Top = 80;
            this.txtPassword.Left = 25; this.txtPassword.Top = 100; this.txtPassword.Width = 280; this.txtPassword.UseSystemPasswordChar = true;
            this.btnLogin.Text = "Войти"; this.btnLogin.Left = 25; this.btnLogin.Top = 145; this.btnLogin.Width = 280; this.btnLogin.Height = 34;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(340, 210);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { lbl1, txtLogin, lbl2, txtPassword, btnLogin });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrderTrack - Авторизация";
            this.ResumeLayout(false);
        }
    }
}
