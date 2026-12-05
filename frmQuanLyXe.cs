using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmQuanLyXe : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyCuaHangXeHonda;Integrated Security=True";

        private readonly ErrorProvider errorProvider = new ErrorProvider();
        private DataTable dtXe = new DataTable();
        private int soThuTuMa = 1;

        public frmQuanLyXe()
        {
            InitializeComponent();
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            this.Load += frmQuanLyXe_Load;
        }

        private void lblSoMay_Click(object sender, EventArgs e)
        {
        }

        private void lblTenHangCungCap_Click(object sender, EventArgs e)
        {
        }

        private void frmQuanLyXe_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            CauHinhCotDataGridView();
            TaiDuLieuTuSQL();
            DinhDangCotBang();
            GanSuKienTuDong();
            LamMoiNhapLieu();
            CanChinhVuaKhung();
        }

        private Control TimControlTheoTen(params string[] danhSachTen)
        {
            foreach (string ten in danhSachTen)
            {
                if (string.IsNullOrWhiteSpace(ten)) continue;
                Control[] found = this.Controls.Find(ten, true);
                if (found != null && found.Length > 0)
                {
                    return found[0];
                }
            }
            return null;
        }

        private TextBox LayTextBox(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as TextBox;
        }

        private ComboBox LayComboBox(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as ComboBox;
        }

        private Button LayButton(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as Button;
        }

        private DataGridView LayGrid()
        {
            return TimControlTheoTen("dgvXe", "dgvLoaiXe", "dgvDanhSachXe", "dgvDanhSach", "dataGridView1") as DataGridView;
        }

        private string DocGiaTriControl(Control ctrl)
        {
            if (ctrl == null) return "";
            if (ctrl is ComboBox cbo)
            {
                return cbo.SelectedItem != null ? cbo.SelectedItem.ToString().Trim() : cbo.Text.Trim();
            }
            return ctrl.Text.Trim();
        }

        private void GanGiaTriControl(Control ctrl, string giaTri)
        {
            if (ctrl == null) return;
            string val = giaTri ?? "";

            if (ctrl is ComboBox cbo)
            {
                int idx = cbo.FindStringExact(val);
                if (idx >= 0)
                {
                    cbo.SelectedIndex = idx;
                }
                else if (cbo.Items.Count > 0 && string.IsNullOrEmpty(val))
                {
                    cbo.SelectedIndex = 0;
                }
                else
                {
                    cbo.Text = val;
                }
            }
            else
            {
                ctrl.Text = val;
            }
        }

        private void CanChinhVuaKhung()
        {
            this.AutoScroll = true;

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            if (this.Parent != null && this.Parent.ClientSize.Width > 0 && this.Parent.ClientSize.Height > 0)
            {
                this.Size = new Size(this.Parent.ClientSize.Width, this.Parent.ClientSize.Height);
            }
        }

        private void GanSuKienTuDong()
        {
            Button btnThemMoi = LayButton("btnThem", "btnThemMoi");
            if (btnThemMoi != null)
            {
                btnThemMoi.Click -= BtnThemMoi_Click;
                btnThemMoi.Click += BtnThemMoi_Click;
            }

            Button btnSuaCapNhat = LayButton("btnSua", "btnCapNhat");
            if (btnSuaCapNhat != null)
            {
                btnSuaCapNhat.Click -= BtnSua_Click;
                btnSuaCapNhat.Click += BtnSua_Click;
            }

            Button btnXoaBo = LayButton("btnXoa");
            if (btnXoaBo != null)
            {
                btnXoaBo.Click -= BtnXoa_Click;
                btnXoaBo.Click += BtnXoa_Click;
            }

            Button btnLamMoiForm = LayButton("btnLamMoi", "btnReset");
            if (btnLamMoiForm != null)
            {
                btnLamMoiForm.Click -= BtnLamMoi_Click;
                btnLamMoiForm.Click += BtnLamMoi_Click;
            }

            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            if (txtTk != null)
            {
                txtTk.TextChanged -= TxtTimKiem_TextChanged;
                txtTk.TextChanged += TxtTimKiem_TextChanged;
            }

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null)
            {
                cboLocLoai.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocLoai.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null)
            {
                cboLocHang.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocHang.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            ComboBox cboLocTrangThai = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTrangThai != null)
            {
                cboLocTrangThai.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocTrangThai.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.CellClick -= DgvXe_CellClick;
                dgv.CellClick += DgvXe_CellClick;
            }
        }

        private void KhoiTaoComboBox()
        {
            string[] dsLoai = { "Xe ga", "Xe số", "Xe côn tay", "Xe phân khối lớn" };
            string[] dsHang = { "Công ty Honda Việt Nam", "Phụ tùng Honda Thăng Long", "Dầu nhờn Idemitsu Việt Nam" };
            string[] dsTrangThai = { "Còn hàng", "Sắp hết", "Hết hàng" };

            ComboBox cboLoai = LayComboBox("cboLoaiXe", "cboLoai", "cbLoaiXe");
            if (cboLoai != null)
            {
                cboLoai.Items.Clear();
                cboLoai.Items.AddRange(dsLoai);
                if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
            }

            ComboBox cboHang = LayComboBox("cboHangCungCap", "cboHangSX", "cboHang", "cbHangCungCap");
            if (cboHang != null)
            {
                cboHang.Items.Clear();
                cboHang.Items.AddRange(dsHang);
                if (cboHang.Items.Count > 0) cboHang.SelectedIndex = 0;
            }

            ComboBox cboTt = LayComboBox("cboTrangThai", "cbTrangThai");
            if (cboTt != null)
            {
                cboTt.Items.Clear();
                cboTt.Items.AddRange(dsTrangThai);
                if (cboTt.Items.Count > 0) cboTt.SelectedIndex = 0;
            }

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null)
            {
                cboLocLoai.Items.Clear();
                cboLocLoai.Items.Add("Tất cả");
                cboLocLoai.Items.AddRange(dsLoai);
                cboLocLoai.SelectedIndex = 0;
            }

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null)
            {
                cboLocHang.Items.Clear();
                cboLocHang.Items.Add("Tất cả");
                cboLocHang.Items.AddRange(dsHang);
                cboLocHang.SelectedIndex = 0;
            }

            ComboBox cboLocTt = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTt != null)
            {
                cboLocTt.Items.Clear();
                cboLocTt.Items.Add("Tất cả");
                cboLocTt.Items.AddRange(dsTrangThai);
                cboLocTt.SelectedIndex = 0;
            }
        }

        private void KhoiTaoBangDuLieu()
        {
            dtXe = new DataTable();
            dtXe.Columns.Add("STT", typeof(int));
            dtXe.Columns.Add("Mã xe", typeof(string));
            dtXe.Columns.Add("Tên xe", typeof(string));
            dtXe.Columns.Add("Loại xe", typeof(string));
            dtXe.Columns.Add("Hãng cung cấp", typeof(string));
            dtXe.Columns.Add("Giá nhập", typeof(decimal));
            dtXe.Columns.Add("Màu sắc", typeof(string));
            dtXe.Columns.Add("Năm SX", typeof(int));
            dtXe.Columns.Add("Phân khối", typeof(string));
            dtXe.Columns.Add("Số máy", typeof(string));
            dtXe.Columns.Add("Số khung", typeof(string));
            dtXe.Columns.Add("Giá bán", typeof(decimal));
            dtXe.Columns.Add("Số lượng", typeof(int));
            dtXe.Columns.Add("TrangThai", typeof(string));
            dtXe.Columns.Add("Ghi chú", typeof(string));
        }

        private void CauHinhCotDataGridView()
        {
            KhoiTaoBangDuLieu();

            DataGridView dgv = LayGrid();
            if (dgv == null) return;

            dgv.AutoGenerateColumns = false;

            if (dgv.Columns.Count > 0)
            {
                string[] tenCotDuLieu =
                {
                    "STT",
                    "Mã xe",
                    "Tên xe",
                    "Loại xe",
                    "Hãng cung cấp",
                    "Màu sắc",
                    "Năm SX",
                    "Phân khối",
                    "Số khung",
                    "Số máy",
                    "Giá bán",
                    "Số lượng",
                    "TrangThai"
                };

                int soCotThietKe = Math.Min(dgv.Columns.Count, tenCotDuLieu.Length);
                for (int i = 0; i < soCotThietKe; i++)
                {
                    dgv.Columns[i].DataPropertyName = tenCotDuLieu[i];
                }
            }

            if (dgv.Columns["colSTT"] != null) dgv.Columns["colSTT"].DataPropertyName = "STT";
            if (dgv.Columns["colMaXe"] != null) dgv.Columns["colMaXe"].DataPropertyName = "Mã xe";
            if (dgv.Columns["colTenXe"] != null) dgv.Columns["colTenXe"].DataPropertyName = "Tên xe";
            if (dgv.Columns["colLoaiXe"] != null) dgv.Columns["colLoaiXe"].DataPropertyName = "Loại xe";
            if (dgv.Columns["colHangCungCap"] != null) dgv.Columns["colHangCungCap"].DataPropertyName = "Hãng cung cấp";
            if (dgv.Columns["colGiaNhap"] != null) dgv.Columns["colGiaNhap"].DataPropertyName = "Giá nhập";
            if (dgv.Columns["colMauSac"] != null) dgv.Columns["colMauSac"].DataPropertyName = "Màu sắc";
            if (dgv.Columns["colNamSX"] != null) dgv.Columns["colNamSX"].DataPropertyName = "Năm SX";
            if (dgv.Columns["colPhanKhoi"] != null) dgv.Columns["colPhanKhoi"].DataPropertyName = "Phân khối";
            if (dgv.Columns["colSoKhung"] != null) dgv.Columns["colSoKhung"].DataPropertyName = "Số khung";
            if (dgv.Columns["colSoMay"] != null) dgv.Columns["colSoMay"].DataPropertyName = "Số máy";
            if (dgv.Columns["colGiaBan"] != null) dgv.Columns["colGiaBan"].DataPropertyName = "Giá bán";
            if (dgv.Columns["colSoLuong"] != null) dgv.Columns["colSoLuong"].DataPropertyName = "Số lượng";
            if (dgv.Columns["colTrangThai"] != null) dgv.Columns["colTrangThai"].DataPropertyName = "TrangThai";
            if (dgv.Columns["colGhiChu"] != null) dgv.Columns["colGhiChu"].DataPropertyName = "Ghi chú";

            dgv.DataSource = dtXe;
        }

        private void NapDuLieuMau()
        {
            KhoiTaoBangDuLieu();
            dtXe.Rows.Add(1, "XE001", "Honda Vision 110", "Xe ga", "Công ty Honda Việt Nam", 29500000m, "Đỏ đen", 2024, "110cc", "JF91E-0100101", "RLHJF9101RY000101", 31500000m, 25, "Còn hàng", "Bản tiêu chuẩn mới về kho");
            dtXe.Rows.Add(2, "XE002", "Honda Air Blade 160", "Xe ga", "Công ty Honda Việt Nam", 54000000m, "Xám đen", 2024, "160cc", "KF45E-0200202", "RLHKF4501RY000202", 58000000m, 15, "Còn hàng", "Phiên bản thể thao");
            dtXe.Rows.Add(3, "XE003", "Honda Winner X", "Xe côn tay", "Công ty Honda Việt Nam", 42000000m, "Đỏ bạc", 2024, "150cc", "KC32E-0300303", "RLHKC3201RY000303", 46500000m, 8, "Sắp hết", "Phanh ABS");
            soThuTuMa = 4;
            CapNhatSTT();

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.DataSource = dtXe;
                dgv.Refresh();
            }
        }

        private void TaiDuLieuTuSQL()
        {
            try
            {
                string sql = @"
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY MaXe ASC) AS [STT],
                        MaXe        AS [Mã xe],
                        TenXe       AS [Tên xe],
                        LoaiXe      AS [Loại xe],
                        HangCungCap AS [Hãng cung cấp],
                        GiaNhap     AS [Giá nhập],
                        MauSac      AS [Màu sắc],
                        NamSX       AS [Năm SX],
                        PhanKhoi    AS [Phân khối],
                        SoMay       AS [Số máy],
                        SoKhung     AS [Số khung],
                        GiaBan      AS [Giá bán],
                        SoLuong     AS [Số lượng],
                        TrangThai   AS [TrangThai],
                        ISNULL(GhiChu, N'Không có ghi chú') AS [Ghi chú]
                    FROM dbo.Xe
                    ORDER BY MaXe ASC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    dtXe = new DataTable();
                    da.Fill(dtXe);
                }

                if (dtXe.Rows.Count == 0)
                {
                    NapDuLieuMau();
                    return;
                }

                CapNhatSTT();
                CapNhatBoDemMa();

                DataGridView dgv = LayGrid();
                if (dgv != null)
                {
                    dgv.DataSource = dtXe;
                    dgv.Refresh();
                }
            }
            catch
            {
                NapDuLieuMau();
            }
        }

        private void CapNhatBoDemMa()
        {
            int maxSo = 0;
            foreach (DataRow r in dtXe.Rows)
            {
                string ma = r["Mã xe"] != null ? r["Mã xe"].ToString().Trim().ToUpper() : "";
                if (ma.StartsWith("XE"))
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > maxSo)
                    {
                        maxSo = so;
                    }
                }
            }
            soThuTuMa = Math.Max(1, maxSo + 1);
        }

        private void DinhDangCotBang()
        {
            DataGridView dgv = LayGrid();
            if (dgv == null) return;

            if (dgv.Columns["colSTT"] != null)
            {
                dgv.Columns["colSTT"].FillWeight = 45;
                dgv.Columns["colSTT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns["colMaXe"] != null)
            {
                dgv.Columns["colMaXe"].FillWeight = 70;
            }
            if (dgv.Columns["colTenXe"] != null)
            {
                dgv.Columns["colTenXe"].FillWeight = 130;
            }
            if (dgv.Columns["colGiaNhap"] != null)
            {
                dgv.Columns["colGiaNhap"].DefaultCellStyle.Format = "N0";
                dgv.Columns["colGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgv.Columns["colGiaBan"] != null)
            {
                dgv.Columns["colGiaBan"].DefaultCellStyle.Format = "N0";
                dgv.Columns["colGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgv.Columns["colSoLuong"] != null)
            {
                dgv.Columns["colSoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtXe.Rows.Count; i++)
            {
                dtXe.Rows[i]["STT"] = i + 1;
            }
        }

        private string LayMaXeTiepTheo()
        {
            CapNhatBoDemMa();
            return "XE" + soThuTuMa.ToString("000");
        }

        private bool ThuChuyenDecimal(string text, out decimal giaTri)
        {
            giaTri = 0m;
            if (string.IsNullOrWhiteSpace(text))
            {
                giaTri = 0m;
                return true;
            }
            string clean = text.Trim().Replace(",", "").Replace(".", "").Replace(" ", "");
            return decimal.TryParse(clean, out giaTri);
        }

        private bool ThuChuyenInt(string text, out int giaTri)
        {
            giaTri = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                giaTri = 0;
                return true;
            }
            string clean = text.Trim().Replace(",", "").Replace(".", "").Replace(" ", "");
            return int.TryParse(clean, out giaTri);
        }

        private void XoaCanhBaoLoi()
        {
            errorProvider.Clear();
        }

        private void BaoLoiControl(Control ctrl, string thongBao)
        {
            if (ctrl != null)
            {
                errorProvider.SetError(ctrl, thongBao);
                ctrl.Focus();
                if (ctrl is TextBox tb)
                {
                    tb.SelectAll();
                }
            }
            MessageBox.Show(thongBao, "Lỗi nhập dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LamMoiNhapLieu()
        {
            XoaCanhBaoLoi();

            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");
            if (txtMa != null)
            {
                txtMa.ReadOnly = true;
                txtMa.Text = LayMaXeTiepTheo();
            }

            GanGiaTriControl(LayTextBox("txtTenXe", "txtTen"), "");
            GanGiaTriControl(LayComboBox("cboLoaiXe", "cboLoai", "cbLoaiXe"), "Xe ga");
            GanGiaTriControl(LayComboBox("cboHangCungCap", "cboHangSX", "cboHang", "cbHangCungCap"), "Công ty Honda Việt Nam");
            GanGiaTriControl(LayTextBox("txtGiaNhap"), "0");
            GanGiaTriControl(LayTextBox("txtMauSac", "txtMau"), "");
            GanGiaTriControl(LayTextBox("txtNamSX", "txtNamSanXuat", "textBox1"), DateTime.Now.Year.ToString());
            GanGiaTriControl(LayTextBox("txtPhanKhoi", "textBox2"), "110cc");
            GanGiaTriControl(LayTextBox("txtSoMay", "txtWebsite"), "");
            GanGiaTriControl(LayTextBox("txtSoKhung", "txtDiaChi"), "");
            GanGiaTriControl(LayTextBox("txtGiaBan"), "0");
            GanGiaTriControl(LayTextBox("txtSoLuong"), "0");
            GanGiaTriControl(LayComboBox("cboTrangThai", "cbTrangThai"), "Còn hàng");
            GanGiaTriControl(LayTextBox("txtGhiChu"), "Không có ghi chú");

            TextBox txtTen = LayTextBox("txtTenXe", "txtTen");
            if (txtTen != null) txtTen.Focus();
        }

        private bool KiemTraDuLieu(
            bool kiemTraMa,
            out decimal giaNhap,
            out int namSx,
            out decimal giaBan,
            out int soLuong)
        {
            XoaCanhBaoLoi();
            giaNhap = 0m;
            namSx = DateTime.Now.Year;
            giaBan = 0m;
            soLuong = 0;

            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");
            if (kiemTraMa && (txtMa == null || string.IsNullOrWhiteSpace(txtMa.Text)))
            {
                BaoLoiControl(txtMa, "Lỗi: Vui lòng chọn một xe trong danh sách trước khi sửa.");
                return false;
            }

            TextBox txtTen = LayTextBox("txtTenXe", "txtTen");
            if (txtTen == null || string.IsNullOrWhiteSpace(txtTen.Text))
            {
                BaoLoiControl(txtTen, "Lỗi: Tên xe không được để trống.");
                return false;
            }

            TextBox txtGiaNhapCtrl = LayTextBox("txtGiaNhap");
            if (!ThuChuyenDecimal(DocGiaTriControl(txtGiaNhapCtrl), out giaNhap) || giaNhap < 0)
            {
                BaoLoiControl(txtGiaNhapCtrl, "Lỗi: Giá nhập không hợp lệ (phải là số >= 0).");
                return false;
            }

            TextBox txtNam = LayTextBox("txtNamSX", "txtNamSanXuat", "textBox1");
            string namStr = DocGiaTriControl(txtNam);
            if (!string.IsNullOrEmpty(namStr))
            {
                if (!Regex.IsMatch(namStr, @"^\d{4}$") || !int.TryParse(namStr, out namSx) || namSx < 1950 || namSx > DateTime.Now.Year + 1)
                {
                    BaoLoiControl(txtNam, "Lỗi: Năm SX phải gồm 4 chữ số hợp lệ (ví dụ: 2024).");
                    return false;
                }
            }

            TextBox txtGiaBanCtrl = LayTextBox("txtGiaBan");
            if (!ThuChuyenDecimal(DocGiaTriControl(txtGiaBanCtrl), out giaBan) || giaBan < 0)
            {
                BaoLoiControl(txtGiaBanCtrl, "Lỗi: Giá bán không hợp lệ (phải là số >= 0).");
                return false;
            }

            TextBox txtSoLuongCtrl = LayTextBox("txtSoLuong");
            if (!ThuChuyenInt(DocGiaTriControl(txtSoLuongCtrl), out soLuong) || soLuong < 0)
            {
                BaoLoiControl(txtSoLuongCtrl, "Lỗi: Số lượng không hợp lệ (phải là số nguyên >= 0).");
                return false;
            }

            if (giaNhap > 0 && giaBan > 0 && giaBan < giaNhap)
            {
                BaoLoiControl(txtGiaBanCtrl, "Lỗi: Giá bán đang thấp hơn giá nhập.");
                return false;
            }

            return true;
        }

        private string LayGiaTriO(DataGridView dgv, DataGridViewRow row, string tenCot, int chiSo)
        {
            if (dgv == null || row == null) return "";

            if (dgv.Columns.Contains(tenCot) && row.Cells[tenCot].Value != null)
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
            DataGridView dgv = LayGrid();
            if (dgv == null || row == null || row.IsNewRow) return;

            XoaCanhBaoLoi();

            string maXe = LayGiaTriO(dgv, row, "colMaXe", 1).Trim();
            GanGiaTriControl(LayTextBox("txtMaXe", "txtMa"), maXe);

            foreach (DataRow r in dtXe.Rows)
            {
                if (string.Equals(r["Mã xe"].ToString().Trim(), maXe, StringComparison.OrdinalIgnoreCase))
                {
                    GanGiaTriControl(LayTextBox("txtTenXe", "txtTen"), r["Tên xe"].ToString());
                    GanGiaTriControl(LayComboBox("cboLoaiXe", "cboLoai", "cbLoaiXe"), r["Loại xe"].ToString());
                    GanGiaTriControl(LayComboBox("cboHangCungCap", "cboHangSX", "cboHang", "cbHangCungCap"), r["Hãng cung cấp"].ToString());
                    GanGiaTriControl(LayTextBox("txtGiaNhap"), r["Giá nhập"].ToString());
                    GanGiaTriControl(LayTextBox("txtMauSac", "txtMau"), r["Màu sắc"].ToString());
                    GanGiaTriControl(LayTextBox("txtNamSX", "txtNamSanXuat", "textBox1"), r["Năm SX"].ToString());
                    GanGiaTriControl(LayTextBox("txtPhanKhoi", "textBox2"), r["Phân khối"].ToString());
                    GanGiaTriControl(LayTextBox("txtSoMay", "txtWebsite"), r["Số máy"].ToString());
                    GanGiaTriControl(LayTextBox("txtSoKhung", "txtDiaChi"), r["Số khung"].ToString());
                    GanGiaTriControl(LayTextBox("txtGiaBan"), r["Giá bán"].ToString());
                    GanGiaTriControl(LayTextBox("txtSoLuong"), r["Số lượng"].ToString());
                    GanGiaTriControl(LayComboBox("cboTrangThai", "cbTrangThai"), r["TrangThai"].ToString());
                    GanGiaTriControl(LayTextBox("txtGhiChu"), r["Ghi chú"].ToString());
                    return;
                }
            }
        }

        private void BtnThemMoi_Click(object sender, EventArgs e)
        {
            decimal giaNhap, giaBan;
            int namSx, soLuong;
            if (!KiemTraDuLieu(false, out giaNhap, out namSx, out giaBan, out soLuong)) return;

            string maMoi = LayMaXeTiepTheo();
            string tenXe = DocGiaTriControl(LayTextBox("txtTenXe", "txtTen"));
            string loaiXe = DocGiaTriControl(LayComboBox("cboLoaiXe", "cboLoai", "cbLoaiXe"));
            string hangCungCap = DocGiaTriControl(LayComboBox("cboHangCungCap", "cboHangSX", "cboHang", "cbHangCungCap"));
            string mauSac = DocGiaTriControl(LayTextBox("txtMauSac", "txtMau"));
            string phanKhoi = DocGiaTriControl(LayTextBox("txtPhanKhoi", "textBox2"));
            string soMay = DocGiaTriControl(LayTextBox("txtSoMay", "txtWebsite"));
            string soKhung = DocGiaTriControl(LayTextBox("txtSoKhung", "txtDiaChi"));
            string trangThai = DocGiaTriControl(LayComboBox("cboTrangThai", "cbTrangThai"));
            if (string.IsNullOrWhiteSpace(trangThai)) trangThai = "Còn hàng";
            string ghiChuRaw = DocGiaTriControl(LayTextBox("txtGhiChu"));
            string ghiChu = string.IsNullOrWhiteSpace(ghiChuRaw) ? "Không có ghi chú" : ghiChuRaw;

            try
            {
                string sql = @"
                    INSERT INTO dbo.Xe
                        (MaXe, TenXe, LoaiXe, HangCungCap, GiaNhap, MauSac, NamSX, PhanKhoi, SoMay, SoKhung, GiaBan, SoLuong, TrangThai, GhiChu)
                    VALUES
                        (@MaXe, @TenXe, @LoaiXe, @HangCungCap, @GiaNhap, @MauSac, @NamSX, @PhanKhoi, @SoMay, @SoKhung, @GiaBan, @SoLuong, @TrangThai, @GhiChu)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaXe", maMoi);
                    cmd.Parameters.AddWithValue("@TenXe", tenXe);
                    cmd.Parameters.AddWithValue("@LoaiXe", loaiXe);
                    cmd.Parameters.AddWithValue("@HangCungCap", hangCungCap);
                    cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                    cmd.Parameters.AddWithValue("@MauSac", mauSac);
                    cmd.Parameters.AddWithValue("@NamSX", namSx);
                    cmd.Parameters.AddWithValue("@PhanKhoi", phanKhoi);
                    cmd.Parameters.AddWithValue("@SoMay", soMay);
                    cmd.Parameters.AddWithValue("@SoKhung", soKhung);
                    cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TaiDuLieuTuSQL();
                LamMoiNhapLieu();
                MessageBox.Show("Đã thêm xe [" + maMoi + " - " + tenXe + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu vào SQL: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            DataGridView dgv = LayGrid();
            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");

            if (txtMa != null && string.IsNullOrWhiteSpace(txtMa.Text) && dgv != null && dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
            {
                txtMa.Text = LayGiaTriO(dgv, dgv.CurrentRow, "colMaXe", 1);
            }

            decimal giaNhap, giaBan;
            int namSx, soLuong;
            if (!KiemTraDuLieu(true, out giaNhap, out namSx, out giaBan, out soLuong)) return;

            string maCanSua = txtMa != null ? txtMa.Text.Trim() : "";
            string tenXe = DocGiaTriControl(LayTextBox("txtTenXe", "txtTen"));
            string loaiXe = DocGiaTriControl(LayComboBox("cboLoaiXe", "cboLoai", "cbLoaiXe"));
            string hangCungCap = DocGiaTriControl(LayComboBox("cboHangCungCap", "cboHangSX", "cboHang", "cbHangCungCap"));
            string mauSac = DocGiaTriControl(LayTextBox("txtMauSac", "txtMau"));
            string phanKhoi = DocGiaTriControl(LayTextBox("txtPhanKhoi", "textBox2"));
            string soMay = DocGiaTriControl(LayTextBox("txtSoMay", "txtWebsite"));
            string soKhung = DocGiaTriControl(LayTextBox("txtSoKhung", "txtDiaChi"));
            string trangThai = DocGiaTriControl(LayComboBox("cboTrangThai", "cbTrangThai"));
            if (string.IsNullOrWhiteSpace(trangThai)) trangThai = "Còn hàng";
            string ghiChuRaw = DocGiaTriControl(LayTextBox("txtGhiChu"));
            string ghiChu = string.IsNullOrWhiteSpace(ghiChuRaw) ? "Không có ghi chú" : ghiChuRaw;

            try
            {
                string sql = @"
                    UPDATE dbo.Xe
                    SET
                        TenXe       = @TenXe,
                        LoaiXe      = @LoaiXe,
                        HangCungCap = @HangCungCap,
                        GiaNhap     = @GiaNhap,
                        MauSac      = @MauSac,
                        NamSX       = @NamSX,
                        PhanKhoi    = @PhanKhoi,
                        SoMay       = @SoMay,
                        SoKhung     = @SoKhung,
                        GiaBan      = @GiaBan,
                        SoLuong     = @SoLuong,
                        TrangThai   = @TrangThai,
                        GhiChu      = @GhiChu
                    WHERE MaXe = @MaXe";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaXe", maCanSua);
                    cmd.Parameters.AddWithValue("@TenXe", tenXe);
                    cmd.Parameters.AddWithValue("@LoaiXe", loaiXe);
                    cmd.Parameters.AddWithValue("@HangCungCap", hangCungCap);
                    cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                    cmd.Parameters.AddWithValue("@MauSac", mauSac);
                    cmd.Parameters.AddWithValue("@NamSX", namSx);
                    cmd.Parameters.AddWithValue("@PhanKhoi", phanKhoi);
                    cmd.Parameters.AddWithValue("@SoMay", soMay);
                    cmd.Parameters.AddWithValue("@SoKhung", soKhung);
                    cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        MessageBox.Show("Lỗi: Không tìm thấy mã xe [" + maCanSua + "] để cập nhật.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                TaiDuLieuTuSQL();
                MessageBox.Show("Đã cập nhật xe [" + maCanSua + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu SQL: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            DataGridView dgv = LayGrid();
            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");
            string maCanXoa = txtMa != null ? txtMa.Text.Trim() : "";

            if (string.IsNullOrEmpty(maCanXoa) && dgv != null && dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
            {
                maCanXoa = LayGiaTriO(dgv, dgv.CurrentRow, "colMaXe", 1).Trim();
            }

            if (string.IsNullOrEmpty(maCanXoa))
            {
                MessageBox.Show("Lỗi: Hãy chọn một xe trong danh sách trước khi xóa.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenXe = DocGiaTriControl(LayTextBox("txtTenXe", "txtTen"));
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa xe [" + maCanXoa + " - " + tenXe + "]?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                string sql = "DELETE FROM dbo.Xe WHERE MaXe = @MaXe";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaXe", maCanXoa);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TaiDuLieuTuSQL();
                LamMoiNhapLieu();
                MessageBox.Show("Đã xóa xe [" + maCanXoa + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu SQL: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            if (txtTk != null) txtTk.Clear();

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null && cboLocLoai.Items.Count > 0) cboLocLoai.SelectedIndex = 0;

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null && cboLocHang.Items.Count > 0) cboLocHang.SelectedIndex = 0;

            ComboBox cboLocTt = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTt != null && cboLocTt.Items.Count > 0) cboLocTt.SelectedIndex = 0;

            if (dtXe != null && dtXe.DefaultView != null)
            {
                dtXe.DefaultView.RowFilter = string.Empty;
            }

            TaiDuLieuTuSQL();
            LamMoiNhapLieu();

            DataGridView dgv = LayGrid();
            if (dgv != null) dgv.ClearSelection();
        }

        private void DgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = LayGrid();
            if (dgv == null || e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count) return;
            DoDuLieuLenForm(dgv.Rows[e.RowIndex]);
        }

        private void CboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (dtXe == null || dtXe.DefaultView == null) return;

            List<string> dieuKien = new List<string>();

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null && cboLocLoai.SelectedIndex > 0)
            {
                string loai = cboLocLoai.Text.Trim().Replace("'", "''");
                dieuKien.Add("[Loại xe] = '" + loai + "'");
            }

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null && cboLocHang.SelectedIndex > 0)
            {
                string hang = cboLocHang.Text.Trim().Replace("'", "''");
                dieuKien.Add("[Hãng cung cấp] = '" + hang + "'");
            }

            ComboBox cboLocTt = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTt != null && cboLocTt.SelectedIndex > 0)
            {
                string tt = cboLocTt.Text.Trim().Replace("'", "''");
                dieuKien.Add("[TrangThai] = '" + tt + "'");
            }

            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            string tuKhoa = txtTk != null ? txtTk.Text.Trim().Replace("'", "''") : "";
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                int soStt;
                if (int.TryParse(tuKhoa, out soStt))
                {
                    dieuKien.Add("[STT] = " + soStt);
                }
                else
                {
                    dieuKien.Add(
                        "([Mã xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Tên xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Loại xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Hãng cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                        "[Màu sắc] LIKE '%" + tuKhoa + "%' OR " +
                        "[Phân khối] LIKE '%" + tuKhoa + "%' OR " +
                        "[Số máy] LIKE '%" + tuKhoa + "%' OR " +
                        "[Số khung] LIKE '%" + tuKhoa + "%' OR " +
                        "[TrangThai] LIKE '%" + tuKhoa + "%' OR " +
                        "[Ghi chú] LIKE '%" + tuKhoa + "%')");
                }
            }

            dtXe.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
        }
    }
}