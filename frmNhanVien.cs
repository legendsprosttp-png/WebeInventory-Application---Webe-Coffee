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
    public partial class frmNhanVien : Form
    {
        string sCon;
        public void LoadNhanVien()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemNhanVien", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNV", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }

        public frmNhanVien(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
            {
                btnThemNhanVien.Hide();
                btnCapNhatThongTin.Hide();
                btnXoaNhanVien.Hide();
            }
            lMaNV.Hide();
            lHoVaTen.Hide();
            lVaiTro.Hide();
            lDiaChi.Hide();
            lGioiTinh.Hide();
            lSoDT.Hide();
            lNgaySinh.Hide();

            txtMaNV.Hide();
            txtTenNV.Hide();
            txtVaiTro.Hide();
            txtDiaChi.Hide();
            txtSDT.Hide();
            rbNam.Hide();
            rbNu.Hide();
            dpNgaySinh.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();


            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemNhanVien", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNV", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaNV.Text = dataGridView1.Rows[e.RowIndex].Cells["MaNV"].Value.ToString(); } catch { }
            try { txtTenNV.Text = dataGridView1.Rows[e.RowIndex].Cells["TenNV"].Value.ToString(); } catch { }
            try { txtVaiTro.Text = dataGridView1.Rows[e.RowIndex].Cells["VaiTro"].Value.ToString(); } catch { }
            try { txtSDT.Text = dataGridView1.Rows[e.RowIndex].Cells["SDT_NV"].Value.ToString(); } catch { }
            try
            {
                int gioiTinh = Convert.ToInt16(dataGridView1.Rows[e.RowIndex].Cells["GioiTinh"].Value);
                if (gioiTinh == 1)
                    rbNam.Checked = true;
                else
                    rbNu.Checked = true;
            } catch { }
            
            try { dpNgaySinh.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["NgaySinh"].Value); } catch { }
            try { txtDiaChi.Text = dataGridView1.Rows[e.RowIndex].Cells["DiaChi_NV"].Value.ToString(); } catch { }
        }

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            lMaNV.Hide();
            lHoVaTen.Show();
            lVaiTro.Show();
            lDiaChi.Show();
            lGioiTinh.Show();
            lSoDT.Show();
            lNgaySinh.Show();

            txtMaNV.Hide();
            txtTenNV.Show();
            txtVaiTro.Show();
            txtDiaChi.Show();
            txtSDT.Show();
            rbNam.Show();
            rbNu.Show();
            dpNgaySinh.Show();

            btnThem.Show();
            btnCapNhat.Hide();
            btnXoa.Hide();
        }

        private void btnCapNhatThongTin_Click(object sender, EventArgs e)
        {
            lMaNV.Hide();
            lHoVaTen.Show();
            lVaiTro.Show();
            lDiaChi.Show();
            lGioiTinh.Show();
            lSoDT.Show();
            lNgaySinh.Show();

            txtMaNV.Hide();
            txtTenNV.Show();
            txtVaiTro.Show();
            txtDiaChi.Show();
            txtSDT.Show();
            rbNam.Show();
            rbNu.Show();
            dpNgaySinh.Show();

            btnThem.Hide();
            btnCapNhat.Show();
            btnXoa.Hide();
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            lMaNV.Show();
            lHoVaTen.Hide();
            lVaiTro.Hide();
            lDiaChi.Hide();
            lGioiTinh.Hide();
            lSoDT.Hide();
            lNgaySinh.Hide();

            txtMaNV.Show();
            txtTenNV.Hide();
            txtVaiTro.Hide();
            txtDiaChi.Hide();
            txtSDT.Hide();
            rbNam.Hide();
            rbNu.Hide();
            dpNgaySinh.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Show();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                //Lấy dữ liệu
                string tenNV = txtTenNV.Text;
                string vaiTro = txtVaiTro.Text;
                int gioiTinh = 0;
                if (rbNam.Checked == true)
                {
                    gioiTinh = 1;
                }
                string soDT = txtSDT.Text;
                string diaChi = txtDiaChi.Text;


                SqlCommand cmd = new SqlCommand("sp_ThemNhanVien", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenNV", tenNV);
                cmd.Parameters.AddWithValue("@VaiTro", vaiTro);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", dpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@SDT_NV", soDT);
                cmd.Parameters.AddWithValue("@DiaChi_NV", diaChi);
                SqlParameter ketQuaTraVe = new SqlParameter("@ketQuaTraVe", SqlDbType.Int);
                ketQuaTraVe.Direction = ParameterDirection.Output;

                cmd.Parameters.Add(ketQuaTraVe);

                try
                {
                    cmd.ExecuteNonQuery();
                    int kq = (int)cmd.Parameters["@ketQuaTraVe"].Value;
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadNhanVien();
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
                string maNV = txtMaNV.Text;
                string tenNV = txtTenNV.Text;
                string vaiTro = txtVaiTro.Text;
                int gioiTinh = 0;
                if (rbNam.Checked == true)
                {
                    gioiTinh = 1;
                }
                string ngaySinh = dpNgaySinh.Value.ToString("yyyy-MM-dd");
                string soDT = txtSDT.Text;
                string diaChi = txtDiaChi.Text;


                SqlCommand cmd = new SqlCommand("sp_SuaNhanVien", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@TenNV", tenNV);
                cmd.Parameters.AddWithValue("@VaiTro", vaiTro);
                cmd.Parameters.AddWithValue("@SDT_NV", soDT);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", dpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi_NV", diaChi);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadNhanVien();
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
            DialogResult ret = MessageBox.Show("Bạn có chắc chắn xóa không? Dữ liệu sẽ không thể khôi phục", "Cảnh báo", MessageBoxButtons.OKCancel);
            if (ret == DialogResult.OK)
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();

                    //Lấy dữ liệu
                    string maNV = txtMaNV.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaNhanVien", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaNV", maNV);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadNhanVien();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi");
                    }
                    con.Close();
                }
            }
        }
    }
}
