using quan_ly_honda;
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

namespace Quan_ly_xe_honda
{
    public partial class frmDangNhap : Form
    {
        int soLanSai = 0;
        int thoiGianCho = 30;
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (tmrDangNhap.Enabled)
            {
                return;
            }

            if (txtTaiKhoan.Text.Trim() == "" ||
                txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            try
            {
                string matKhauDaLuu;

                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT MatKhau FROM TAIKHOAN
                           WHERE TenDangNhap = @TenDangNhap";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@TenDangNhap",
                        txtTaiKhoan.Text.Trim());

                    matKhauDaLuu = cmd.ExecuteScalar() as string;
                }

                if (matKhauDaLuu != null &&
                    XuLyMatKhau.KiemTra(txtMatKhau.Text, matKhauDaLuu))
                {
                    soLanSai = 0;

                    lblThongBao.Visible = false;

                    MessageBox.Show("Đăng nhập thành công!");

                    frmHome f = new frmHome();

                    this.Hide();
                    f.ShowDialog();

                    txtMatKhau.Clear();
                    this.Show();
                }
                else
                {
                    soLanSai++;

                    txtMatKhau.Clear();

                    if (soLanSai >= 5)
                    {
                        thoiGianCho = 30;

                        btnDangNhap.Enabled = false;
                        txtTaiKhoan.Enabled = false;
                        txtMatKhau.Enabled = false;
                        lnkDangKy.Enabled = false;

                        lblThongBao.Visible = true;

                        lblThongBao.Text =
                            "Vui lòng chờ 30 giây để đăng nhập lại!";

                        tmrDangNhap.Start();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Sai tài khoản hoặc mật khẩu!");

                        txtMatKhau.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienThiMatKhau.Checked == true)
            {
                txtMatKhau.UseSystemPasswordChar = false;
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lnkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDangKy f = new frmDangKy();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            lblThongBao.Visible = false;

            tmrDangNhap.Enabled = false;

            txtMatKhau.UseSystemPasswordChar = true;

            chkHienThiMatKhau.Checked = false;

            txtTaiKhoan.Focus();
        }

        private void tmrDangNhap_Tick(object sender, EventArgs e)
        {
            thoiGianCho--;

            lblThongBao.Text =
                "Vui lòng chờ " + thoiGianCho +
                " giây để đăng nhập lại!";

            if (thoiGianCho <= 0)
            {
                tmrDangNhap.Stop();

                soLanSai = 0;
                thoiGianCho = 30;

                btnDangNhap.Enabled = true;
                txtTaiKhoan.Enabled = true;
                txtMatKhau.Enabled = true;
                lnkDangKy.Enabled = true;

                lblThongBao.Visible = false;

                txtMatKhau.Focus();
            }
        }

        private void txtTaiKhoan_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
