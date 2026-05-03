using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebeApp
{
    public partial class frmGiao : Form
    {
        string sCon;

        public frmGiao(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        public void LoadGiao()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemGiao", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPGH", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }

        public void LoadGiaoCT()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemGiaoCT", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPGH", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }
        public void LoadGiaoStaff()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string query = "select*from View_GIAO order by MaPGH";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }

        public void LoadGiaoCTStaff()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string query = "select*from View_GIAOCHITIET order by MaPGH";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }

        private void frmGiao_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Admin" || Session.Role == "Manager")
            {
                lMaPGH.Hide();
                lMaNCC.Hide();
                lNgayDat.Hide();
                lMaHang.Hide();
                lSoLuongDat.Hide();
                lSoLuongGiao.Hide();
                lDonGia.Hide();

                txtMaPGH.Hide();
                txtMaNCC.Hide();
                dpNgayDat.Hide();
                txtMaHang.Hide();
                txtSoLuongDat.Hide();
                txtSoLuongGiao.Hide();
                txtDonGia.Hide();

                btnThem1.Hide();
                btnCapNhat1.Hide();
                btnXoa1.Hide();
                btnTim1.Hide();
                btnThem2.Hide();
                btnCapNhat2.Hide();
                btnXoa2.Hide();
                btnTim2.Hide();
            }
            else if (Session.Role == "Staff")
            {
                btnCapNhatGiao.Hide();
                btnXoaGiao.Hide();
                btnCapNhatGiaoCT.Hide();
                btnXoaGiaoCT.Hide();

                lMaPGH.Hide();
                lMaNCC.Hide();
                lNgayDat.Hide();
                lMaHang.Hide();
                lSoLuongDat.Hide();
                lSoLuongGiao.Hide();
                lDonGia.Hide();

                txtMaPGH.Hide();
                txtMaNCC.Hide();
                dpNgayDat.Hide();
                txtMaHang.Hide();
                txtSoLuongDat.Hide();
                txtSoLuongGiao.Hide();
                txtDonGia.Hide();

                btnThem1.Hide();
                btnCapNhat1.Hide();
                btnXoa1.Hide();
                btnTim1.Hide();
                btnThem2.Hide();
                btnCapNhat2.Hide();
                btnXoa2.Hide();
                btnTim2.Hide();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaPGH.Text = dataGridView1.Rows[e.RowIndex].Cells["MaPGH"].Value.ToString(); } catch { }
            try { txtMaNCC.Text = dataGridView1.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString(); } catch { }
            try { dpNgayDat.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["NgayDat"].Value); } catch { }
            try { txtMaHang.Text = dataGridView1.Rows[e.RowIndex].Cells["MaHang"].Value.ToString(); } catch { }
            try { txtSoLuongDat.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuongDat"].Value.ToString(); } catch { }
            try { txtSoLuongGiao.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuongGiao"].Value.ToString(); } catch { }
            try { txtDonGia.Text = dataGridView1.Rows[e.RowIndex].Cells["DonGia"].Value.ToString(); } catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnTim1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string maPGH = txtMaPGH.Text;
                
                SqlCommand cmd;
                if (Session.Role == "Manager" || Session.Role == "Admin")
                    cmd = new SqlCommand("sp_XemGiao", con);
                else
                    cmd = new SqlCommand("sp_XemGiao_Staff", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPGH", maPGH);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                try
                {
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void btnXemGiao_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                if (Session.Role == "Manager" || Session.Role == "Admin")
                {
                    SqlCommand cmd = new SqlCommand("sp_XemGiao", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaPGH", DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                else if (Session.Role == "Staff")
                {
                    string query = "select*from View_GIAO order by MaPGH";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnXemGiaoCT_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                if (Session.Role == "Manager" || Session.Role == "Admin")
                {
                    SqlCommand cmd = new SqlCommand("sp_XemGiaoCT", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaPGH", DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                else if (Session.Role == "Staff")
                {
                    string query = "select*from View_GIAOCHITIET order by MaPGH";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnThemGiao_Click(object sender, EventArgs e)
        {

            lMaPGH.Hide();
            lMaNCC.Show();
            lNgayDat.Show();
            lMaHang.Hide();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Hide();
            txtMaNCC.Show();
            dpNgayDat.Show();
            txtMaHang.Hide();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Show();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnThemGiaoCT_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Show();
            lSoLuongDat.Show();
            lSoLuongGiao.Show();
            lDonGia.Show();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Show();
            txtSoLuongDat.Show();
            txtSoLuongGiao.Show();
            txtDonGia.Show();

            btnThem1.Hide();
            btnThem2.Show();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnTimGiao_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Hide();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Hide();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Show();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnTimGiaoCT_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Hide();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Hide();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Show();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnCapNhatGiao_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Show();
            lNgayDat.Show();
            lMaHang.Hide();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Show();
            txtMaNCC.Show();
            dpNgayDat.Show();
            txtMaHang.Hide();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Show();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnCapNhatGiaoCT_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Show();
            lSoLuongDat.Show();
            lSoLuongGiao.Show();
            lDonGia.Show();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Show();
            txtSoLuongDat.Show();
            txtSoLuongGiao.Show();
            txtDonGia.Show();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Show();
            btnXoa1.Hide();
            btnXoa2.Hide();
        }

        private void btnXoaGiao_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Hide();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Hide();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Show();
            btnXoa2.Hide();
        }

        private void btnXoaGiaoCT_Click(object sender, EventArgs e)
        {
            lMaPGH.Show();
            lMaNCC.Hide();
            lNgayDat.Hide();
            lMaHang.Show();
            lSoLuongDat.Hide();
            lSoLuongGiao.Hide();
            lDonGia.Hide();

            txtMaPGH.Show();
            txtMaNCC.Hide();
            dpNgayDat.Hide();
            txtMaHang.Show();
            txtSoLuongDat.Hide();
            txtSoLuongGiao.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat1.Hide();
            btnCapNhat2.Hide();
            btnXoa1.Hide();
            btnXoa2.Show();
        }

        private void btnThem1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_ThemGiao", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                cmd.Parameters.AddWithValue("@NgayDat", dpNgayDat.Value);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                        LoadGiao();
                    else
                        LoadGiaoStaff();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnThem2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_ThemGiaoCT", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaPGH", txtMaPGH.Text);
                cmd.Parameters.AddWithValue("@MaHang", txtMaHang.Text);
                cmd.Parameters.AddWithValue("@SoLuongDat", Convert.ToInt32(txtSoLuongDat.Text));
                cmd.Parameters.AddWithValue("@SoLuongGiao", Convert.ToInt32(txtSoLuongGiao.Text));
                cmd.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(txtDonGia.Text));
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                        LoadGiaoCT();
                    else
                        LoadGiaoCTStaff();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnCapNhat1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_SuaGiao", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaPGH", txtMaPGH.Text);
                cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                cmd.Parameters.AddWithValue("@NgayDat", dpNgayDat.Value);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadGiao();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnCapNhat2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_SuaGiaoCT", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaPGH", txtMaPGH.Text);
                cmd.Parameters.AddWithValue("@MaHang", txtMaHang.Text);
                cmd.Parameters.AddWithValue("@SoLuongDat", Convert.ToInt32(txtSoLuongDat.Text));
                cmd.Parameters.AddWithValue("@SoLuongGiao", Convert.ToInt32(txtSoLuongGiao.Text));
                cmd.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(txtDonGia.Text));
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadGiaoCT();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void btnXoa1_Click(object sender, EventArgs e)
        {
            DialogResult ret = MessageBox.Show("Bạn có chắc chắn xóa không? Dữ liệu sẽ không thể khôi phục", "Cảnh báo", MessageBoxButtons.OKCancel);
            if (ret == DialogResult.OK)
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();

                    string maPGH = txtMaPGH.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaGiao", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaPGH", maPGH);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadGiao();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi");
                    }
                    con.Close();
                }
            }
        }

        private void btnXoa2_Click(object sender, EventArgs e)
        {
            DialogResult ret = MessageBox.Show("Bạn có chắc chắn xóa không? Dữ liệu sẽ không thể khôi phục", "Cảnh báo", MessageBoxButtons.OKCancel);
            if (ret == DialogResult.OK)
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();

                    string maPGH = txtMaPGH.Text;
                    string maHang = txtMaHang.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaGiaoCT", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaPGH", maPGH);
                    cmd.Parameters.AddWithValue("@MaHang", maHang);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadGiaoCT();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi");
                    }
                    con.Close();
                }
            }
        }

        private void btnTim2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string maPGH = txtMaPGH.Text;

                SqlCommand cmd;
                if (Session.Role == "Admin" || Session.Role == "Manager")
                    cmd = new SqlCommand("sp_XemGiaoCT", con);
                else
                    cmd = new SqlCommand("sp_XemGiaoCT_Staff", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaPGH", maPGH);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                try
                {
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void btnCuonDenCuoi_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                int lastRow = dataGridView1.Rows.Count - 1;

                dataGridView1.ClearSelection();
                dataGridView1.FirstDisplayedScrollingRowIndex = lastRow; //scroll xuống
            }
        }

        private void btnCuonLenTren_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.FirstDisplayedScrollingRowIndex = 0; //scroll lên
            }
        }
    }
}
