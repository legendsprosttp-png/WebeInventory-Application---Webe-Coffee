using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebeApp
{
    public partial class frmNhapKho : Form
    {
        string sCon;
        public frmNhapKho(string con)
        {
            InitializeComponent();
            sCon = con;
        }

        public void LoadNhap()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                if (Session.Role == "Admin" || Session.Role == "Manager")
                {
                    SqlCommand cmd = new SqlCommand("sp_XemNhap", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaChuyen", DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
                else if (Session.Role == "Staff")
                {
                    string query = "select*from View_Nhap order by MaChuyen";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
            }
        }

        public void LoadNhapCT()
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                try
                {
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                    {
                        SqlCommand cmd = new SqlCommand("sp_XemNhapCT", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaChuyen", DBNull.Value);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                    else if (Session.Role == "Staff")
                    {
                        string query = "select*from View_NhapCT order by MaChuyen";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                }
                catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void frmNhapKho_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Staff")
                btnCapNhatNhap.Hide();
            lMaChuyen.Hide();
            lMaNV.Hide();
            lMaKho.Hide();
            lNgayDuKien.Hide();
            lNgayThucTe.Hide();
            lTrangThai.Hide();
            lMaLo.Hide();
            lSoLuongHang.Hide();
            lDonGia.Hide();

            txtMaChuyen.Hide();
            txtMaNV.Hide();
            txtMaKho.Hide();
            dpNgayDuKien.Hide();
            dpNgayThucTe.Hide();
            rbChoXacNhan.Hide();
            rbDaXacNhan.Hide();
            rbDangThucHien.Hide();
            rbHoanThanh.Hide();
            rbHuy.Hide();
            txtMaLo.Hide();
            txtSoLuongHang.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat.Hide();
        }

        private void btnXemBangNhap_Click(object sender, EventArgs e)
        {
            LoadNhap();
        }

        private void btnXemBangNhapCT_Click(object sender, EventArgs e)
        {
            LoadNhapCT();
        }

        private void btnThemNhap_Click(object sender, EventArgs e)
        {
            lMaChuyen.Hide();
            lMaNV.Show();
            lMaKho.Show();
            lNgayDuKien.Show();
            lNgayThucTe.Hide();
            lTrangThai.Hide();
            lMaLo.Hide();
            lSoLuongHang.Hide();
            lDonGia.Hide();

            txtMaChuyen.Hide();
            txtMaNV.Show();
            txtMaKho.Show();
            dpNgayDuKien.Show();
            dpNgayThucTe.Hide();
            rbChoXacNhan.Hide();
            rbDaXacNhan.Hide();
            rbDangThucHien.Hide();
            rbHoanThanh.Hide();
            rbHuy.Hide();
            txtMaLo.Hide();
            txtSoLuongHang.Hide();
            txtDonGia.Hide();

            btnThem1.Show();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat.Hide();
        }

        private void btnThemNhapCT_Click(object sender, EventArgs e)
        {
            lMaChuyen.Show();
            lMaNV.Hide();
            lMaKho.Hide();
            lNgayDuKien.Hide();
            lNgayThucTe.Hide();
            lTrangThai.Hide();
            lMaLo.Show();
            lSoLuongHang.Show();
            lDonGia.Show();

            txtMaChuyen.Show();
            txtMaNV.Hide();
            txtMaKho.Hide();
            dpNgayDuKien.Hide();
            dpNgayThucTe.Hide();
            rbChoXacNhan.Hide();
            rbDaXacNhan.Hide();
            rbDangThucHien.Hide();
            rbHoanThanh.Hide();
            rbHuy.Hide();
            txtMaLo.Show();
            txtSoLuongHang.Show();
            txtDonGia.Show();

            btnThem1.Hide();
            btnThem2.Show();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat.Hide();
        }

        private void btnTimNhap_Click(object sender, EventArgs e)
        {
            lMaChuyen.Show();
            lMaNV.Hide();
            lMaKho.Hide();
            lNgayDuKien.Hide();
            lNgayThucTe.Hide();
            lTrangThai.Hide();
            lMaLo.Hide();
            lSoLuongHang.Hide();
            lDonGia.Hide();

            txtMaChuyen.Show();
            txtMaNV.Hide();
            txtMaKho.Hide();
            dpNgayDuKien.Hide();
            dpNgayThucTe.Hide();
            rbChoXacNhan.Hide();
            rbDaXacNhan.Hide();
            rbDangThucHien.Hide();
            rbHoanThanh.Hide();
            rbHuy.Hide();
            txtMaLo.Hide();
            txtSoLuongHang.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Show();
            btnTim2.Hide();
            btnCapNhat.Hide();
        }

        private void btnTimNhapCT_Click(object sender, EventArgs e)
        {
            lMaChuyen.Show();
            lMaNV.Hide();
            lMaKho.Hide();
            lNgayDuKien.Hide();
            lNgayThucTe.Hide();
            lTrangThai.Hide();
            lMaLo.Hide();
            lSoLuongHang.Hide();
            lDonGia.Hide();

            txtMaChuyen.Show();
            txtMaNV.Hide();
            txtMaKho.Hide();
            dpNgayDuKien.Hide();
            dpNgayThucTe.Hide();
            rbChoXacNhan.Hide();
            rbDaXacNhan.Hide();
            rbDangThucHien.Hide();
            rbHoanThanh.Hide();
            rbHuy.Hide();
            txtMaLo.Hide();
            txtSoLuongHang.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Show();
            btnCapNhat.Hide();
        }

        private void btnCapNhatNhap_Click(object sender, EventArgs e)
        {
            lMaChuyen.Show();
            lMaNV.Show();
            lMaKho.Show();
            lNgayDuKien.Show();
            lNgayThucTe.Show();
            lTrangThai.Show();
            lMaLo.Hide();
            lSoLuongHang.Hide();
            lDonGia.Hide();

            txtMaChuyen.Show();
            txtMaNV.Show();
            txtMaKho.Show();
            dpNgayDuKien.Show();
            dpNgayThucTe.Show();
            rbChoXacNhan.Show();
            rbDaXacNhan.Show();
            rbDangThucHien.Show();
            rbHoanThanh.Show();
            rbHuy.Show();
            txtMaLo.Hide();
            txtSoLuongHang.Hide();
            txtDonGia.Hide();

            btnThem1.Hide();
            btnThem2.Hide();
            btnTim1.Hide();
            btnTim2.Hide();
            btnCapNhat.Show();
        }

        private void btnThem1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_ThemPhieuChuyen", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@MaKho", txtMaKho.Text);
                cmd.Parameters.AddWithValue("@LoaiNghiepVu", 1);
                cmd.Parameters.AddWithValue("@NgayDuKien", dpNgayDuKien.Value);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadNhap();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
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

        private void btnCuonDenCuoi_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                int lastRow = dataGridView1.Rows.Count - 1;

                dataGridView1.ClearSelection();
                dataGridView1.FirstDisplayedScrollingRowIndex = lastRow; //scroll xuống
            }
        }

        private void btnThem2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_ThemPhieuChuyenCT", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);
                cmd.Parameters.AddWithValue("@MaLo", txtMaLo.Text);
                cmd.Parameters.AddWithValue("@SoLuongHang", Convert.ToInt32(txtSoLuongHang.Text));
                cmd.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(txtDonGia.Text));

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm thành công", "Thông báo");
                    LoadNhapCT();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
                con.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try { txtMaChuyen.Text = dataGridView1.Rows[e.RowIndex].Cells["MaChuyen"].Value.ToString(); } catch { }
            try { txtMaNV.Text = dataGridView1.Rows[e.RowIndex].Cells["MaNV"].Value.ToString(); } catch { }
            try { txtMaLo.Text = dataGridView1.Rows[e.RowIndex].Cells["MaLo"].Value.ToString(); } catch { }
            try { txtMaKho.Text = dataGridView1.Rows[e.RowIndex].Cells["MaKho"].Value.ToString(); } catch { }
            try { txtSoLuongHang.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuongHang"].Value.ToString(); } catch { }
            try { txtDonGia.Text = dataGridView1.Rows[e.RowIndex].Cells["DonGia"].Value.ToString(); } catch { }
            try { dpNgayDuKien.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["NgayDuKien"].Value); } catch { }
            try { dpNgayThucTe.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["NgayThucTe"].Value); } catch { }
            try
            {
                int trangThai = Convert.ToInt16(dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value);
                if (trangThai == 1)
                    rbChoXacNhan.Checked = true;
                else if (trangThai == 2)
                    rbDaXacNhan.Checked = true;
                else if (trangThai == 3)
                    rbDangThucHien.Checked = true;
                else if (trangThai == 4)
                    rbHoanThanh.Checked = true;
                else
                    rbHuy.Checked = true;
            }
            catch { }
        }

        private void btnTim1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();
                try
                {
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                    {
                        SqlCommand cmd = new SqlCommand("sp_XemNhap", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                    else if (Session.Role == "Staff")
                    {
                        string query = "select * from View_Nhap where MaChuyen = @MaChuyen order by MaChuyen";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        da.SelectCommand.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                }
                catch (SqlException ex)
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
                try
                {
                    if (Session.Role == "Admin" || Session.Role == "Manager")
                    {
                        SqlCommand cmd = new SqlCommand("sp_XemNhapCT", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                    else if (Session.Role == "Staff")
                    {
                        string query = "select * from View_NhapCT where MaChuyen = @MaChuyen order by MaChuyen";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        da.SelectCommand.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                int trangThai;
                if (rbChoXacNhan.Checked == true)
                    trangThai = 1;
                else if (rbDaXacNhan.Checked == true)
                    trangThai = 2;
                else if (rbDangThucHien.Checked == true)
                    trangThai = 3;
                else if (rbHoanThanh.Checked == true)
                    trangThai = 4;
                else
                    trangThai = 5;

                SqlCommand cmd = new SqlCommand("sp_CapNhatTrangThaiChuyenKho", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaChuyen", txtMaChuyen.Text);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@MaKho", txtMaKho.Text);
                cmd.Parameters.AddWithValue("@NgayDuKien", dpNgayDuKien.Value);
                cmd.Parameters.AddWithValue("@NgayThucTe", dpNgayThucTe.Value);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật thành công", "Thông báo");
                    LoadNhap();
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