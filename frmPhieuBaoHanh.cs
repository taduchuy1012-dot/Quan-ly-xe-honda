using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace quan_ly_honda
{
    public partial class frmPhieuBaoHanh : Form
    {
        class KhachHang
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }
            public string HienThi { get { return Ma + " - " + Ten; } }
        }

        CultureInfo vi = new CultureInfo("vi-VN");
        int soPhieu = 1;
        const int SO_NAM_BAO_HANH = 3;            // bảo hành 3 năm kể từ ngày mua
        const decimal PHI_MOI_HANG_MUC = 150000;  // chỉ tính khi hết hạn bảo hành (số mẫu, tự chỉnh)

        List<KhachHang> dsKH = new List<KhachHang> {
            new KhachHang { Ma = "KH001", Ten = "Nguyễn Văn Bình", Sdt = "0901000000", DiaChi = "Hà Nội" },
            new KhachHang { Ma = "KH002", Ten = "Trần Thị Lan",    Sdt = "0911111111", DiaChi = "Hải Phòng" },
        };

        public frmPhieuBaoHanh()
        {
            InitializeComponent();

            Load += frmPhieuBaoHanh_Load;
            cboKhachHang.SelectedIndexChanged += (s, e) => CapNhatKhachHang();
            cboDieuKien.SelectedIndexChanged += (s, e) => TinhTongChiPhi();
            btnKiemTra.Click += btnKiemTra_Click;

            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;
            dgvChiTiet.CurrentCellDirtyStateChanged += dgvChiTiet_CurrentCellDirtyStateChanged;
            dgvChiTiet.CellValueChanged += (s, e) => TinhTongChiPhi();
            dgvChiTiet.RowsRemoved += (s, e) => TinhTongChiPhi();
            dgvChiTiet.DataError += (s, e) => e.ThrowException = false;

            btnLuu.Click += btnLuu_Click;
            btnIn.Click += btnIn_Click;
            btnHuy.Click += btnHuy_Click;
            btnLamMoi.Click += (s, e) => LamMoi();
            btnThoat.Click += (s, e) => Close();
        }

        private void frmPhieuBaoHanh_Load(object sender, EventArgs e)
        {
            cboNhanVien.Items.AddRange(new object[] { "Nguyễn Văn An", "Lê Thị Hoa" });

            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "HienThi";

            cboTenXe.Items.AddRange(new object[] { "Honda Vision", "Honda Lead", "Honda Wave Alpha", "Honda SH Mode" });
            cboMauSac.Items.AddRange(new object[] { "Trắng", "Đen", "Đỏ", "Xanh" });
            cboDieuKien.Items.AddRange(new object[] { "Trong thời hạn bảo hành", "Hết hạn bảo hành" });
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });

            colHangMuc.Items.AddRange(new object[] {
                "Động cơ", "Hệ thống điện", "Hệ thống phanh", "Hộp số / côn", "Hệ thống treo", "Khác" });
            colTrangThai.Items.AddRange(new object[] { "Chờ xử lý", "Đang xử lý", "Đã hoàn thành" });

            LamMoi();
            CapNhatKhachHang();
            NapDuLieuMau();
        }

        // Dữ liệu mẫu giống ảnh, xóa hàm này khi nối SQL Server
        private void NapDuLieuMau()
        {
            dtpNgayMua.Value = new DateTime(2026, 1, 1);
            dgvChiTiet.Rows.Add(null, "Động cơ", "Tiếng kêu lạ", "1 giờ", "Đang xử lý");
            dgvChiTiet.Rows.Add(null, "Hệ thống điện", "Không lên đèn", "0.5 giờ", "Đã hoàn thành");
        }

        private void LamMoi()
        {
            txtMaPhieu.Text = "BH" + soPhieu.ToString("000");
            dtpNgayLap.Value = DateTime.Now;
            dtpNgayMua.Value = DateTime.Today;

            cboNhanVien.SelectedIndex = 0;
            cboKhachHang.SelectedIndex = 0;
            cboTenXe.SelectedIndex = 0;
            cboMauSac.SelectedIndex = 0;
            cboDieuKien.SelectedIndex = 0;
            cboHinhThuc.SelectedIndex = 0;

            txtSoKhung.Clear();
            txtSoMay.Clear();
            dgvChiTiet.Rows.Clear();
            TinhTongChiPhi();
        }

        private void CapNhatKhachHang()
        {
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;
            txtDienThoai.Text = kh.Sdt;
            txtDiaChi.Text = kh.DiaChi;
        }

        // Tự đánh số STT
        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colSTT.Index
                && !dgvChiTiet.Rows[e.RowIndex].IsNewRow)
            {
                e.Value = e.RowIndex + 1;
                e.FormattingApplied = true;
            }
        }

        // Chọn xong ở ComboBox trong bảng là cập nhật ngay
        private void dgvChiTiet_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvChiTiet.IsCurrentCellDirty && dgvChiTiet.CurrentCell is DataGridViewComboBoxCell)
                dgvChiTiet.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private int DemHangMuc()
        {
            int dem = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                object v = r.Cells["colHangMuc"].Value;
                if (v != null && v.ToString() != "") dem++;
            }
            return dem;
        }

        // Trong hạn: 0 đ. Hết hạn: tính phí theo số hạng mục
        private void TinhTongChiPhi()
        {
            decimal tong = 0;
            if (cboDieuKien.SelectedIndex == 1)
                tong = DemHangMuc() * PHI_MOI_HANG_MUC;
            lblTongChiPhi.Text = tong.ToString("N0", vi) + " đ";
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (DemHangMuc() == 0)
            {
                MessageBox.Show("Phiếu chưa có hạng mục bảo hành để in!");
                return;
            }
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;

            var p = new PhieuIn
            {
                TieuDe = "PHIẾU BẢO HÀNH",
                SoPhieu = txtMaPhieu.Text,
                NgayLap = dtpNgayLap.Value,
                NguoiKy1 = "Nhân viên lập phiếu",
                NguoiKy2 = "Khách hàng"
            };

            var n1 = p.ThemNhom("Thông tin khách hàng:");
            n1.Them("Tên khách hàng:", kh.Ten);
            n1.Them("Số điện thoại:", kh.Sdt);
            n1.Them("Địa chỉ:", kh.DiaChi);

            var n2 = p.ThemNhom("Thông tin xe:");
            n2.Them("Tên xe:", cboTenXe.Text);
            n2.Them("Màu sắc:", cboMauSac.Text);
            n2.Them("Số khung:", txtSoKhung.Text);
            n2.Them("Số máy:", txtSoMay.Text);
            n2.Them("Ngày mua:", dtpNgayMua.Value.ToString("dd/MM/yyyy"));
            n2.Them("Điều kiện bảo hành:", cboDieuKien.Text);

            var n3 = p.ThemNhom("Thông tin phiếu:");
            n3.Them("Nhân viên lập:", cboNhanVien.Text);
            n3.Them("Hình thức thanh toán:", cboHinhThuc.Text);

            p.TenBang = "Chi tiết bảo hành:";
            p.CotBang = new[] { "STT", "Hạng mục bảo hành", "Mô tả lỗi", "Thời gian xử lý", "Trạng thái" };
            p.TiLeCot = new float[] { 0.08f, 0.25f, 0.29f, 0.19f, 0.19f };
            p.CotCanTrai = new[] { 2 };

            int stt = 1;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                p.DongBang.Add(new[] {
            stt.ToString(),
            Convert.ToString(r.Cells["colHangMuc"].Value),
            Convert.ToString(r.Cells["colMoTa"].Value),
            Convert.ToString(r.Cells["colThoiGian"].Value),
            Convert.ToString(r.Cells["colTrangThai"].Value)
        });
                stt++;
            }

            p.TongKet.Add(new DongIn { Nhan = "TỔNG CHI PHÍ:", GiaTri = lblTongChiPhi.Text, NoiBat = true });

            InPhieuHelper.XemTruoc(p);
        }
        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            if (txtSoKhung.Text.Trim() == "" || txtSoMay.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập số khung và số máy.");
                return;
            }

            DateTime ngayHetHan = dtpNgayMua.Value.Date.AddYears(SO_NAM_BAO_HANH);
            if (DateTime.Today <= ngayHetHan)
            {
                cboDieuKien.SelectedIndex = 0;
                MessageBox.Show("Xe còn trong thời hạn bảo hành (đến " + ngayHetHan.ToString("dd/MM/yyyy") + ").");
            }
            else
            {
                cboDieuKien.SelectedIndex = 1;
                MessageBox.Show("Xe đã hết hạn bảo hành từ " + ngayHetHan.ToString("dd/MM/yyyy") + ".");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtSoKhung.Text.Trim() == "" || txtSoMay.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập số khung và số máy.");
                return;
            }
            if (DemHangMuc() == 0)
            {
                MessageBox.Show("Phiếu chưa có hạng mục bảo hành nào!");
                return;
            }

            // TODO: lưu vào SQL Server (bảng PhieuBaoHanh + ChiTietBaoHanh)
            MessageBox.Show("Đã lưu phiếu " + txtMaPhieu.Text + " thành công!");
            soPhieu++;
            LamMoi();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            var kq = MessageBox.Show("Bạn có chắc muốn hủy phiếu đang lập?", "Xác nhận",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes) LamMoi();
        }
    }
}
