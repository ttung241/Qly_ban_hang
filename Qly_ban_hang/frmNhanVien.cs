using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Qly_ban_hang
{
    public partial class frmNhanVien : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataTable dt;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        // Hàm kết nối
        private void KetNoi()
        {
            string strConn = @"Data Source=TTUNGDZVKLLL;Initial Catalog=QLBanHangTapHoa;Integrated Security=True";
            conn = new SqlConnection(strConn);
        }

        // Load dữ liệu vào DataGridView
        private void LoadData()
        {
            try
            {
                KetNoi();
                da = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvNhanVien.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // Reset text
        private void ClearText()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtChuc.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            dtNgayVaoLam.Value = DateTime.Now;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                KetNoi();
                conn.Open();

                string sql = "INSERT INTO NhanVien (TenNV, ChucVu, SoDienThoai, DiaChi, NgayVaoLam) " +
                             "VALUES (@Ten, @Chuc, @SoDienThoai, @DiaChi, @NgayVaoLam)";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@Chuc", txtChuc.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@NgayVaoLam", dtNgayVaoLam.Value);

                cmd.ExecuteNonQuery();
                conn.Close();

                LoadData();
                ClearText();
                MessageBox.Show("Thêm nhân viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // fix
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMa.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                    return;
                }

                KetNoi();
                conn.Open();
                string sql = "UPDATE NhanVien SET TenNV=@Ten, ChucVu=@Chuc, SoDienThoai=@SoDienThoai, DiaChi=@DiaChi, NgayVaoLam=@NgayVaoLam " +
                             "WHERE MaNV=@Ma";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMa.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@Chuc", txtChuc.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@NgayVaoLam", dtNgayVaoLam.Value);

                cmd.ExecuteNonQuery();
                conn.Close();

                LoadData();
                ClearText();
                MessageBox.Show("Sửa thông tin nhân viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMa.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    KetNoi();
                    conn.Open();
                    string sql = "DELETE FROM NhanVien WHERE MaNV=@Ma";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ma", txtMa.Text);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    LoadData();
                    ClearText();
                    MessageBox.Show("Xóa nhân viên thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // Cancel
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Click vào dgv -> đổ dữ liệu ra TextBox
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMa.Text = dgvNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                txtTen.Text = dgvNhanVien.Rows[e.RowIndex].Cells["TenNV"].Value.ToString();
                txtChuc.Text = dgvNhanVien.Rows[e.RowIndex].Cells["ChucVu"].Value.ToString();
                txtSDT.Text = dgvNhanVien.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
                txtDiaChi.Text = dgvNhanVien.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                dtNgayVaoLam.Value = Convert.ToDateTime(dgvNhanVien.Rows[e.RowIndex].Cells["NgayVaoLam"].Value);
            }
        }

        // Form Load
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
