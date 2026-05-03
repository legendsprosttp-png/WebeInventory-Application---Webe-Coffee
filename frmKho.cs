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
    public partial class frmKho : Form
    {
        string sCon;
        public frmKho(string con)
        {
            InitializeComponent();
            sCon = con;
        }
        public void LoadKho()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemKho", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaKho", DBNull.Value);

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
            try { txtMaKho.Text = dataGridView1.Rows[e.RowIndex].Cells["MaKho"].Value.ToString(); } catch { }
            try { txtTenKho.Text = dataGridView1.Rows[e.RowIndex].Cells["TenKho"].Value.ToString(); } catch { }
            try { txtViTriKho.Text = dataGridView1.Rows[e.RowIndex].Cells["ViTriKho"].Value.ToString(); } catch { }
        }

        private void frmKho_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
            {
                btnThemKho.Hide();
                btnCapNhatThongTin.Hide();
                btnXoaKho.Hide();
                btnTimKiem.Hide();
            }
            lMaKho.Hide();
            lTenKho.Hide();
            lViTriKho.Hide();

            txtMaKho.Hide();
            txtTenKho.Hide();
            txtViTriKho.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();


            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemKho", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaKho", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void btnThemKho_Click(object sender, EventArgs e)
        {
            lMaKho.Hide();
            lTenKho.Show();
            lViTriKho.Show();

            txtMaKho.Hide();
            txtTenKho.Show();
            txtViTriKho.Show();

            btnThem.Show();
            btnCapNhat.Hide();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void btnCapNhatThongTin_Click(object sender, EventArgs e)
        {
            lMaKho.Hide();
            lTenKho.Show();
            lViTriKho.Show();

            txtMaKho.Hide();
            txtTenKho.Show();
            txtViTriKho.Show();

            btnThem.Hide();
            btnCapNhat.Show();
            btnXoa.Hide();
            btnTim.Hide();
        }

        private void btnXoaKho_Click(object sender, EventArgs e)
        {
            lMaKho.Show();
            lTenKho.Hide();
            lViTriKho.Hide();

            txtMaKho.Show();
            txtTenKho.Hide();
            txtViTriKho.Hide();

            btnThem.Hide();
            btnCapNhat.Hide();
            btnXoa.Show();
            btnTim.Hide();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            lMaKho.Show();
            lTenKho.Hide();
            lViTriKho.Hide();

            txtMaKho.Show();
            txtTenKho.Hide();
            txtViTriKho.Hide();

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
                string tenKho = txtTenKho.Text;
                string viTriKho = txtViTriKho.Text;

                SqlCommand cmd = new SqlCommand("sp_ThemKho", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenKho", tenKho);
                cmd.Parameters.AddWithValue("@ViTriKho", viTriKho);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadKho();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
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
                string maKho = txtMaKho.Text;
                string tenKho = txtTenKho.Text;
                string viTriKho = txtViTriKho.Text;

                SqlCommand cmd = new SqlCommand("sp_SuaKho", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaKho", maKho);
                cmd.Parameters.AddWithValue("@TenKho", tenKho);
                cmd.Parameters.AddWithValue("@ViTriKho", viTriKho);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadKho();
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
                    string maKho = txtMaKho.Text;

                    SqlCommand cmd = new SqlCommand("sp_XoaKho", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaKho", maKho);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công", "Thông báo");
                        LoadKho();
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

                SqlCommand cmd = new SqlCommand("sp_XemKho", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaKho", txtMaKho.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                catch(SqlException ex)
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
