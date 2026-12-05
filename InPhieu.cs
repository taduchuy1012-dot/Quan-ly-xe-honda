using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace quan_ly_honda
{
    // Một dòng thông tin: "Nhãn:   Giá trị"
    public class DongIn
    {
        public string Nhan;
        public string GiaTri;
        public bool Dam;      // chữ đậm
        public bool NoiBat;   // chữ đỏ, to, đậm
    }

    // Một mục thông tin (tiêu đề đỏ + các dòng bên dưới)
    public class NhomIn
    {
        public string TieuDe;
        public List<DongIn> CacDong = new List<DongIn>();

        public void Them(string nhan, string giaTri, bool dam = false, bool noiBat = false)
        {
            CacDong.Add(new DongIn { Nhan = nhan, GiaTri = giaTri, Dam = dam, NoiBat = noiBat });
        }
    }

    // Toàn bộ nội dung một phiếu cần in
    public class PhieuIn
    {
        public string TieuDe;                 // PHIẾU CÔNG NỢ
        public string SoPhieu;                // CN001
        public DateTime NgayLap = DateTime.Now;

        public List<NhomIn> CacNhom = new List<NhomIn>();

        public string TenBang;                // "Chi tiết công nợ:"
        public string[] CotBang;              // tiêu đề các cột
        public float[] TiLeCot;               // tỉ lệ độ rộng các cột
        public int[] CotCanTrai = new int[0]; // các cột căn trái (còn lại căn giữa)
        public List<string[]> DongBang = new List<string[]>();

        public List<DongIn> TongKet = new List<DongIn>();   // dòng tổng dưới bảng (căn phải)

        public string NguoiKy1 = "Người lập phiếu";
        public string NguoiKy2 = "Khách hàng";

        public NhomIn ThemNhom(string tieuDe)
        {
            var n = new NhomIn { TieuDe = tieuDe };
            CacNhom.Add(n);
            return n;
        }
    }

    public static class InPhieuHelper
    {
        // ====== SỬA THÔNG TIN CỬA HÀNG Ở ĐÂY ======
        const string TEN_CUA_HANG = "CỬA HÀNG XE MÁY HONDA ONDA";
        const string KHAU_HIEU = "Honda – Luôn vì bạn";
        const string NOI_LAP = "Hà Nội";
        // ==========================================

        static readonly Color DO = ColorTranslator.FromHtml("#C4161C");
        static readonly Brush brDo = new SolidBrush(DO);
        static readonly Pen penVien = new Pen(Color.FromArgb(70, 70, 90), 1f);

        static readonly Font fThuong = new Font("Segoe UI", 10f);
        static readonly Font fDam = new Font("Segoe UI", 10f, FontStyle.Bold);
        static readonly Font fNho = new Font("Segoe UI", 9f);
        static readonly Font fNghieng = new Font("Segoe UI", 10f, FontStyle.Italic);
        static readonly Font fNghiengNho = new Font("Segoe UI", 9f, FontStyle.Italic);
        static readonly Font fCuaHang = new Font("Segoe UI", 12f, FontStyle.Bold);
        static readonly Font fTieuDe = new Font("Segoe UI", 24f, FontStyle.Bold);
        static readonly Font fTieuMuc = new Font("Segoe UI", 12f, FontStyle.Bold);
        static readonly Font fLon = new Font("Segoe UI", 14f, FontStyle.Bold);
        static readonly Font fKhauHieu = new Font("Times New Roman", 13f, FontStyle.Italic);

        static readonly StringFormat giua = new StringFormat
        { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        static readonly StringFormat traiGiua = new StringFormat
        { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        static readonly StringFormat phai = new StringFormat
        { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near };
        static readonly StringFormat giuaTren = new StringFormat
        { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

        class TrangThaiIn
        {
            public int Dong;      // số dòng bảng đã in
            public int Trang;     // số trang đã in
            public bool ChiKy;    // trang cuối chỉ có chữ ký
        }

        static Image logo;
        static bool daTaiLogo;

        // Đặt file logo_honda.png (logo đỏ, nền trắng/trong suốt) cạnh file .exe.
        // Không có file thì tự in chữ HONDA.
        static Image LayLogo()
        {
            if (!daTaiLogo)
            {
                daTaiLogo = true;
                try
                {
                    string path = Path.Combine(Application.StartupPath, "logo_honda.png");
                    if (File.Exists(path))
                        using (Image img = Image.FromFile(path)) logo = new Bitmap(img);
                }
                catch { logo = null; }
            }
            return logo;
        }

        // ================= HÀM GỌI TỪ CÁC FORM =================
        public static void XemTruoc(PhieuIn p)
        {
            var st = new TrangThaiIn();

            var doc = new PrintDocument();
            doc.DocumentName = p.TieuDe;
            doc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            doc.DefaultPageSettings.Margins = new Margins(50, 50, 40, 40);

            doc.BeginPrint += (s, e) => { st.Dong = 0; st.Trang = 0; st.ChiKy = false; };
            doc.PrintPage += (s, e) => VeTrang(p, e, st);

            using (var dlg = new PrintPreviewDialog())
            {
                dlg.Document = doc;
                dlg.Text = "Xem trước";
                dlg.Width = 900;
                dlg.Height = 850;
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.UseAntiAlias = true;
                dlg.ShowDialog();
            }
        }

        // ================= VẼ TỪNG TRANG =================
        static void VeTrang(PhieuIn p, PrintPageEventArgs e, TrangThaiIn st)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            float x = e.MarginBounds.Left;
            float w = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;
            float gioiHan = e.PageBounds.Height - 110;   // chừa chỗ cho dải đỏ cuối trang

            st.Trang++;
            VeChanTrang(g, e.PageBounds);

            if (st.Trang == 1)
            {
                y = VeDauTrang(g, p, x, y, w);
                foreach (NhomIn n in p.CacNhom) y = VeNhom(g, n, x, y, w);
            }
            else
            {
                g.DrawString(p.TieuDe + " - Số: " + p.SoPhieu + " (tiếp theo)", fDam, brDo, x, y);
                y += 32;
            }

            if (!st.ChiKy)
            {
                y = VeBang(g, p, st, x, y, w, gioiHan);
                if (st.Dong < p.DongBang.Count) { e.HasMorePages = true; return; }

                y = VeTongKet(g, p, x, y, w);
                if (y + 130 > gioiHan) { st.ChiKy = true; e.HasMorePages = true; return; }
            }

            VeChuKy(g, p, x, y + 15, w);
            e.HasMorePages = false;
        }

        static float VeDauTrang(Graphics g, PhieuIn p, float x, float y, float w)
        {
            Image lg = LayLogo();
            if (lg != null)
            {
                float h = 85;
                float rong = Math.Min(125f, lg.Width * h / lg.Height);
                g.DrawImage(lg, x, y, rong, h);
            }
            else
            {
                using (Font f = new Font("Times New Roman", 28f, FontStyle.Bold | FontStyle.Italic))
                    g.DrawString("HONDA", f, brDo, x, y + 18);
            }

            float tx = x + 145;
            g.DrawString(TEN_CUA_HANG, fCuaHang, Brushes.Black, tx, y + 8);
            g.DrawString("Địa chỉ: Showroom Honda", fNho, Brushes.Black, tx, y + 38);
            g.DrawString("Điện thoại: 024 3888 9999", fNho, Brushes.Black, tx, y + 58);

            y += 100;
            using (Pen pen = new Pen(DO, 1.5f)) g.DrawLine(pen, x, y, x + w, y);
            y += 12;

            g.DrawString(p.TieuDe, fTieuDe, brDo, new RectangleF(x, y, w, 45), giuaTren);
            y += 52;

            g.DrawString("Số: " + p.SoPhieu, fDam, Brushes.Black, x + w * 0.40f, y);
            g.DrawString("Ngày lập: " + p.NgayLap.ToString("dd/MM/yyyy"), fThuong,
                         Brushes.Black, new RectangleF(x, y, w, 24), phai);
            return y + 38;
        }

        static float VeNhom(Graphics g, NhomIn n, float x, float y, float w)
        {
            g.DrawString(n.TieuDe, fTieuMuc, brDo, x, y);
            y += 27;

            foreach (DongIn d in n.CacDong)
            {
                Font f = d.NoiBat ? fLon : (d.Dam ? fDam : fThuong);
                Brush b = d.NoiBat ? brDo : Brushes.Black;
                string gt = d.GiaTri ?? "";

                float h = g.MeasureString(gt, f, (int)(w - 175)).Height;
                g.DrawString(d.Nhan, fThuong, Brushes.Black, x + 20, y + (d.NoiBat ? 4 : 0));
                g.DrawString(gt, f, b, new RectangleF(x + 170, y, w - 175, h));
                y += Math.Max(d.NoiBat ? 30f : 23f, h + 2);
            }
            return y + 8;
        }

        static float VeBang(Graphics g, PhieuIn p, TrangThaiIn st, float x, float y, float w, float gioiHan)
        {
            if (p.CotBang == null || p.TiLeCot == null) return y;

            if (st.Dong == 0 && !string.IsNullOrEmpty(p.TenBang))
            {
                g.DrawString(p.TenBang, fTieuMuc, brDo, x, y);
                y += 28;
            }

            // độ rộng từng cột
            float tongTiLe = 0;
            foreach (float t in p.TiLeCot) tongTiLe += t;
            float[] rong = new float[p.CotBang.Length];
            for (int c = 0; c < rong.Length; c++) rong[c] = w * p.TiLeCot[c] / tongTiLe;

            // hàng tiêu đề (đỏ)
            g.FillRectangle(brDo, x, y, w, 28);
            float cx = x;
            for (int c = 0; c < rong.Length; c++)
            {
                g.DrawString(p.CotBang[c], fDam, Brushes.White, new RectangleF(cx, y, rong[c], 28), giua);
                if (c > 0) g.DrawLine(Pens.White, cx, y, cx, y + 28);
                cx += rong[c];
            }
            y += 28;

            // các dòng dữ liệu
            int daInTrangNay = 0;
            while (st.Dong < p.DongBang.Count)
            {
                string[] r = p.DongBang[st.Dong];

                float h = 0;
                for (int c = 0; c < rong.Length; c++)
                {
                    string t = c < r.Length ? (r[c] ?? "") : "";
                    h = Math.Max(h, g.MeasureString(t, fThuong, (int)(rong[c] - 10)).Height);
                }
                h += 12;

                if (y + h > gioiHan && daInTrangNay > 0) break;   // sang trang sau

                cx = x;
                for (int c = 0; c < rong.Length; c++)
                {
                    string t = c < r.Length ? (r[c] ?? "") : "";
                    bool trai = Array.IndexOf(p.CotCanTrai, c) >= 0;
                    g.DrawString(t, fThuong, Brushes.Black,
                                 new RectangleF(cx + 5, y, rong[c] - 10, h), trai ? traiGiua : giua);
                    g.DrawRectangle(penVien, cx, y, rong[c], h);
                    cx += rong[c];
                }
                y += h;
                st.Dong++;
                daInTrangNay++;
            }
            return y;
        }

        static float VeTongKet(Graphics g, PhieuIn p, float x, float y, float w)
        {
            if (p.TongKet.Count == 0) return y;
            y += 10;
            foreach (DongIn d in p.TongKet)
            {
                Font f = d.NoiBat ? fLon : fDam;
                g.DrawString(d.Nhan, fDam, Brushes.Black, new RectangleF(x, y + 2, w - 195, 30), phai);
                g.DrawString(d.GiaTri, f, d.NoiBat ? brDo : Brushes.Black,
                             new RectangleF(x + w - 195, y, 195, 32), phai);
                y += 34;
            }
            return y;
        }

        static void VeChuKy(Graphics g, PhieuIn p, float x, float y, float w)
        {
            string ngay = string.Format("{0}, ngày {1:00} tháng {2:00} năm {3}",
                                        NOI_LAP, p.NgayLap.Day, p.NgayLap.Month, p.NgayLap.Year);
            g.DrawString(ngay, fNghieng, Brushes.Black, new RectangleF(x, y, w, 24), phai);
            y += 36;

            float c1 = x + w * 0.25f, c2 = x + w * 0.75f;
            g.DrawString(p.NguoiKy1, fDam, Brushes.Black, new RectangleF(c1 - 130, y, 260, 24), giuaTren);
            g.DrawString(p.NguoiKy2, fDam, Brushes.Black, new RectangleF(c2 - 130, y, 260, 24), giuaTren);
            y += 28;
            g.DrawString("(Ký, họ tên)", fNghiengNho, Brushes.Black, new RectangleF(c1 - 130, y, 260, 20), giuaTren);
            g.DrawString("(Ký, họ tên)", fNghiengNho, Brushes.Black, new RectangleF(c2 - 130, y, 260, 20), giuaTren);
        }

        // Dải đỏ uốn lượn cuối trang + khẩu hiệu
        static void VeChanTrang(Graphics g, Rectangle pb)
        {
            float W = pb.Width, H = pb.Height;
            float top = H - 75;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddBezier(0, top + 25, W * 0.30f, top - 10, W * 0.60f, top + 45, W, top + 5);
                path.AddLine(W, top + 5, W, H);
                path.AddLine(W, H, 0, H);
                path.CloseFigure();

                using (LinearGradientBrush br = new LinearGradientBrush(
                    new RectangleF(0, top - 10, W, 90), Color.FromArgb(235, 60, 60), DO, 0f))
                    g.FillPath(br, path);
            }

            g.DrawString(KHAU_HIEU, fKhauHieu, Brushes.White, new RectangleF(0, H - 48, W - 40, 30), phai);
        }
    }
}