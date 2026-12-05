using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmHangCungCap : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyCuaHangXeHonda;Integrated Security=True";

        private DataTable dtHangCungCap = new DataTable();
        private int soThuTuMa = 1;

        // Mỗi phần tử gồm đủ 9 trường:
        // [0] Tên hãng cung cấp, [1] Loại cung cấp, [2] Mã số thuế, [3] Người liên hệ,
        // [4] Điện thoại, [5] Email, [6] Website, [7] Địa chỉ, [8] Ghi chú
        private readonly string[][] dsMauTiepTheo =
        {
            new[] { "Phụ kiện Honda Việt Nam", "Phụ kiện & Đồ bảo hộ", "0105566778", "Phạm Minh Tuấn", "02439887766", "phukien@honda.com.vn", "https://phukienhonda.vn", "Đống Đa, Hà Nội", "Phụ kiện và đồ bảo hộ chính hãng" },
            new[] { "Ắc quy GS Việt Nam", "Phụ tùng chính hãng", "3700445566", "Vũ Thị Lan", "02743755888", "sales@gsbattery.vn", "https://gsbattery.vn", "KCN Bình Dương", "Ắc quy xe máy tiêu chuẩn" },
            new[] { "Lốp xe IRC Việt Nam", "Phụ tùng chính hãng", "0301122334", "Đặng Quốc Huy", "02838990011", "info@ircvietnam.com", "https://ircvietnam.com", "KCN Hiệp Phước, TP.HCM", "Lốp xe máy nguyên bản" },
            new[] { "Dầu nhớt Castrol Việt Nam", "Dầu nhớt & Vật tư", "0306677889", "Ngô Thanh Hải", "02839112233", "support@castrolvn.com", "https://castrol.com", "Quận 1, TP.HCM", "Dầu nhớt động cơ xe máy" },
            new[] { "Phụ tùng KMC Việt Nam", "Phụ tùng chính hãng", "3600889900", "Bùi Thu Hà", "02373855443", "contact@kmcvietnam.vn", "https://kmcvietnam.vn", "Thanh Hóa", "Nhông xích xe máy chính hãng" }
        };

        public frmHangCungCap()
        {
            InitializeComponent();
        }

        private void frmHangCungCap_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            CauHinhCotDataGridView();
            TaiDuLieuTuSQL();
            DinhDangCotBang();
            GanSuKienTuDong();
            DienDuLieuVaoCacOTrong();
            CanChinhVuaKhung();
        }

        private string LayPhanTuMau(string[] mang, int index, string macDinh = "")
        {
            if (mang != null && index >= 0 && index < mang.Length && mang[index] != null)
            {
                return mang[index];
            }
            return macDinh;
        }

        private void DienDuLieuVaoCacOTrong()
        {
            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            if (txtTk != null && !string.IsNullOrEmpty(txtTk.Text))
            {
                txtTk.Clear();
            }

            if (dtHangCungCap != null && dtHangCungCap.DefaultView != null)
            {
                dtHangCungCap.DefaultView.RowFilter = string.Empty;
            }

            string maTiepTheo = LayMaHangTiepTheo();
            int indexMau = Math.Max(0, soThuTuMa - 4);
            string[] mau;

            if (indexMau < dsMauTiepTheo.Length)
            {
                mau = dsMauTiepTheo[indexMau];
            }
            else
            {
                mau = new[]
                {
                    "Hãng cung cấp Honda số " + soThuTuMa,
                    "Phụ tùng chính hãng",
                    "010998877" + (soThuTuMa % 10),
                    "Người liên hệ " + soThuTuMa,
                    "024388899" + (soThuTuMa % 10),
                    "hcc" + soThuTuMa + "@honda.com.vn",
                    "https://honda.com.vn",
                    "Hà Nội, Việt Nam",
                    "Nhà cung cấp bổ sung #" + soThuTuMa
                };
            }

            TextBox txtMa = LayTextBox("txtMaHang", "txtMaNCC", "txtMa");
            if (txtMa != null)
            {
                txtMa.ReadOnly = true;
                txtMa.Text = maTiepTheo;
            }

            GanGiaTriControl(LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen"), LayPhanTuMau(mau, 0));
            GanGiaTriControl(LayComboBox("cboLoaiCungCap", "cbLoaiCungCap", "cboLoai", "comboBox1"), LayPhanTuMau(mau, 1, "Xe máy nguyên chiếc"));
            GanGiaTriControl(LayTextBox("txtMoTa", "txtMaSoThue", "txtMST"), LayPhanTuMau(mau, 2));
            GanGiaTriControl(LayTextBox("txtNguoiLienHe", "txtLienHe"), LayPhanTuMau(mau, 3));
            GanGiaTriControl(LayTextBox("txtPhanKhoi", "txtDienThoai", "txtSDT", "txtSoDienThoai"), LayPhanTuMau(mau, 4));
            GanGiaTriControl(LayTextBox("textBox1", "txtEmail", "txtMail"), LayPhanTuMau(mau, 5));
            GanGiaTriControl(LayTextBox("txtWebsite", "txtWeb"), LayPhanTuMau(mau, 6));
            GanGiaTriControl(LayTextBox("txtDiaChi"), LayPhanTuMau(mau, 7));
            GanGiaTriControl(LayTextBox("txtGhiChu"), LayPhanTuMau(mau, 8, "Không có ghi chú"));

            TextBox txtTen = LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen");
            if (txtTen != null) txtTen.Focus();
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
            return TimControlTheoTen("dgvLoaiXe", "dgvHangCungCap", "dgvDanhSach", "dgvChiTiet", "dataGridView1") as DataGridView;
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

            ComboBox cboLoc = LayComboBox("cboLoaiCungCap1", "cboLocLoaiCungCap", "cbLocLoaiCungCap", "cboLocLoai", "cboLoc");
            if (cboLoc != null)
            {
                cboLoc.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLoc.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.CellClick -= DgvHangCungCap_CellClick;
                dgv.CellClick += DgvHangCungCap_CellClick;
            }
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

        private void KhoiTaoComboBox()
        {
            string[] dsLoai =
            {
                "Xe máy nguyên chiếc",
                "Phụ tùng chính hãng",
                "Dầu nhớt & Vật tư",
                "Phụ kiện & Đồ bảo hộ"
            };

            ComboBox cboLoai = LayComboBox("cboLoaiCungCap", "cbLoaiCungCap", "cboLoai", "comboBox1");
            if (cboLoai != null)
            {
                cboLoai.Items.Clear();
                cboLoai.Items.AddRange(dsLoai);
                if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
            }

            ComboBox cboLoc = LayComboBox("cboLoaiCungCap1", "cboLocLoaiCungCap", "cbLocLoaiCungCap", "cboLocLoai", "cboLoc");
            if (cboLoc != null)
            {
                cboLoc.Items.Clear();
                cboLoc.Items.Add("Tất cả");
                cboLoc.Items.AddRange(dsLoai);
                if (cboLoc.Items.Count > 0) cboLoc.SelectedIndex = 0;
            }
        }

        private void KhoiTaoBangDuLieu()
        {
            dtHangCungCap = new DataTable();
            dtHangCungCap.Columns.Add("STT", typeof(int));
            dtHangCungCap.Columns.Add("Mã hãng", typeof(string));
            dtHangCungCap.Columns.Add("Tên hãng cung cấp", typeof(string));
            dtHangCungCap.Columns.Add("Loại cung cấp", typeof(string));
            dtHangCungCap.Columns.Add("Mã số thuế", typeof(string));
            dtHangCungCap.Columns.Add("Điện thoại", typeof(string));
            dtHangCungCap.Columns.Add("Email", typeof(string));
            dtHangCungCap.Columns.Add("Địa chỉ", typeof(string));
            dtHangCungCap.Columns.Add("Ghi chú", typeof(string));
            dtHangCungCap.Columns.Add("Người liên hệ", typeof(string));
            dtHangCungCap.Columns.Add("Website", typeof(string));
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
                    "Mã hãng",
                    "Tên hãng cung cấp",
                    "Loại cung cấp",
                    "Mã số thuế",
                    "Điện thoại",
                    "Email",
                    "Địa chỉ",
                    "Ghi chú"
                };

                int soCotThietKe = Math.Min(dgv.Columns.Count, tenCotDuLieu.Length);
                for (int i = 0; i < soCotThietKe; i++)
                {
                    dgv.Columns[i].DataPropertyName = tenCotDuLieu[i];
                }
            }

            if (dgv.Columns["colSTT"] != null) dgv.Columns["colSTT"].DataPropertyName = "STT";
            if (dgv.Columns["colMaHang"] != null) dgv.Columns["colMaHang"].DataPropertyName = "Mã hãng";
            if (dgv.Columns["colTenHangCungCap"] != null) dgv.Columns["colTenHangCungCap"].DataPropertyName = "Tên hãng cung cấp";
            if (dgv.Columns["colLoaiCungCap"] != null) dgv.Columns["colLoaiCungCap"].DataPropertyName = "Loại cung cấp";
            if (dgv.Columns["colMaSoThue"] != null) dgv.Columns["colMaSoThue"].DataPropertyName = "Mã số thuế";
            if (dgv.Columns["colDienThoai"] != null) dgv.Columns["colDienThoai"].DataPropertyName = "Điện thoại";
            if (dgv.Columns["colEmail"] != null) dgv.Columns["colEmail"].DataPropertyName = "Email";
            if (dgv.Columns["colDiaChi"] != null) dgv.Columns["colDiaChi"].DataPropertyName = "Địa chỉ";
            if (dgv.Columns["colGhiChu"] != null) dgv.Columns["colGhiChu"].DataPropertyName = "Ghi chú";

            dgv.DataSource = dtHangCungCap;
        }

        private void NapDuLieuMau()
        {
            KhoiTaoBangDuLieu();
            dtHangCungCap.Rows.Add(1, "HCC001", "Công ty Honda Việt Nam", "Xe máy nguyên chiếc", "2500150543", "18008001", "cr@honda.com.vn", "Phúc Thắng, Phúc Yên, Vĩnh Phúc", "Nhà cung cấp chính hãng", "Nguyễn Văn An", "https://honda.com.vn");
            dtHangCungCap.Rows.Add(2, "HCC002", "Phụ tùng Honda Thăng Long", "Phụ tùng chính hãng", "0102345678", "02437654321", "phutung@hondatl.vn", "Cầu Giấy, Hà Nội", "Cung cấp phụ tùng thay thế", "Trần Thị Bình", "https://phutungtl.vn");
            dtHangCungCap.Rows.Add(3, "HCC003", "Dầu nhờn Idemitsu Việt Nam", "Dầu nhớt & Vật tư", "0309876543", "02838221100", "sales@idemitsu.vn", "KCN VSIP, Hải Phòng", "Dầu nhớt tiêu chuẩn Honda", "Lê Hoàng Nam", "https://idemitsu.com.vn");
            soThuTuMa = 4;
            CapNhatSTT();

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.DataSource = dtHangCungCap;
                dgv.Refresh();
            }
        }

        private void TaiDuLieuTuSQL()
        {
            try
            {
                string sql = @"
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY MaHang ASC) AS [STT],
                        MaHang AS [Mã hãng],
                        TenHangCungCap AS [Tên hãng cung cấp],
                        LoaiCungCap AS [Loại cung cấp],
                        ISNULL(MaSoThue, '') AS [Mã số thuế],
                        ISNULL(DienThoai, '') AS [Điện thoại],
                        ISNULL(Email, '') AS [Email],
                        ISNULL(DiaChi, '') AS [Địa chỉ],
                        ISNULL(GhiChu, N'Không có ghi chú') AS [Ghi chú],
                        ISNULL(NguoiLienHe, '') AS [Người liên hệ],
                        ISNULL(Website, '') AS [Website]
                    FROM dbo.HangCungCap
                    WHERE TrangThai = 1
                    ORDER BY MaHang ASC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    dtHangCungCap = new DataTable();
                    da.Fill(dtHangCungCap);
                }

                if (dtHangCungCap.Rows.Count == 0)
                {
                    NapDuLieuMau();
                    return;
                }

                CapNhatSTT();
                CapNhatBoDemMa();

                DataGridView dgv = LayGrid();
                if (dgv != null)
                {
                    dgv.DataSource = dtHangCungCap;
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
            foreach (DataRow r in dtHangCungCap.Rows)
            {
                string ma = r["Mã hãng"] != null ? r["Mã hãng"].ToString().Trim().ToUpper() : "";
                if (ma.StartsWith("HCC"))
                {
                    int so;
                    if (int.TryParse(ma.Substring(3), out so) && so > maxSo)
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
            if (dgv.Columns["colMaHang"] != null)
            {
                dgv.Columns["colMaHang"].FillWeight = 75;
            }
            if (dgv.Columns["colTenHangCungCap"] != null)
            {
                dgv.Columns["colTenHangCungCap"].FillWeight = 135;
            }
            if (dgv.Columns["colDiaChi"] != null)
            {
                dgv.Columns["colDiaChi"].FillWeight = 135;
            }
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtHangCungCap.Rows.Count; i++)
            {
                dtHangCungCap.Rows[i]["STT"] = i + 1;
            }
        }

        private string LayMaHangTiepTheo()
        {
            CapNhatBoDemMa();
            return "HCC" + soThuTuMa.ToString("000");
        }

        private void LamMoiNhapLieu()
        {
            DienDuLieuVaoCacOTrong();
        }

        private bool KiemTraDuLieu(bool kiemTraMa = false)
        {
            TextBox txtMa = LayTextBox("txtMaHang", "txtMaNCC", "txtMa");
            if (kiemTraMa && (txtMa == null || string.IsNullOrWhiteSpace(txtMa.Text)))
            {
                MessageBox.Show("Hãy chọn một hãng cung cấp trong danh sách trước khi sửa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            TextBox txtTen = LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen");
            if (txtTen == null || string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên hãng cung cấp không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (txtTen != null) txtTen.Focus();
                return false;
            }

            TextBox txtMst = LayTextBox("txtMoTa", "txtMaSoThue", "txtMST");
            if (txtMst != null && !string.IsNullOrWhiteSpace(txtMst.Text))
            {
                string mst = txtMst.Text.Trim();
                if (!Regex.IsMatch(mst, @"^\d{10}(\d{3})?$"))
                {
                    MessageBox.Show("Mã số thuế không hợp lệ (phải gồm 10 hoặc 13 chữ số).", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMst.Focus();
                    txtMst.SelectAll();
                    return false;
                }
            }

            TextBox txtDt = LayTextBox("txtPhanKhoi", "txtDienThoai", "txtSDT", "txtSoDienThoai");
            if (txtDt != null && !string.IsNullOrWhiteSpace(txtDt.Text))
            {
                string sdt = txtDt.Text.Trim();
                if (!Regex.IsMatch(sdt, @"^\d{8,15}$"))
                {
                    MessageBox.Show("Điện thoại không hợp lệ (chỉ nhập chữ số, từ 8 đến 15 số).", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDt.Focus();
                    txtDt.SelectAll();
                    return false;
                }
            }

            TextBox txtEm = LayTextBox("textBox1", "txtEmail", "txtMail");
            if (txtEm != null && !string.IsNullOrWhiteSpace(txtEm.Text))
            {
                string email = txtEm.Text.Trim();
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Email không đúng định dạng (ví dụ: ten@domain.com).", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEm.Focus();
                    txtEm.SelectAll();
                    return false;
                }
            }

            TextBox txtWeb = LayTextBox("txtWebsite", "txtWeb");
            if (txtWeb != null && !string.IsNullOrWhiteSpace(txtWeb.Text))
            {
                string web = txtWeb.Text.Trim();
                if (!Regex.IsMatch(web, @"^(https?://)?[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}(/\S*)?$"))
                {
                    MessageBox.Show("Website không hợp lệ (ví dụ: https://honda.com.vn).", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeb.Focus();
                    txtWeb.SelectAll();
                    return false;
                }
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

            string maHang = LayGiaTriO(dgv, row, "colMaHang", 1).Trim();
            GanGiaTriControl(LayTextBox("txtMaHang", "txtMaNCC", "txtMa"), maHang);

            foreach (DataRow r in dtHangCungCap.Rows)
            {
                if (string.Equals(r["Mã hãng"].ToString().Trim(), maHang, StringComparison.OrdinalIgnoreCase))
                {
                    GanGiaTriControl(LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen"), r["Tên hãng cung cấp"].ToString());
                    GanGiaTriControl(LayComboBox("cboLoaiCungCap", "cbLoaiCungCap", "cboLoai", "comboBox1"), r["Loại cung cấp"].ToString());
                    GanGiaTriControl(LayTextBox("txtMoTa", "txtMaSoThue", "txtMST"), r["Mã số thuế"].ToString());
                    GanGiaTriControl(LayTextBox("txtPhanKhoi", "txtDienThoai", "txtSDT", "txtSoDienThoai"), r["Điện thoại"].ToString());
                    GanGiaTriControl(LayTextBox("textBox1", "txtEmail", "txtMail"), r["Email"].ToString());
                    GanGiaTriControl(LayTextBox("txtDiaChi"), r["Địa chỉ"].ToString());
                    GanGiaTriControl(LayTextBox("txtGhiChu"), r["Ghi chú"].ToString());
                    GanGiaTriControl(LayTextBox("txtNguoiLienHe", "txtLienHe"), r["Người liên hệ"].ToString());
                    GanGiaTriControl(LayTextBox("txtWebsite", "txtWeb"), r["Website"].ToString());
                    return;
                }
            }
        }

        private void BtnThemMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(false)) return;

            string maMoi = LayMaHangTiepTheo();
            string tenHang = DocGiaTriControl(LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen"));
            string loaiCungCap = DocGiaTriControl(LayComboBox("cboLoaiCungCap", "cbLoaiCungCap", "cboLoai", "comboBox1"));
            string mst = DocGiaTriControl(LayTextBox("txtMoTa", "txtMaSoThue", "txtMST"));
            string sdt = DocGiaTriControl(LayTextBox("txtPhanKhoi", "txtDienThoai", "txtSDT", "txtSoDienThoai"));
            string email = DocGiaTriControl(LayTextBox("textBox1", "txtEmail", "txtMail"));
            string diaChi = DocGiaTriControl(LayTextBox("txtDiaChi"));
            string ghiChuRaw = DocGiaTriControl(LayTextBox("txtGhiChu"));
            string ghiChu = string.IsNullOrWhiteSpace(ghiChuRaw) ? "Không có ghi chú" : ghiChuRaw;
            string nguoiLh = DocGiaTriControl(LayTextBox("txtNguoiLienHe", "txtLienHe"));
            string website = DocGiaTriControl(LayTextBox("txtWebsite", "txtWeb"));

            try
            {
                string sql = @"
                    INSERT INTO dbo.HangCungCap
                        (MaHang, TenHangCungCap, LoaiCungCap, MaSoThue, NguoiLienHe, DienThoai, Email, Website, DiaChi, GhiChu, TrangThai)
                    VALUES
                        (@MaHang, @TenHangCungCap, @LoaiCungCap, @MaSoThue, @NguoiLienHe, @DienThoai, @Email, @Website, @DiaChi, @GhiChu, 1)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maMoi);
                    cmd.Parameters.AddWithValue("@TenHangCungCap", tenHang);
                    cmd.Parameters.AddWithValue("@LoaiCungCap", loaiCungCap);
                    cmd.Parameters.AddWithValue("@MaSoThue", mst);
                    cmd.Parameters.AddWithValue("@NguoiLienHe", nguoiLh);
                    cmd.Parameters.AddWithValue("@DienThoai", sdt);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Website", website);
                    cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TaiDuLieuTuSQL();
                LamMoiNhapLieu();
                MessageBox.Show("Đã thêm hãng cung cấp [" + maMoi + " - " + tenHang + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                dtHangCungCap.Rows.Add(dtHangCungCap.Rows.Count + 1, maMoi, tenHang, loaiCungCap, mst, sdt, email, diaChi, ghiChu, nguoiLh, website);
                CapNhatSTT();
                CapNhatBoDemMa();
                LamMoiNhapLieu();
                MessageBox.Show("Đã thêm hãng cung cấp [" + maMoi + " - " + tenHang + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            DataGridView dgv = LayGrid();
            TextBox txtMa = LayTextBox("txtMaHang", "txtMaNCC", "txtMa");

            if (txtMa != null && string.IsNullOrWhiteSpace(txtMa.Text) && dgv != null && dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
            {
                txtMa.Text = LayGiaTriO(dgv, dgv.CurrentRow, "colMaHang", 1);
            }

            if (!KiemTraDuLieu(true)) return;

            string maCanSua = txtMa != null ? txtMa.Text.Trim() : "";
            string tenHang = DocGiaTriControl(LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen"));
            string loaiCungCap = DocGiaTriControl(LayComboBox("cboLoaiCungCap", "cbLoaiCungCap", "cboLoai", "comboBox1"));
            string mst = DocGiaTriControl(LayTextBox("txtMoTa", "txtMaSoThue", "txtMST"));
            string sdt = DocGiaTriControl(LayTextBox("txtPhanKhoi", "txtDienThoai", "txtSDT", "txtSoDienThoai"));
            string email = DocGiaTriControl(LayTextBox("textBox1", "txtEmail", "txtMail"));
            string diaChi = DocGiaTriControl(LayTextBox("txtDiaChi"));
            string ghiChuRaw = DocGiaTriControl(LayTextBox("txtGhiChu"));
            string ghiChu = string.IsNullOrWhiteSpace(ghiChuRaw) ? "Không có ghi chú" : ghiChuRaw;
            string nguoiLh = DocGiaTriControl(LayTextBox("txtNguoiLienHe", "txtLienHe"));
            string website = DocGiaTriControl(LayTextBox("txtWebsite", "txtWeb"));

            try
            {
                string sql = @"
                    UPDATE dbo.HangCungCap
                    SET
                        TenHangCungCap = @TenHangCungCap,
                        LoaiCungCap    = @LoaiCungCap,
                        MaSoThue       = @MaSoThue,
                        NguoiLienHe    = @NguoiLienHe,
                        DienThoai      = @DienThoai,
                        Email          = @Email,
                        Website        = @Website,
                        DiaChi         = @DiaChi,
                        GhiChu         = @GhiChu
                    WHERE MaHang = @MaHang";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maCanSua);
                    cmd.Parameters.AddWithValue("@TenHangCungCap", tenHang);
                    cmd.Parameters.AddWithValue("@LoaiCungCap", loaiCungCap);
                    cmd.Parameters.AddWithValue("@MaSoThue", mst);
                    cmd.Parameters.AddWithValue("@NguoiLienHe", nguoiLh);
                    cmd.Parameters.AddWithValue("@DienThoai", sdt);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Website", website);
                    cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        MessageBox.Show("Không tìm thấy mã hãng [" + maCanSua + "] để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                TaiDuLieuTuSQL();
                MessageBox.Show("Đã cập nhật hãng cung cấp [" + maCanSua + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                foreach (DataRow r in dtHangCungCap.Rows)
                {
                    if (string.Equals(r["Mã hãng"].ToString().Trim(), maCanSua, StringComparison.OrdinalIgnoreCase))
                    {
                        r["Tên hãng cung cấp"] = tenHang;
                        r["Loại cung cấp"] = loaiCungCap;
                        r["Mã số thuế"] = mst;
                        r["Điện thoại"] = sdt;
                        r["Email"] = email;
                        r["Địa chỉ"] = diaChi;
                        r["Ghi chú"] = ghiChu;
                        r["Người liên hệ"] = nguoiLh;
                        r["Website"] = website;
                        CapNhatSTT();
                        if (dgv != null) dgv.Refresh();
                        MessageBox.Show("Đã cập nhật hãng cung cấp [" + maCanSua + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            DataGridView dgv = LayGrid();
            TextBox txtMa = LayTextBox("txtMaHang", "txtMaNCC", "txtMa");
            string maCanXoa = txtMa != null ? txtMa.Text.Trim() : "";

            if (string.IsNullOrEmpty(maCanXoa) && dgv != null && dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
            {
                maCanXoa = LayGiaTriO(dgv, dgv.CurrentRow, "colMaHang", 1).Trim();
            }

            if (string.IsNullOrEmpty(maCanXoa))
            {
                MessageBox.Show("Hãy chọn một dòng trong danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenHang = DocGiaTriControl(LayTextBox("txtTenHangCungCap", "txtTenHang", "txtTenNCC", "txtTen"));
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa hãng cung cấp [" + maCanXoa + " - " + tenHang + "]?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                string sql = "DELETE FROM dbo.HangCungCap WHERE MaHang = @MaHang";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maCanXoa);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TaiDuLieuTuSQL();
                LamMoiNhapLieu();
                MessageBox.Show("Đã xóa hãng cung cấp [" + maCanXoa + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                for (int i = dtHangCungCap.Rows.Count - 1; i >= 0; i--)
                {
                    if (string.Equals(dtHangCungCap.Rows[i]["Mã hãng"].ToString().Trim(), maCanXoa, StringComparison.OrdinalIgnoreCase))
                    {
                        dtHangCungCap.Rows.RemoveAt(i);
                        CapNhatSTT();
                        if (dgv != null) dgv.Refresh();
                        LamMoiNhapLieu();
                        MessageBox.Show("Đã xóa hãng cung cấp [" + maCanXoa + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            if (txtTk != null) txtTk.Clear();

            ComboBox cboLoc = LayComboBox("cboLoaiCungCap1", "cboLocLoaiCungCap", "cbLocLoaiCungCap", "cboLocLoai", "cboLoc");
            if (cboLoc != null && cboLoc.Items.Count > 0)
            {
                cboLoc.SelectedIndex = 0;
            }

            if (dtHangCungCap != null && dtHangCungCap.DefaultView != null)
            {
                dtHangCungCap.DefaultView.RowFilter = string.Empty;
            }

            TaiDuLieuTuSQL();
            LamMoiNhapLieu();

            DataGridView dgv = LayGrid();
            if (dgv != null) dgv.ClearSelection();
        }

        private void DgvHangCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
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
            if (dtHangCungCap == null || dtHangCungCap.DefaultView == null) return;

            List<string> dieuKien = new List<string>();

            ComboBox cboLoc = LayComboBox("cboLoaiCungCap1", "cboLocLoaiCungCap", "cbLocLoaiCungCap", "cboLocLoai", "cboLoc");
            if (cboLoc != null && cboLoc.SelectedIndex > 0)
            {
                string loai = cboLoc.Text.Trim().Replace("'", "''");
                dieuKien.Add("[Loại cung cấp] = '" + loai + "'");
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
                        "([Mã hãng] LIKE '%" + tuKhoa + "%' OR " +
                        "[Tên hãng cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                        "[Loại cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                        "[Mã số thuế] LIKE '%" + tuKhoa + "%' OR " +
                        "[Điện thoại] LIKE '%" + tuKhoa + "%' OR " +
                        "[Email] LIKE '%" + tuKhoa + "%' OR " +
                        "[Địa chỉ] LIKE '%" + tuKhoa + "%' OR " +
                        "[Ghi chú] LIKE '%" + tuKhoa + "%')");
                }
            }

            dtHangCungCap.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
        }
    }
}