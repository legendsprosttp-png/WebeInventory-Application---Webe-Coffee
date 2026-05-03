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
    public partial class frmHang : Form
    {
        string sCon;
        public frmHang(string con)
        {
            InitializeComponent();
            sCon = con;
        }
        public void LoadHang()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemHang", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHang", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaHang.Text = dataGridView1.Rows[e.RowIndex].Cells["MaHang"].Value.ToString();
            txtTenHang.Text = dataGridView1.Rows[e.RowIndex].Cells["TenHang"].Value.ToString();
            txtThuongHieu.Text = dataGridView1.Rows[e.RowIndex].Cells["ThuongHieu"].Value.ToString();
            txtLoaiHang.Text = dataGridView1.Rows[e.RowIndex].Cells["LoaiHang"].Value.ToString();
            txtDonViTinh.Text = dataGridView1.Rows[e.RowIndex].Cells["DonViTinh"].Value.ToString();
            int trangThai = Convert.ToInt16(dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value);
            if (trangThai == 1)
                rbDangHoatDong.Checked = true;
            else
                rbDaNgungHoatDong.Checked = true;
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
            lMaHang.Hide();
            lTenHang.Show();
            lThuongHieu.Show();
            lLoaiHang.Show();
            lDonViTinh.Show();
            lTrangThai.Hide();

            txtMaHang.Hide();
            txtTenHang.Show();
            txtThuongHieu.Show();
            txtLoaiHang.Show();
            txtDonViTinh.Show();
            rbDangHoatDong.Hide();
            rbDaNgungHoatDong.Hide();

            btnThem.Show();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void frmHang_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
            {
                btnThemHang.Hide();
                btnCapNhatThongTin.Hide();
                btnXoaHang.Hide();
            }
            lMaHang.Hide();
            lTenHang.Hide();
            lThuongHieu.Hide();
            lLoaiHang.Hide();
            lDonViTinh.Hide();
            lTrangThai.Hide();

            txtMaHang.Hide();
            txtTenHang.Hide();
            txtThuongHieu.Hide();
            txtLoaiHang.Hide();
            txtDonViTinh.Hide();
            rbDangHoatDong.Hide();
            rbDaNgungHoatDong.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();

            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHang", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void btnCapNhatThongTin_Click(object sender, EventArgs e)
        {
            lMaHang.Hide();
            lTenHang.Show();
            lThuongHieu.Show();
            lLoaiHang.Show();
            lDonViTinh.Show();
            lTrangThai.Show();

            txtMaHang.Hide();
            txtTenHang.Show();
            txtThuongHieu.Show();
            txtLoaiHang.Show();
            txtDonViTinh.Show();
            rbDangHoatDong.Show();
            rbDaNgungHoatDong.Show();

            btnThem.Hide();
            btnCapNhat.Show();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void btnXoaHang_Click(object sender, EventArgs e)
        {
            lMaHang.Show();
            lTenHang.Hide();
            lThuongHieu.Hide();
            lLoaiHang.Hide();
            lDonViTinh.Hide();
            lTrangThai.Hide();

            txtMaHang.Show();
            txtTenHang.Hide();
            txtThuongHieu.Hide();
            txtLoaiHang.Hide();
            txtDonViTinh.Hide();
            rbDangHoatDong.Hide();
            rbDaNgungHoatDong.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Show();
            btnTim.Hide();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            lMaHang.Show();
            lTenHang.Hide();
            lThuongHieu.Hide();
            lLoaiHang.Hide();
            lDonViTinh.Hide();
            lTrangThai.Hide();

            txtMaHang.Show();
            txtTenHang.Hide();
            txtThuongHieu.Hide();
            txtLoaiHang.Hide();
            txtDonViTinh.Hide();
            rbDangHoatDong.Hide();
            rbDaNgungHoatDong.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Show();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                //Lấy dữ liệu
                string tenHang = txtTenHang.Text;
                string thuongHieu = txtThuongHieu.Text;
                string loaiHang = txtLoaiHang.Text;
                string donViTinh = txtDonViTinh.Text;

                SqlCommand cmd = new SqlCommand("sp_ThemHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenHang", tenHang);
                cmd.Parameters.AddWithValue("@ThuongHieu", thuongHieu);
                cmd.Parameters.AddWithValue("@LoaiHang", loaiHang);
                cmd.Parameters.AddWithValue("@DonViTinh", donViTinh);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadHang();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                //Lấy dữ liệu
                string maHang = txtMaHang.Text;
                string tenHang = txtTenHang.Text;
                string thuongHieu = txtThuongHieu.Text;
                string loaiHang = txtLoaiHang.Text;
                string donViTinh = txtDonViTinh.Text;
                int trangThai = 0;
                if (rbDangHoatDong.Checked == true)
                {
                    trangThai = 1;
                }

                SqlCommand cmd = new SqlCommand("sp_SuaHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHang", maHang);
                cmd.Parameters.AddWithValue("@TenHang", tenHang);
                cmd.Parameters.AddWithValue("@ThuongHieu", thuongHieu);
                cmd.Parameters.AddWithValue("@LoaiHang", loaiHang);
                cmd.Parameters.AddWithValue("@DonViTinh", donViTinh);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadHang();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                //Lấy dữ liệu
                string maHang = txtMaHang.Text;

                SqlCommand cmd = new SqlCommand("sp_XoaHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHang", maHang);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã chuyển trạng thái về ngưng hoạt động", "Thông báo");
                    LoadHang();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string maHang = txtMaHang.Text;

                SqlCommand cmd = new SqlCommand("sp_XemHang", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHang", maHang);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                try
                {
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }
    }
}
