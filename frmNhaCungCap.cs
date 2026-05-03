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
    public partial class frmNhaCungCap : Form
    {
        string sCon;
        public void LoadNCC()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemNCC", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNCC", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }
        public frmNhaCungCap(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
            {
                themNCCToolStripMenuItem.Visible = false;
                capNhatNCCToolStripMenuItem.Visible = false;
                xoaNCCToolStripMenuItem.Visible = false;
                timKiemToolStripMenuItem.Visible = false;
            }

            lMaNCC.Hide();
            lTenNCC.Hide();
            lDiaChi.Hide();
            lSoDT.Hide();
            lNganHang.Hide();
            lSoTK.Hide();

            txtMaNCC.Hide();
            txtTenNCC.Hide();
            txtDiaChi.Hide();
            txtSoDT.Hide();
            txtNganHang.Hide();
            txtSoTK.Hide();
            
            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();

            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemNCC", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNCC", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void themNCCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lMaNCC.Hide();
            lTenNCC.Show();
            lDiaChi.Show();
            lSoDT.Show();
            lNganHang.Show();
            lSoTK.Show();

            txtMaNCC.Hide();
            txtTenNCC.Show();
            txtDiaChi.Show();
            txtSoDT.Show();
            txtNganHang.Show();
            txtSoTK.Show();

            btnThem.Show();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void capNhatNCCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lMaNCC.Hide();
            lTenNCC.Show();
            lDiaChi.Show();
            lSoDT.Show();
            lNganHang.Show();
            lSoTK.Show();

            txtMaNCC.Hide();
            txtTenNCC.Show();
            txtDiaChi.Show();
            txtSoDT.Show();
            txtNganHang.Show();
            txtSoTK.Show();

            btnThem.Hide();
            btnCapNhat.Show();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void xoaNCCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lMaNCC.Show();
            lTenNCC.Hide();
            lDiaChi.Hide();
            lSoDT.Hide();
            lNganHang.Hide();
            lSoTK.Hide();

            txtMaNCC.Show();
            txtTenNCC.Hide();
            txtDiaChi.Hide();
            txtSoDT.Hide();
            txtNganHang.Hide();
            txtSoTK.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Show();
            btnTim.Hide();
        }

        private void timKiemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lMaNCC.Show();
            lTenNCC.Hide();
            lDiaChi.Hide();
            lSoDT.Hide();
            lNganHang.Hide();
            lSoTK.Hide();

            txtMaNCC.Show();
            txtTenNCC.Hide();
            txtDiaChi.Hide();
            txtSoDT.Hide();
            txtNganHang.Hide();
            txtSoTK.Hide();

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
                string tenNCC = txtTenNCC.Text;
                string diaChi = txtDiaChi.Text;
                string soDT = txtSoDT.Text;
                string nganHang = txtNganHang.Text;
                string soTK = txtSoTK.Text;

                SqlCommand cmd = new SqlCommand("sp_ThemNhaCungCap", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenNCC", tenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@SDT", soDT);
                cmd.Parameters.AddWithValue("@NganHang", nganHang);
                cmd.Parameters.AddWithValue("@SoTK", soTK);
                SqlParameter ketQuaTraVe = new SqlParameter("@ketQuaTraVe", SqlDbType.Int);
                ketQuaTraVe.Direction = ParameterDirection.Output;

                cmd.Parameters.Add(ketQuaTraVe);

                try
                {
                    cmd.ExecuteNonQuery();
                    int kq = (int)cmd.Parameters["@ketQuaTraVe"].Value;
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadNCC();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                con.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaNCC.Text = dataGridView1.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString(); } catch { }
            try { txtTenNCC.Text = dataGridView1.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString(); } catch { }
            try { txtDiaChi.Text = dataGridView1.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString(); } catch { }
            try { txtSoDT.Text = dataGridView1.Rows[e.RowIndex].Cells["SDT"].Value.ToString(); } catch { }
            try { txtNganHang.Text = dataGridView1.Rows[e.RowIndex].Cells["NganHang"].Value.ToString(); } catch { }
            try { txtSoTK.Text = dataGridView1.Rows[e.RowIndex].Cells["SoTK"].Value.ToString(); } catch { }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                //Lấy dữ liệu
                string maNCC = txtMaNCC.Text;
                string tenNCC = txtTenNCC.Text;
                string diaChi = txtDiaChi.Text;
                string soDT = txtSoDT.Text;
                string nganHang = txtNganHang.Text;
                string soTK = txtSoTK.Text;

                SqlCommand cmd = new SqlCommand("sp_SuaNCC", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                cmd.Parameters.AddWithValue("@TenNCC", tenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@SDT", soDT);
                cmd.Parameters.AddWithValue("@NganHang", nganHang);
                cmd.Parameters.AddWithValue("@SoTK", soTK);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadNCC();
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
                    string maNCC = txtMaNCC.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaNCC", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaNCC", maNCC);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadNCC();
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

                string maNCC = txtMaNCC.Text;
                SqlCommand cmd = new SqlCommand("sp_XemNCC", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }
    }
}
