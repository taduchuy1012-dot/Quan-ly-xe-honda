using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmHoaDon : Form
    {
        class Xe
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Mau { get; set; }
            public decimal Gia { get; set; }
        }
        class KhachHang
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }
            public string HienThi { get { return Ma + " - " + Ten; } }
        }

        CultureInfo vi = new CultureInfo("vi-VN");
        int soHD = 1;

        List<Xe> dsXe = new List<Xe> {
            new Xe { Ma = "XE01", Ten = "Honda Vision", Mau = "Trắng", Gia = 32000000 },
            new Xe { Ma = "XE02", Ten = "Honda Lead",   Mau = "Đen",   Gia = 40000000 },
            new Xe { Ma = "XE03", Ten = "Honda Wave Alpha", Mau = "Đỏ", Gia = 19000000 },
        };
        List<KhachHang> dsKH = new List<KhachHang> {
            new KhachHang { Ma = "KH001", Ten = "Nguyễn Văn Bình", Sdt = "0900000000", DiaChi = "Hà Nội" },
            new KhachHang { Ma = "KH002", Ten = "Trần Thị Lan",    Sdt = "0911111111", DiaChi = "Hải Phòng" },
        };

        public frmHoaDon()
        {
            InitializeComponent();

            Load += frmHoaDon_Load;
            cboTenXe.SelectedIndexChanged += (s, e) => CapNhatThongTinXe();
            nudSoLuong.ValueChanged += (s, e) => TinhThanhTien();
            cboKhachHang.SelectedIndexChanged += (s, e) => CapNhatKhachHang();
            btnThemXe.Click += btnThemXe_Click;
            btnBoXe.Click += btnBoXe_Click;
            btnTaoHD.Click += (s, e) => TaoHoaDonMoi();
            btnHuy.Click += (s, e) => TaoHoaDonMoi();
            btnLuuHD.Click += btnLuuHD_Click;
            btnInHD.Click += btnInHD_Click;
            btnDanhSach.Click += (s, e) => MessageBox.Show("Chức năng danh sách hóa đơn sẽ làm sau.");
            btnThoat.Click += (s, e) => Close();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            cboNhanVien.Items.AddRange(new object[] { "Nguyễn Văn An", "Lê Thị Hoa" });
            cboNhanVien.SelectedIndex = 0;

            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "HienThi";

            cboTenXe.DataSource = dsXe;
            cboTenXe.DisplayMember = "Ten";

            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Trả góp" });
            cboHinhThuc.SelectedIndex = 0;

            colDonGia.DefaultCellStyle.FormatProvider = vi;
            colDonGia.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.FormatProvider = vi;
            colThanhTien.DefaultCellStyle.Format = "N0";

            TaoHoaDonMoi();
            CapNhatKhachHang();
            CapNhatThongTinXe();
        }

        private void CapNhatKhachHang()
        {
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;
            txtDienThoai.Text = kh.Sdt;
            txtDiaChi.Text = kh.DiaChi;
        }

        private void CapNhatThongTinXe()
        {
            var xe = cboTenXe.SelectedItem as Xe;
            if (xe == null) return;
            txtMauSac.Text = xe.Mau;
            txtDonGia.Text = xe.Gia.ToString("N0", vi);
            TinhThanhTien();
        }

        private void TinhThanhTien()
        {
            var xe = cboTenXe.SelectedItem as Xe;
            if (xe == null) return;
            txtThanhTien.Text = (xe.Gia * nudSoLuong.Value).ToString("N0", vi);
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
                tong += Convert.ToDecimal(r.Cells["colThanhTien"].Value);
            lblTongTien.Text = tong.ToString("N0", vi) + " đ";
        }

        private void DanhLaiSTT()
        {
            for (int i = 0; i < dgvChiTiet.Rows.Count; i++)
                dgvChiTiet.Rows[i].Cells["colSTT"].Value = i + 1;
        }
        private void btnInHD_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có xe nào để in!");
                return;
            }
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;

            var p = new PhieuIn
            {
                TieuDe = "HÓA ĐƠN BÁN XE",
                SoPhieu = txtMaHD.Text,
                NgayLap = dtpNgayLap.Value,
                NguoiKy1 = "Người lập hóa đơn",
                NguoiKy2 = "Khách hàng"
            };

            var n1 = p.ThemNhom("Thông tin khách hàng:");
            n1.Them("Tên khách hàng:", kh.Ten);
            n1.Them("Số điện thoại:", kh.Sdt);
            n1.Them("Địa chỉ:", kh.DiaChi);

            var n2 = p.ThemNhom("Thông tin hóa đơn:");
            n2.Them("Nhân viên lập:", cboNhanVien.Text);
            n2.Them("Hình thức thanh toán:", cboHinhThuc.Text);

            p.TenBang = "Chi tiết hóa đơn:";
            p.CotBang = new[] { "STT", "Mã xe", "Tên xe", "Màu sắc", "Số lượng", "Đơn giá", "Thành tiền" };
            p.TiLeCot = new float[] { 0.07f, 0.11f, 0.26f, 0.12f, 0.10f, 0.16f, 0.18f };
            p.CotCanTrai = new[] { 2 };

            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                p.DongBang.Add(new[] {
            Convert.ToString(r.Cells["colSTT"].Value),
            Convert.ToString(r.Cells["colMaXe"].Value),
            Convert.ToString(r.Cells["colTenXe"].Value),
            Convert.ToString(r.Cells["colMauSac"].Value),
            Convert.ToString(r.Cells["colSoLuong"].Value),
            Convert.ToDecimal(r.Cells["colDonGia"].Value).ToString("N0", vi),
            Convert.ToDecimal(r.Cells["colThanhTien"].Value).ToString("N0", vi)
        });
            }

            p.TongKet.Add(new DongIn { Nhan = "TỔNG TIỀN:", GiaTri = lblTongTien.Text, NoiBat = true });

            InPhieuHelper.XemTruoc(p);
        }

        private void btnThemXe_Click(object sender, EventArgs e)
        {
            var xe = cboTenXe.SelectedItem as Xe;
            if (xe == null) return;

            // Nếu xe đã có trong bảng thì cộng dồn số lượng
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if ((string)r.Cells["colMaXe"].Value == xe.Ma)
                {
                    int sl = Convert.ToInt32(r.Cells["colSoLuong"].Value) + (int)nudSoLuong.Value;
                    r.Cells["colSoLuong"].Value = sl;
                    r.Cells["colThanhTien"].Value = sl * xe.Gia;
                    TinhTongTien();
                    return;
                }
            }

            int soLuong = (int)nudSoLuong.Value;
            dgvChiTiet.Rows.Add(dgvChiTiet.Rows.Count + 1, xe.Ma, xe.Ten, xe.Mau,
                                soLuong, xe.Gia, xe.Gia * soLuong);
            TinhTongTien();
        }

        private void btnBoXe_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn một dòng cần bỏ.");
                return;
            }
            dgvChiTiet.Rows.Remove(dgvChiTiet.CurrentRow);
            DanhLaiSTT();
            TinhTongTien();
        }

        private void TaoHoaDonMoi()
        {
            txtMaHD.Text = "HD" + soHD.ToString("000");
            dtpNgayLap.Value = DateTime.Now;
            dgvChiTiet.Rows.Clear();
            nudSoLuong.Value = 1;
            if (cboHinhThuc.Items.Count > 0) cboHinhThuc.SelectedIndex = 0;
            TinhTongTien();
        }

        private void btnLuuHD_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có xe nào!");
                return;
            }
            // TODO: lưu vào SQL Server (bảng HoaDon + ChiTietHoaDon)
            MessageBox.Show("Đã lưu hóa đơn " + txtMaHD.Text + " thành công!");
            soHD++;
            TaoHoaDonMoi();
        }
    }
}