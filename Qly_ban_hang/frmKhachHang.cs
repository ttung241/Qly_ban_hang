using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;   // Thêm namespace này để kết nối SQL

namespace Qly_ban_hang
{
    public partial class frmKhachHang : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        // Hàm kết nối
        private void KetNoi()
        {
            string strConn = "Data Source=.;Initial Catalog=QLBanHangTapHoa;Integrated Security=True";
            conn = new SqlConnection(strConn);
        }

        // Hàm load dữ liệu
        private void LoadData()
        {
            KetNoi();
            da = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
            dt = new DataTable();
            da.Fill(dt);
            dgvKhachHang.DataSource = dt;
        }

        private void lbMKH_Click(object sender, EventArgs e)
        {

        }

        // Khi form load thì gọi LoadData
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Xử lý nút Thêm khách hàng
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                KetNoi();
                conn.Open();
                string sql = "INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi) " +
                             "VALUES (@TenKH, @SoDienThoai, @DiaChi)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Thêm khách hàng thành công!");
                LoadData(); // Refresh lại DGV
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE KhachHang SET TenKH=@TenKH, DiaChi=@DiaChi, SDT=@SDT WHERE MaKH=@MaKH";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            LoadData();
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM KhachHang WHERE MaKH=@MaKH";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                LoadData();
            }
        }

    }
}
