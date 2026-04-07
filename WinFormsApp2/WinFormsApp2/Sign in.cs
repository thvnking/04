using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Sign_in : Form
    {
        private DataConnection db = new DataConnection();

        public Sign_in()
        {
            InitializeComponent();
            textBoxPass.PasswordChar = '*';
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string user = textBoxUser.Text.Trim();
            string pass = textBoxPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo");
                return;
            }

            try
            {
                string query = @"SELECT role_id FROM users 
                                 WHERE username = @user 
                                 AND password_hash = @pass 
                                 AND status = 1";

                var p = new Dictionary<string, object>
                {
                    { "@user", user },
                    { "@pass", pass }
                };

                DataTable dt = db.GetDataTable(query, p);

                if (dt.Rows.Count > 0)
                {
                    int roleId = Convert.ToInt32(dt.Rows[0]["role_id"]);
                    MainMenu main = new MainMenu(roleId);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
    }
}