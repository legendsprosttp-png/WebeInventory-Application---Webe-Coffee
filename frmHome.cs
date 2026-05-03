using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WebeApp
{
    public partial class frmHome : Form
    {
        string sCon;
        public frmHome(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nhanVienToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            frmNhanVien f = new frmNhanVien(sCon);
            f.Show();
        }

        private void nhaCungCapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNhaCungCap f = new frmNhaCungCap(sCon);
            f.Show();
        }

        private void xuấtKhoToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void hangHoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHang f = new frmHang(sCon);
            f.Show();
        }

        private void khoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKho f = new frmKho(sCon);
            f.Show();
        }

        private void loHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoHang f = new frmLoHang(sCon);
            f.Show();
        }

        private void giaoHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGiao f = new frmGiao(sCon);
            f.Show();
        }

        private void tonKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTonKho f = new frmTonKho(sCon);
            f.Show();
        }

        private void nhapKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNhapKho f = new frmNhapKho(sCon);
            f.Show();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            lThongBaoDangNhap.Text = "Đang đăng nhập với vai trò " + Session.Role + ".";
        }

        private void xuatKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmXuatKho f = new frmXuatKho(sCon);
            f.Show();
        }
    }
}
