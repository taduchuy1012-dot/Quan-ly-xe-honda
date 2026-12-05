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
    public partial class frmPhieuCongNo : Form
    {
        class KhachHang
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }
            public string HienThi { get { return Ma + " - " + Ten; } }
        }

        List<KhachHang> dsKH = new List<KhachHang> {
    new KhachHang { Ma = "KH001", Ten = "Nguyễn Văn Bình", Sdt = "0987 654 321", DiaChi = "Hà Nội" },
    new KhachHang { Ma = "KH002", Ten = "Trần Thị Lan",    Sdt = "0911 111 111", DiaChi = "Hải Phòng" },
};

        class ChungTu
        {
            public string Loai { get; set; }
            public string So { get; set; }
            public string MaKH { get; set; }
            public string MoTa { get; set; }
            public string NoiDung { get; set; }
            public string GhiChu { get; set; }
            public decimal TongTien { get; set; }
            public DateTime Ngay { get; set; }
        }

        CultureInfo vi = new CultureInfo("vi-VN");
        int soPhieu = 1;
        decimal tongTien = 0, daThanhToan = 0;

        List<ChungTu> dsChungTu = new List<ChungTu> {
            new ChungTu { Loai = "Hóa đơn bán xe", So = "HD001", MaKH = "KH001",
                MoTa = "Honda Vision - Màu: Trắng - Ngày bán: 01/12/2026",
                NoiDung = "Bán xe Honda Vision", GhiChu = "Công nợ bán xe",
                TongTien = 32000000, Ngay = new DateTime(2026, 12, 1) },
            new ChungTu { Loai = "Hóa đơn bán xe", So = "HD002", MaKH = "KH002",
                MoTa = "Honda Lead - Màu: Đen - Ngày bán: 02/12/2026",
                NoiDung = "Bán xe Honda Lead", GhiChu = "Công nợ bán xe",
                TongTien = 40000000, Ngay = new DateTime(2026, 12, 2) },
            new ChungTu { Loai = "Phiếu bảo hành", So = "BH001", MaKH = "KH001",
                MoTa = "Honda Vision - Sửa chữa ngoài hạn bảo hành - Ngày lập: 03/12/2026",
                NoiDung = "Phí sửa chữa bảo hành", GhiChu = "Công nợ bảo hành",
                TongTien = 450000, Ngay = new DateTime(2026, 12, 3) },
        };

        public frmPhieuCongNo()
        {
            InitializeComponent();

            Load += frmPhieuCongNo_Load;
            cboKhachHang.SelectedIndexChanged += (s, e) => NapSoChungTu();
            cboLoaiCT.SelectedIndexChanged += (s, e) => NapSoChungTu();
            cboSoCT.SelectedIndexChanged += (s, e) => CapNhatChungTu();

            btnChonKH.Click += (s, e) => MessageBox.Show("Chức năng chọn khách hàng sẽ làm sau.");
            btnXemChiTiet.Click += btnXemChiTiet_Click;
            btnThemTT.Click += btnThemTT_Click;

            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;
            dgvChiTiet.DataError += (s, e) => e.ThrowException = false;

            btnLuu.Click += btnLuu_Click;
            btnIn.Click += btnIn_Click;
            btnLamMoi.Click += (s, e) => { LamMoi(); NapDuLieuMau(); };
            btnThoat.Click += (s, e) => Close();
        }

        private void frmPhieuCongNo_Load(object sender, EventArgs e)
        {
            cboNhanVien.Items.AddRange(new object[] { "Nguyễn Văn An", "Lê Thị Hoa" });
            cboLoaiCT.Items.AddRange(new object[] { "Hóa đơn bán xe", "Phiếu bảo hành" });
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });

            colSoTien.DefaultCellStyle.Format = "N0";
            colSoTien.DefaultCellStyle.FormatProvider = vi;
            colNgayPhatSinh.DefaultCellStyle.Format = "dd/MM/yyyy";

            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "HienThi";

            LamMoi();
            NapDuLieuMau();
        }

        // Dữ liệu mẫu giống ảnh, xóa hàm này khi nối SQL Server
        private void NapDuLieuMau()
        {
            if (cboSoCT.SelectedItem == null) return;
            ThemGiaoDich("Thanh toán lần 1", 10000000, new DateTime(2026, 12, 1),
                         "Khách thanh toán", true);
        }

        private void LamMoi()
        {
            txtMaPhieu.Text = "CN" + soPhieu.ToString("000");
            dtpNgayLap.Value = DateTime.Now;
            dtpHanTT.Value = DateTime.Today.AddDays(10);
            txtGhiChu.Text = "Thanh toán trong vòng 10 ngày.";
            txtSoTien.Text = "0";

            cboNhanVien.SelectedIndex = 0;
            cboKhachHang.SelectedIndex = 0;
            cboLoaiCT.SelectedIndex = 0;
            cboHinhThuc.SelectedIndex = 0;

            NapSoChungTu();
        }

        // Lọc danh sách chứng từ theo loại và khách hàng
        private void NapSoChungTu()
        {
            var kh = cboKhachHang.SelectedItem as KhachHang;
            string loai = cboLoaiCT.Text;
            string maKH = kh == null ? "" : kh.Ma;

            cboSoCT.DataSource = dsChungTu.Where(c => c.Loai == loai && c.MaKH == maKH).ToList();
            cboSoCT.DisplayMember = "So";
            CapNhatChungTu();
        }

        // Chọn chứng từ xong thì dựng lại bảng công nợ
        private void CapNhatChungTu()
        {
            dgvChiTiet.Rows.Clear();
            var ct = cboSoCT.SelectedItem as ChungTu;

            if (ct == null)
            {
                lblThongTin.Text = "";
                TinhCongNo();
                return;
            }

            lblThongTin.Text = ct.MoTa;
            ThemGiaoDich(ct.NoiDung, ct.TongTien, ct.Ngay, ct.GhiChu, false);
        }

        // laThanhToan = true: dòng khách đã trả. false: dòng phát sinh nợ
        private void ThemGiaoDich(string noiDung, decimal soTien, DateTime ngay, string ghiChu, bool laThanhToan)
        {
            int idx = dgvChiTiet.Rows.Add(null, noiDung, soTien, ngay, ghiChu);
            dgvChiTiet.Rows[idx].Tag = laThanhToan;
            TinhCongNo();
        }

        private void TinhCongNo()
        {
            tongTien = 0;
            daThanhToan = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                decimal st = Convert.ToDecimal(r.Cells["colSoTien"].Value);
                if (r.Tag is bool && (bool)r.Tag) daThanhToan += st;
                else tongTien += st;
            }

            decimal conLai = tongTien - daThanhToan;
            txtTongSoTien.Text = tongTien.ToString("N0", vi) + " đ";
            txtDaThanhToan.Text = daThanhToan.ToString("N0", vi) + " đ";
            txtConLai.Text = conLai.ToString("N0", vi) + " đ";
            lblTongConNo.Text = conLai.ToString("N0", vi) + " đ";
        }

        private int DemLanThanhToan()
        {
            int dem = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
                if (!r.IsNewRow && r.Tag is bool && (bool)r.Tag) dem++;
            return dem;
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
        private void btnIn_Click(object sender, EventArgs e)
{
    var kh = cboKhachHang.SelectedItem as KhachHang;
    if (kh == null || cboSoCT.SelectedItem == null)
    {
        MessageBox.Show("Phiếu chưa có chứng từ liên kết để in!");
        return;
    }

    decimal conLai = tongTien - daThanhToan;
    string lyDo = cboLoaiCT.Text == "Hóa đơn bán xe" ? "Thanh toán tiền xe" : "Chi phí sửa chữa bảo hành";

    var p = new PhieuIn
    {
        TieuDe = "PHIẾU CÔNG NỢ",
        SoPhieu = txtMaPhieu.Text,
        NgayLap = dtpNgayLap.Value,
        NguoiKy1 = "Người lập phiếu",
        NguoiKy2 = "Khách hàng"
    };

    var n1 = p.ThemNhom("Thông tin khách hàng:");
    n1.Them("Tên khách hàng:", kh.Ten);
    n1.Them("Số điện thoại:", kh.Sdt);
    n1.Them("Địa chỉ:", kh.DiaChi);

    var n2 = p.ThemNhom("Thông tin công nợ:");
    n2.Them("Loại công nợ:", "Phải thu");
    n2.Them("Lý do:", lyDo + " (" + cboSoCT.Text + ")");
    n2.Them("Tổng số tiền:", tongTien.ToString("N0", vi) + " đ", dam: true);
    n2.Them("Đã thanh toán:", daThanhToan.ToString("N0", vi) + " đ", dam: true);
    n2.Them("Còn lại:", conLai.ToString("N0", vi) + " đ", noiBat: true);
    n2.Them("Hạn thanh toán:", dtpHanTT.Value.ToString("dd/MM/yyyy"));

    p.TenBang = "Chi tiết công nợ:";
    p.CotBang = new[] { "STT", "Nội dung", "Số tiền (đ)", "Ngày phát sinh", "Ghi chú" };
    p.TiLeCot = new float[] { 0.08f, 0.32f, 0.20f, 0.20f, 0.20f };
    p.CotCanTrai = new[] { 1 };

    int stt = 1;
    foreach (DataGridViewRow r in dgvChiTiet.Rows)
    {
        if (r.IsNewRow) continue;
        p.DongBang.Add(new[] {
            stt.ToString(),
            Convert.ToString(r.Cells["colNoiDung"].Value),
            Convert.ToDecimal(r.Cells["colSoTien"].Value).ToString("N0", vi),
            Convert.ToDateTime(r.Cells["colNgayPhatSinh"].Value).ToString("dd/MM/yyyy"),
            Convert.ToString(r.Cells["colGhiChu"].Value)
        });
        stt++;
    }

    InPhieuHelper.XemTruoc(p);
}

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            var ct = cboSoCT.SelectedItem as ChungTu;
            if (ct == null)
            {
                MessageBox.Show("Chưa chọn chứng từ.");
                return;
            }
            MessageBox.Show(ct.Loai + " " + ct.So + "\n" + ct.MoTa +
                            "\nTổng tiền: " + ct.TongTien.ToString("N0", vi) + " đ",
                            "Chi tiết chứng từ");
        }

        private void btnThemTT_Click(object sender, EventArgs e)
        {
            if (cboSoCT.SelectedItem == null)
            {
                MessageBox.Show("Hãy chọn chứng từ trước khi thanh toán.");
                return;
            }

            decimal so;
            string s = txtSoTien.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(s, out so) || so <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ.");
                return;
            }

            decimal conLai = tongTien - daThanhToan;
            if (so > conLai)
            {
                MessageBox.Show("Số tiền vượt quá số còn nợ (" + conLai.ToString("N0", vi) + " đ).");
                return;
            }

            int lan = DemLanThanhToan() + 1;
            ThemGiaoDich("Thanh toán lần " + lan, so, DateTime.Today,
                         "Khách thanh toán (" + cboHinhThuc.Text + ")", true);
            txtSoTien.Text = "0";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboSoCT.SelectedItem == null)
            {
                MessageBox.Show("Phiếu chưa có chứng từ liên kết!");
                return;
            }

            // TODO: lưu vào SQL Server (bảng PhieuCongNo + ChiTietCongNo)
            MessageBox.Show("Đã lưu phiếu " + txtMaPhieu.Text + " thành công!");
            soPhieu++;
            LamMoi();
        }
    }
}
