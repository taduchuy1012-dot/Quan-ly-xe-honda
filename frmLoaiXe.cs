using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmLoaiXe : Form
    {
        private DataTable dtLoaiXe = new DataTable();
        private int soThuTuMa = 1;
        private int printRowIndex = 0;

        public frmLoaiXe()
        {
            InitializeComponent();
        }

        private void frmLoaiXe_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            KhoiTaoBangDuLieu();
            NapDuLieuMau();
            DinhDangCotBang();
            LamMoiNhapLieu();
            CanChinhVuaKhung();
        }

        private void CanChinhVuaKhung()
        {
            this.AutoScroll = true;
            dgvLoaiXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (this.Parent != null && this.Parent.ClientSize.Width > 0 && this.Parent.ClientSize.Height > 0)
            {
                this.Size = new Size(this.Parent.ClientSize.Width, this.Parent.ClientSize.Height);
            }
        }

        private void KhoiTaoComboBox()
        {
            cboDongXe.Items.Clear();
            cboDongXe.Items.AddRange(new object[]
            {
                "Honda Wave",
                "Honda Air Blade",
                "Honda Vision",
                "Honda Winner",
                "Honda Blade",
                "Honda SH"
            });
            cboDongXe.SelectedIndex = 0;

            cboNhaSanXuat.Items.Clear();
            cboNhaSanXuat.Items.AddRange(new object[]
            {
                "Honda",
                "Honda Việt Nam",
                "Honda Nhập Khẩu"
            });
            cboNhaSanXuat.SelectedIndex = 0;

            cboHopSo.Items.Clear();
            cboHopSo.Items.AddRange(new object[]
            {
                "Số tròn 4 cấp",
                "Tự động",
                "Côn tay 6 cấp"
            });
            cboHopSo.SelectedIndex = 0;

            cboXuatXu.Items.Clear();
            cboXuatXu.Items.AddRange(new object[]
            {
                "Việt Nam",
                "Thái Lan",
                "Nhật Bản",
                "Indonesia"
            });
            cboXuatXu.SelectedIndex = 0;
        }

        private void KhoiTaoBangDuLieu()
        {
            dtLoaiXe.Columns.Clear();
            dtLoaiXe.Columns.Add("STT", typeof(int));
            dtLoaiXe.Columns.Add("Mã loại xe", typeof(string));
            dtLoaiXe.Columns.Add("Tên loại xe", typeof(string));
            dtLoaiXe.Columns.Add("Dòng xe", typeof(string));
            dtLoaiXe.Columns.Add("Nhà sản xuất", typeof(string));
            dtLoaiXe.Columns.Add("Phân khối", typeof(string));
            dtLoaiXe.Columns.Add("Hộp số", typeof(string));
            dtLoaiXe.Columns.Add("Mô tả", typeof(string));
            dtLoaiXe.Columns.Add("Xuất xứ", typeof(string));

            dgvLoaiXe.AutoGenerateColumns = false;

            string[] tenCotDuLieu =
            {
                "STT",
                "Mã loại xe",
                "Tên loại xe",
                "Dòng xe",
                "Nhà sản xuất",
                "Phân khối",
                "Hộp số",
                "Mô tả",
                "Xuất xứ"
            };

            int soCotThietKe = Math.Min(dgvLoaiXe.Columns.Count, tenCotDuLieu.Length);
            for (int i = 0; i < soCotThietKe; i++)
            {
                dgvLoaiXe.Columns[i].DataPropertyName = tenCotDuLieu[i];
            }

            dgvLoaiXe.DataSource = dtLoaiXe;
        }

        private void NapDuLieuMau()
        {
            dtLoaiXe.Rows.Clear();
            dtLoaiXe.Rows.Add(1, "LX001", "Wave RSX", "Honda Wave", "Honda", "110", "Số tròn 4 cấp", "Xe số phổ thông", "Việt Nam");
            dtLoaiXe.Rows.Add(2, "LX002", "Air Blade", "Honda Air Blade", "Honda", "125", "Tự động", "Xe tay ga phổ thông", "Việt Nam");
            dtLoaiXe.Rows.Add(3, "LX003", "Vision 2020", "Honda Vision", "Honda", "110", "Tự động", "Xe tay ga linh hoạt", "Việt Nam");
            dtLoaiXe.Rows.Add(4, "LX004", "Winner X", "Honda Winner", "Honda", "150", "Côn tay 6 cấp", "Xe côn tay thể thao", "Việt Nam");
            dtLoaiXe.Rows.Add(5, "LX005", "Blade 110", "Honda Blade", "Honda", "110", "Số tròn 4 cấp", "Xe số tiết kiệm", "Việt Nam");
            soThuTuMa = 6;
            CapNhatSTT();
        }

        private void DinhDangCotBang()
        {
            if (dgvLoaiXe.Columns["STT"] != null)
            {
                dgvLoaiXe.Columns["STT"].FillWeight = 45;
                dgvLoaiXe.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvLoaiXe.Columns["Mã loại xe"] != null)
            {
                dgvLoaiXe.Columns["Mã loại xe"].FillWeight = 75;
            }
            if (dgvLoaiXe.Columns["Phân khối"] != null)
            {
                dgvLoaiXe.Columns["Phân khối"].FillWeight = 75;
                dgvLoaiXe.Columns["Phân khối"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvLoaiXe.Columns["Mô tả"] != null)
            {
                dgvLoaiXe.Columns["Mô tả"].FillWeight = 140;
            }
            if (dgvLoaiXe.Columns["Xuất xứ"] != null)
            {
                dgvLoaiXe.Columns["Xuất xứ"].Visible = false;
            }
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtLoaiXe.Rows.Count; i++)
            {
                dtLoaiXe.Rows[i]["STT"] = i + 1;
            }
        }

        private string LayMaLoaiXeTiepTheo()
        {
            int maxSo = 0;

            foreach (DataRow r in dtLoaiXe.Rows)
            {
                string ma = r["Mã loại xe"] != null ? r["Mã loại xe"].ToString().Trim().ToUpper() : "";
                if (ma.StartsWith("LX"))
                {
                    string phanSo = ma.Substring(2);
                    int so;
                    if (int.TryParse(phanSo, out so) && so > maxSo)
                    {
                        maxSo = so;
                    }
                }
            }

            soThuTuMa = Math.Max(soThuTuMa, maxSo + 1);
            return "LX" + soThuTuMa.ToString("000");
        }

        private void LamMoiNhapLieu()
        {
            txtMaLoaiXe.ReadOnly = true;
            txtMaLoaiXe.Text = LayMaLoaiXeTiepTheo();
            txtTenLoaiXe.Clear();
            txtPhanKhoi.Clear();
            txtMoTa.Clear();

            if (cboDongXe.Items.Count > 0) cboDongXe.SelectedIndex = 0;
            if (cboNhaSanXuat.Items.Count > 0) cboNhaSanXuat.SelectedIndex = 0;
            if (cboHopSo.Items.Count > 0) cboHopSo.SelectedIndex = 0;
            if (cboXuatXu.Items.Count > 0) cboXuatXu.SelectedIndex = 0;

            txtTenLoaiXe.Focus();
        }

        private bool KiemTraDuLieu(bool kiemTraMa = false)
        {
            if (kiemTraMa && string.IsNullOrWhiteSpace(txtMaLoaiXe.Text))
            {
                MessageBox.Show("Hãy chọn một dòng trong danh sách trước khi sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoaiXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại xe.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenLoaiXe.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPhanKhoi.Text))
            {
                int phanKhoiSo;
                if (!int.TryParse(txtPhanKhoi.Text.Trim(), out phanKhoiSo) || phanKhoiSo <= 0)
                {
                    MessageBox.Show("Phân khối (cc) phải là số nguyên lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhanKhoi.Focus();
                    txtPhanKhoi.SelectAll();
                    return false;
                }
            }

            return true;
        }

        private string LayGiaTriO(DataGridViewRow row, string tenCot, int chiSo)
        {
            if (row == null) return "";

            if (dgvLoaiXe.Columns.Contains(tenCot) && row.Cells[tenCot].Value != null)
            {
                return row.Cells[tenCot].Value.ToString();
            }

            if (chiSo >= 0 && chiSo < row.Cells.Count && row.Cells[chiSo].Value != null)
            {
                return row.Cells[chiSo].Value.ToString();
            }

            return "";
        }

        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow) return;

            txtMaLoaiXe.Text = LayGiaTriO(row, "Mã loại xe", 1);
            txtTenLoaiXe.Text = LayGiaTriO(row, "Tên loại xe", 2);
            cboDongXe.Text = LayGiaTriO(row, "Dòng xe", 3);
            cboNhaSanXuat.Text = LayGiaTriO(row, "Nhà sản xuất", 4);
            txtPhanKhoi.Text = LayGiaTriO(row, "Phân khối", 5);
            cboHopSo.Text = LayGiaTriO(row, "Hộp số", 6);
            txtMoTa.Text = LayGiaTriO(row, "Mô tả", 7);
            cboXuatXu.Text = LayGiaTriO(row, "Xuất xứ", 8);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(false))
            {
                return;
            }

            string maMoi = string.IsNullOrWhiteSpace(txtMaLoaiXe.Text)
                ? LayMaLoaiXeTiepTheo()
                : txtMaLoaiXe.Text.Trim().ToUpper();

            foreach (DataRow r in dtLoaiXe.Rows)
            {
                if (string.Equals(r["Mã loại xe"].ToString().Trim(), maMoi, StringComparison.OrdinalIgnoreCase))
                {
                    maMoi = LayMaLoaiXeTiepTheo();
                    break;
                }
            }

            string tenLoaiXe = txtTenLoaiXe.Text.Trim();
            string dongXe = cboDongXe.Text.Trim();
            string nhaSanXuat = cboNhaSanXuat.Text.Trim();
            string phanKhoi = string.IsNullOrWhiteSpace(txtPhanKhoi.Text) ? "110" : txtPhanKhoi.Text.Trim();
            string hopSo = cboHopSo.Text.Trim();
            string moTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? "Không có mô tả" : txtMoTa.Text.Trim();
            string xuatXu = cboXuatXu.Text.Trim();

            dtLoaiXe.Rows.Add(
                dtLoaiXe.Rows.Count + 1,
                maMoi,
                tenLoaiXe,
                dongXe,
                nhaSanXuat,
                phanKhoi,
                hopSo,
                moTa,
                xuatXu
            );

            soThuTuMa++;
            CapNhatSTT();
            LamMoiNhapLieu();
            MessageBox.Show("Đã thêm loại xe [" + maMoi + " - " + tenLoaiXe + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiXe.Text) && dgvLoaiXe.CurrentRow != null && !dgvLoaiXe.CurrentRow.IsNewRow)
            {
                txtMaLoaiXe.Text = LayGiaTriO(dgvLoaiXe.CurrentRow, "Mã loại xe", 1);
            }

            if (!KiemTraDuLieu(true))
            {
                return;
            }

            string maCanSua = txtMaLoaiXe.Text.Trim();
            foreach (DataRow r in dtLoaiXe.Rows)
            {
                if (string.Equals(r["Mã loại xe"].ToString().Trim(), maCanSua, StringComparison.OrdinalIgnoreCase))
                {
                    r["Tên loại xe"] = txtTenLoaiXe.Text.Trim();
                    r["Dòng xe"] = cboDongXe.Text.Trim();
                    r["Nhà sản xuất"] = cboNhaSanXuat.Text.Trim();
                    r["Phân khối"] = string.IsNullOrWhiteSpace(txtPhanKhoi.Text) ? "110" : txtPhanKhoi.Text.Trim();
                    r["Hộp số"] = cboHopSo.Text.Trim();
                    r["Mô tả"] = string.IsNullOrWhiteSpace(txtMoTa.Text) ? "Không có mô tả" : txtMoTa.Text.Trim();
                    r["Xuất xứ"] = cboXuatXu.Text.Trim();

                    CapNhatSTT();
                    dgvLoaiXe.Refresh();
                    MessageBox.Show("Đã cập nhật loại xe [" + maCanSua + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy mã loại xe [" + maCanSua + "] để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maCanXoa = txtMaLoaiXe.Text.Trim();

            if (string.IsNullOrEmpty(maCanXoa) && dgvLoaiXe.CurrentRow != null && !dgvLoaiXe.CurrentRow.IsNewRow)
            {
                maCanXoa = LayGiaTriO(dgvLoaiXe.CurrentRow, "Mã loại xe", 1).Trim();
            }

            if (string.IsNullOrEmpty(maCanXoa))
            {
                MessageBox.Show("Hãy chọn một dòng trong danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = dtLoaiXe.Rows.Count - 1; i >= 0; i--)
            {
                if (string.Equals(dtLoaiXe.Rows[i]["Mã loại xe"].ToString().Trim(), maCanXoa, StringComparison.OrdinalIgnoreCase))
                {
                    string tenLoai = dtLoaiXe.Rows[i]["Tên loại xe"].ToString();
                    DialogResult confirm = MessageBox.Show(
                        "Bạn có chắc chắn muốn xóa loại xe [" + maCanXoa + " - " + tenLoai + "]?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        dtLoaiXe.Rows.RemoveAt(i);
                        CapNhatSTT();
                        dgvLoaiXe.Refresh();
                        LamMoiNhapLieu();
                        MessageBox.Show("Đã xóa loại xe [" + maCanXoa + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy loại xe [" + maCanXoa + "] cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            dtLoaiXe.DefaultView.RowFilter = string.Empty;
            LamMoiNhapLieu();
            dgvLoaiXe.ClearSelection();
        }

        private void dgvLoaiXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLoaiXe.Rows.Count)
            {
                return;
            }

            DoDuLieuLenForm(dgvLoaiXe.Rows[e.RowIndex]);
        }

        private void dgvLoaiXe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLoaiXe.CurrentRow == null || dgvLoaiXe.CurrentRow.IsNewRow)
            {
                return;
            }

            DoDuLieuLenForm(dgvLoaiXe.CurrentRow);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(tuKhoa))
            {
                dtLoaiXe.DefaultView.RowFilter = string.Empty;
                return;
            }

            int soStt;
            if (int.TryParse(tuKhoa, out soStt))
            {
                dtLoaiXe.DefaultView.RowFilter = "[STT] = " + soStt;
            }
            else
            {
                dtLoaiXe.DefaultView.RowFilter =
                    "[Mã loại xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Tên loại xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Dòng xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Nhà sản xuất] LIKE '%" + tuKhoa + "%' OR " +
                    "[Phân khối] LIKE '%" + tuKhoa + "%' OR " +
                    "[Hộp số] LIKE '%" + tuKhoa + "%' OR " +
                    "[Mô tả] LIKE '%" + tuKhoa + "%'";
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvLoaiXe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = "DanhSachLoaiXe.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    for (int c = 0; c < dgvLoaiXe.Columns.Count; c++)
                    {
                        if (!dgvLoaiXe.Columns[c].Visible) continue;
                        string colTitle = dgvLoaiXe.Columns[c].HeaderText.Replace("\"", "\"\"");
                        sb.Append("\"" + colTitle + "\",");
                    }
                    if (sb.Length > 0) sb.Length--;
                    sb.AppendLine();

                    foreach (DataGridViewRow row in dgvLoaiXe.Rows)
                    {
                        if (row.IsNewRow) continue;
                        StringBuilder line = new StringBuilder();
                        for (int c = 0; c < dgvLoaiXe.Columns.Count; c++)
                        {
                            if (!dgvLoaiXe.Columns[c].Visible) continue;
                            string val = row.Cells[c].Value != null ? row.Cells[c].Value.ToString() : "";
                            line.Append("\"" + val.Replace("\"", "\"\"") + "\",");
                        }
                        if (line.Length > 0) line.Length--;
                        sb.AppendLine(line.ToString());
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Xuất danh sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            printRowIndex = 0;
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.Width = 850;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 40;
            e.Graphics.DrawString("DANH SÁCH LOẠI XE HONDA", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Firebrick, 40, y);
            y += 45;

            while (printRowIndex < dgvLoaiXe.Rows.Count)
            {
                DataGridViewRow row = dgvLoaiXe.Rows[printRowIndex];
                if (!row.IsNewRow)
                {
                    string text =
                        LayGiaTriO(row, "STT", 0) + " | " +
                        LayGiaTriO(row, "Mã loại xe", 1) + " | " +
                        LayGiaTriO(row, "Tên loại xe", 2) + " | " +
                        LayGiaTriO(row, "Dòng xe", 3) + " | " +
                        LayGiaTriO(row, "Phân khối", 5) + "cc | " +
                        LayGiaTriO(row, "Hộp số", 6);

                    e.Graphics.DrawString(text, new Font("Segoe UI", 10), Brushes.Black, 40, y);
                    y += 24;

                    if (y > e.MarginBounds.Bottom)
                    {
                        printRowIndex++;
                        e.HasMorePages = true;
                        return;
                    }
                }
                printRowIndex++;
            }

            e.HasMorePages = false;
            printRowIndex = 0;
        }

        private void btnTrangChinh_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void dgvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}