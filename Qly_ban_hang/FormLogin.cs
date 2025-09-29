using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Qly_ban_hang
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        private void FormLogin_Load(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(101, 134, 153);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            btnExit.BackColor = Color.FromArgb(101, 134, 153);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
        }

        private void button1_Click(object sender, EventArgs e) // nút Đăng nhập
        {

            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            // 👉 Cách 1: Check tài khoản cứng (chạy thử cho dễ)
            if (user == "ttung" && pass == "123")
            {
                this.Hide(); // Ẩn form login
                frmMain f = new frmMain();
                f.ShowDialog();
                this.Close(); // đóng login khi main đóng
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }

            /* 
            👉 Cách 2: Nếu bạn muốn kiểm tra trong SQL (bảng NhanVien có cột TenDangNhap, MatKhau)
            
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM NhanVien WHERE TenDangNhap=@user AND MatKhau=@pass";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);

                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    this.Hide();
                    frmMain f = new frmMain();
                    f.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
            */
        }

        private void button2_Click(object sender, EventArgs e) // nút Thoát
        {
            Application.Exit();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
