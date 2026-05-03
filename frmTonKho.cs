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
    public partial class frmTonKho : Form
    {
        string sCon;
        public frmTonKho(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        public void LoadKhoCT()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_XemKhoCT", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaLo", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
        }

        private void frmTonKho_Load(object sender, EventArgs e)
        {
            lMaLo.Hide();
            lMaKho.Hide();

            txtMaLo.Hide();
            txtMaKho.Hide();

            btnTim1.Hide();
            btnTim2.Hide();
            LoadKhoCT();
        }


        private void btnXemTonKho_Click(object sender, EventArgs e)
        {
            lMaLo.Hide();
            lMaKho.Hide();

            txtMaLo.Hide();
            txtMaKho.Hide();

            btnTim1.Hide();
            btnTim2.Hide();
            LoadKhoCT();
        }

        private void btnTimTheoLo_Click(object sender, EventArgs e)
        {
            lMaLo.Show();
            lMaKho.Hide();

            txtMaLo.Show();
            txtMaKho.Hide();

            btnTim1.Show();
            btnTim2.Hide();
        }

        private void btnTimTheoKho_Click(object sender, EventArgs e)
        {
            lMaLo.Hide();
            lMaKho.Show();

            txtMaLo.Hide();
            txtMaKho.Show();

            btnTim1.Hide();
            btnTim2.Show();
        }

        private void btnTim1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string maLo = txtMaLo.Text;

                SqlCommand cmd = new SqlCommand("sp_XemKhoCT", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaLo", maLo);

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

        private void btnTim2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string maKho = txtMaKho.Text;
                string query = @"select kct.*, h.DonViTinh
                                from KHOCHITIET kct  join LOHANG l on kct.MaLo = l.MaLo
                                                        join HANG h on l.MaHang = h.MaHang
                                where kct.MaKho = @MaKho";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@MaKho", maKho);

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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaLo.Text = dataGridView1.Rows[e.RowIndex].Cells["MaLo"].Value.ToString(); } catch { }
            try { txtMaKho.Text = dataGridView1.Rows[e.RowIndex].Cells["MaKho"].Value.ToString(); } catch { }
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
