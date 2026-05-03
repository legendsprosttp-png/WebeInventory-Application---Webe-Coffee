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
    public partial class frmLoHang : Form
    {
        string sCon;
        public frmLoHang(string con)
        {
            InitializeComponent();
            sCon = con;
        }
        public void LoadLo()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                if (Session.Role == "Admin" || Session.Role == "Manager")
                {
                    SqlCommand cmd = new SqlCommand("sp_XemLoHang", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLo", DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                else
                {
                    string query = "select*from View_LOHANG";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
            }
        }

        private void frmLoHang_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
            {
                btnCapNhatThongTin.Hide();
                btnXoaLo.Hide();
            }

            lMaLo.Hide();
            lMaHang.Hide();
            lDonGia.Hide();
            lHSD.Hide();
            lNSX.Hide();
            lSoLuong.Hide();

            txtMaLo.Hide();
            txtMaHang.Hide();
            txtDonGia.Hide();
            dpHSD.Hide();
            dpNSX.Hide();
            txtSoLuong.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();

            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                if (Session.Role == "Admin" || Session.Role == "Manager")
                {
                    SqlCommand cmd = new SqlCommand("sp_XemLoHang", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaLo", DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                else
                {
                    string query = "select*from View_LOHANG";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaLo.Text = dataGridView1.Rows[e.RowIndex].Cells["MaLo"].Value.ToString(); } catch { }
            try { txtMaHang.Text = dataGridView1.Rows[e.RowIndex].Cells["MaHang"].Value.ToString(); } catch { }
            try { txtDonGia.Text = dataGridView1.Rows[e.RowIndex].Cells["DonGia"].Value.ToString(); } catch { }
            try { dpHSD.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["HSD"].Value); } catch { }
            try { dpNSX.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["NSX"].Value); } catch { }
            try { txtSoLuong.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString(); } catch { }
        }

        private void btnThemLo_Click(object sender, EventArgs e)
        {
            lMaLo.Hide();
            lMaHang.Show();
            lDonGia.Show();
            lHSD.Show();
            lNSX.Show();
            lSoLuong.Show();

            txtMaLo.Hide();
            txtMaHang.Show();
            txtDonGia.Show();
            dpHSD.Show();
            dpNSX.Show();
            txtSoLuong.Show();

            btnThem.Show();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void btnCapNhatThongTin_Click(object sender, EventArgs e)
        {
            lMaLo.Hide();
            lMaHang.Show();
            lDonGia.Show();
            lHSD.Show();
            lNSX.Show();
            lSoLuong.Show();

            txtMaLo.Hide();
            txtMaHang.Show();
            txtDonGia.Show();
            dpHSD.Show();
            dpNSX.Show();
            txtSoLuong.Show();

            btnThem.Hide();
            btnCapNhat.Show();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void btnXoaLo_Click(object sender, EventArgs e)
        {
            lMaLo.Show();
            lMaHang.Hide();
            lDonGia.Hide();
            lHSD.Hide();
            lNSX.Hide();
            lSoLuong.Hide();

            txtMaLo.Show();
            txtMaHang.Hide();
            txtDonGia.Hide();
            dpHSD.Hide();
            dpNSX.Hide();
            txtSoLuong.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Show();
            btnTim.Hide();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            lMaLo.Show();
            lMaHang.Hide();
            lDonGia.Hide();
            lHSD.Hide();
            lNSX.Hide();
            lSoLuong.Hide();

            txtMaLo.Show();
            txtMaHang.Hide();
            txtDonGia.Hide();
            dpHSD.Hide();
            dpNSX.Hide();
            txtSoLuong.Hide();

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
                string maHang = txtMaHang.Text;
                decimal donGia = Convert.ToDecimal(txtDonGia.Text);
                int soLuong = Convert.ToInt32(txtSoLuong.Text);

                SqlCommand cmd = new SqlCommand("sp_ThemLoHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHang", maHang);
                cmd.Parameters.AddWithValue("@DonGia", donGia);
                cmd.Parameters.AddWithValue("@HSD", dpHSD.Value);
                cmd.Parameters.AddWithValue("@NSX", dpNSX.Value);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                SqlParameter ketQuaTraVe = new SqlParameter("@ketQuaTraVe", SqlDbType.Int);
                ketQuaTraVe.Direction = ParameterDirection.Output;

                cmd.Parameters.Add(ketQuaTraVe);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadLo();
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
                string maLo = txtMaLo.Text;
                string maHang = txtMaHang.Text;
                decimal donGia = Convert.ToDecimal(txtDonGia.Text);
                int soLuong = Convert.ToInt32(txtSoLuong.Text);

                SqlCommand cmd = new SqlCommand("sp_SuaLoHang", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaLo", maLo);
                cmd.Parameters.AddWithValue("@MaHang", maHang);
                cmd.Parameters.AddWithValue("@DonGia", donGia);
                cmd.Parameters.AddWithValue("@HSD", dpHSD.Value);
                cmd.Parameters.AddWithValue("@NSX", dpNSX.Value);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadLo();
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
                    string maLo = txtMaLo.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaLoHang", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaLo", maLo);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadLo();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi");
                    }
                    con.Close();
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                try
                {
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                    {
                        string maLo = txtMaLo.Text;

                        SqlCommand cmd = new SqlCommand("sp_XemLoHang", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaLo", maLo);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                    else
                    {
                        string query = "select*from View_LOHANG where MaLo = '"+ txtMaLo.Text+"'";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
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
