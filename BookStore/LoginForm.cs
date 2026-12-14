using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            try
            {
                string login = txtLogin.Text.Trim();
                string passHash = DbHelper.ComputeSha256Hash(txtPass.Text);

                string query = "SELECT COUNT(1) FROM Users WHERE Login = @login AND PasswordHash = @pass";
                int count = Convert.ToInt32(DbHelper.ExecuteScalar(query,
                    new SqlParameter("@login", login),
                    new SqlParameter("@pass", passHash)));

                if (count > 0)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД:\n" + ex.Message, "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
