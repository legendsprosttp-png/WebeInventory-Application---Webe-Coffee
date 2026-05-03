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
using static System.Collections.Specialized.BitVector32;

namespace WebeApp
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;

            if (string.IsNullOrEmpty(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Vui long nhap day du thong tin");
                return;
            }

            string sCon = $"Data Source=ACER-ASPIRE7\\SQLEXPRESS01;Initial Catalog=WebeInventory;User ID={txtTenDangNhap.Text};Password={txtMatKhau.Text}";

            try
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();

                    string role = "Staff";

                    if ((int)new SqlCommand("select is_member('Admin')", con).ExecuteScalar() == 1)
                        role = "Admin";
                    else if ((int)new SqlCommand("select is_member('Manager')", con).ExecuteScalar() == 1)
                        role = "Manager";

                    Session.Role = role;

                    frmHome f = new frmHome(sCon);
                    f.Show();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu sai!");
            }
        }

        private void btnThoat2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ckHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (ckHienMatKhau.Checked == true)
            {
                txtMatKhau.UseSystemPasswordChar = false;
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            txtTenDangNhap.Text = "Staff_Account1";
            txtMatKhau.Text = "Staff@123";
        }

        private void btnManager_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Text = "Manager_Account1";
            txtMatKhau.Text = "Manager@123";
        }
    }
}
