using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Qly_ban_hang
{
    public partial class frmHoaDon : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;

        public frmHoaDon()
        {
            InitializeComponent();
        }

        // 🔹 Hàm kết nối
        private void KetNoi()
        {
            string strConn = "Data Source=.;Initial Catalog=QLBanHangTapHoa;Integrated Security=True";
            conn = new SqlConnection(strConn);
        }

        // 🔹 Hàm load dữ liệu
        private void LoadData()
        {
            KetNoi();
            da = new SqlDataAdapter("SELECT MaHD, NgayLap, MaKH, TongTien FROM HoaDon", conn);
            dt = new DataTable();
            da.Fill(dt);
            dgvHoaDon.DataSource = dt;
        }

        // 🔹 Khi form load thì gọi LoadData
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // 🔹 Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                KetNoi();
                conn.Open();
                string sql = "INSERT INTO HoaDon (NgayLap, MaKH, TongTien) VALUES (@NgayLap, @MaKH, @TongTien)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value);
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                cmd.Parameters.AddWithValue("@TongTien", txtTongTien.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Thêm hóa đơn thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 🔹 Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                KetNoi();
                conn.Open();
                string sql = "UPDATE HoaDon SET NgayLap=@NgayLap, MaKH=@MaKH, TongTien=@TongTien WHERE MaHD=@MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value);
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                cmd.Parameters.AddWithValue("@TongTien", txtTongTien.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Sửa hóa đơn thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 🔹 Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    KetNoi();
                    conn.Open();
                    string sql = "DELETE FROM HoaDon WHERE MaHD=@MaHD";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Xóa hóa đơn thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // 🔹 Click vào DataGridView -> hiện ra TextBox
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaHD.Text = dgvHoaDon.Rows[e.RowIndex].Cells[0].Value.ToString();
                dtpNgayLap.Value = Convert.ToDateTime(dgvHoaDon.Rows[e.RowIndex].Cells[1].Value);
                txtMaKH.Text = dgvHoaDon.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtTongTien.Text = dgvHoaDon.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        // 🔹 Nút Cancel
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMaHD_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đang in hóa đơn...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }   
    }
}
