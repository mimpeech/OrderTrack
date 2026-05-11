using OrderTrack.Infrastructure;
using OrderTrack.Services;
using System;
using System.Windows.Forms;

namespace OrderTrack.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserService _userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
            AppSession.Clear();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var row = _userService.Authenticate(txtLogin.Text.Trim());
                if (row == null)
                {
                    MessageBox.Show("Пользователь не найден.", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var salt = row["password_salt"].ToString();
                var stored = row["password_hash"].ToString();
                if (!PasswordHelper.VerifyPassword(txtPassword.Text, salt, stored))
                {
                    MessageBox.Show("Неверный пароль.", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AppSession.UserId = Convert.ToInt32(row["user_id"]);
                AppSession.UserName = row["full_name"].ToString();
                AppSession.RoleName = row["role_name"].ToString();

                var main = new MainForm();
                main.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
