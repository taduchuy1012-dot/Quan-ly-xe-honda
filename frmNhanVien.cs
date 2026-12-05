using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmNhanVien : Form
    {
        int cheDo = 0;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        private void HienThi()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM NHANVIEN";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvNhanVien.AutoGenerateColumns = false;

                dgvNhanVien.DataSource = dt;

            }
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            HienThi();

            KhoaNhapLieu(true);

        }
        private void LamMoi()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            rdoNam.Checked = true;

            dtpNgaySinh.Value = DateTime.Today;

            cboChucVu.SelectedIndex = -1;
        }
        private void KhoaNhapLieu(bool khoa)
        {
            txtMaNV.ReadOnly = khoa;
            txtTenNV.ReadOnly = khoa;
            txtSDT.ReadOnly = khoa;
            txtDiaChi.ReadOnly = khoa;

            rdoNam.Enabled = !khoa;
            rdoNu.Enabled = !khoa;
            dtpNgaySinh.Enabled = !khoa;
            cboChucVu.Enabled = !khoa;

            btnLuu.Enabled = !khoa;

            btnThem.Enabled = khoa;
            btnSua.Enabled = khoa;
            btnXoa.Enabled = khoa;

            dgvNhanVien.Enabled = khoa;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && cheDo == 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text =
                    row.Cells["colMaNV"].Value.ToString();

                txtTenNV.Text =
                    row.Cells["colTenNV"].Value.ToString();

                string gt =
                    row.Cells["colGioiTinh"].Value.ToString();

                if (gt == "Nam")
                    rdoNam.Checked = true;
                else
                    rdoNu.Checked = true;

                dtpNgaySinh.Value = Convert.ToDateTime(
                    row.Cells["colNgaySinh"].Value);

                txtSDT.Text =
                    row.Cells["colSDT"].Value.ToString();

                txtDiaChi.Text =
                    row.Cells["colDiaChi"].Value.ToString();

                cboChucVu.Text =
                    row.Cells["colChucVu"].Value.ToString();

                txtMaNV.ReadOnly = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDo = 1;

            LamMoi();

            KhoaNhapLieu(false);

            txtMaNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cheDo != 0 || txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            cheDo = 2;

            KhoaNhapLieu(false);

            txtMaNV.ReadOnly = true;

            txtTenNV.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cheDo == 0)
            {
                MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa!");
                return;
            }

            if (txtMaNV.Text.Trim() == "" ||
                txtTenNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            string gioiTinh;

            if (rdoNam.Checked)
                gioiTinh = "Nam";
            else
                gioiTinh = "Nữ";

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql;

                    if (cheDo == 1)
                    {
                        sql = @"INSERT INTO NHANVIEN
                        (MaNV, TenNV, GioiTinh, NgaySinh,
                         SDT, DiaChi, ChucVu)
                        VALUES
                        (@MaNV, @TenNV, @GioiTinh, @NgaySinh,
                         @SDT, @DiaChi, @ChucVu)";
                    }
                    else
                    {
                        sql = @"UPDATE NHANVIEN
                        SET TenNV = @TenNV,
                            GioiTinh = @GioiTinh,
                            NgaySinh = @NgaySinh,
                            SDT = @SDT,
                            DiaChi = @DiaChi,
                            ChucVu = @ChucVu
                        WHERE MaNV = @MaNV";
                    }

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaNV", txtMaNV.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@TenNV", txtTenNV.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@GioiTinh", gioiTinh);

                    cmd.Parameters.AddWithValue(
                        "@NgaySinh", dtpNgaySinh.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@SDT", txtSDT.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@DiaChi", txtDiaChi.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ChucVu", cboChucVu.Text);

                    int kq = cmd.ExecuteNonQuery();

                    if (kq == 0)
                    {
                        MessageBox.Show("Không tìm thấy nhân viên!");
                        return;
                    }

                    MessageBox.Show("Lưu thành công!");
                }

                cheDo = 0;

                LamMoi();

                KhoaNhapLieu(true);

                HienThi();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cheDo != 0 || txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa nhân viên này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = KetNoi.GetConnection())
                    {
                        conn.Open();

                        string sql = "DELETE FROM NHANVIEN WHERE MaNV = @MaNV";

                        SqlCommand cmd = new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@MaNV", txtMaNV.Text.Trim());

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Không tìm thấy nhân viên!");
                            return;
                        }
                    }

                    MessageBox.Show("Xóa thành công!");

                    LamMoi();

                    KhoaNhapLieu(true);

                    HienThi();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
