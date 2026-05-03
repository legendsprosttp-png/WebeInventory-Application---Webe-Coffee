namespace WebeApp
{
    partial class frmLoHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoHang));
            this.btnThemLo = new System.Windows.Forms.Button();
            this.btnCapNhatThongTin = new System.Windows.Forms.Button();
            this.btnXoaLo = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lMaLo = new System.Windows.Forms.Label();
            this.lMaHang = new System.Windows.Forms.Label();
            this.lDonGia = new System.Windows.Forms.Label();
            this.lHSD = new System.Windows.Forms.Label();
            this.lNSX = new System.Windows.Forms.Label();
            this.lSoLuong = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtMaLo = new System.Windows.Forms.TextBox();
            this.txtMaHang = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dpHSD = new System.Windows.Forms.DateTimePicker();
            this.dpNSX = new System.Windows.Forms.DateTimePicker();
            this.btnCuonLenTren = new System.Windows.Forms.Button();
            this.btnCuonDenCuoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemLo
            // 
            this.btnThemLo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemLo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemLo.Location = new System.Drawing.Point(0, 0);
            this.btnThemLo.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemLo.Name = "btnThemLo";
            this.btnThemLo.Size = new System.Drawing.Size(209, 36);
            this.btnThemLo.TabIndex = 0;
            this.btnThemLo.Text = "Thêm lô hàng";
            this.btnThemLo.UseVisualStyleBackColor = true;
            this.btnThemLo.Click += new System.EventHandler(this.btnThemLo_Click);
            // 
            // btnCapNhatThongTin
            // 
            this.btnCapNhatThongTin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatThongTin.Location = new System.Drawing.Point(0, 70);
            this.btnCapNhatThongTin.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhatThongTin.Name = "btnCapNhatThongTin";
            this.btnCapNhatThongTin.Size = new System.Drawing.Size(209, 36);
            this.btnCapNhatThongTin.TabIndex = 1;
            this.btnCapNhatThongTin.Text = "Cập nhật thông tin";
            this.btnCapNhatThongTin.UseVisualStyleBackColor = true;
            this.btnCapNhatThongTin.Click += new System.EventHandler(this.btnCapNhatThongTin_Click);
            // 
            // btnXoaLo
            // 
            this.btnXoaLo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaLo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaLo.Location = new System.Drawing.Point(0, 105);
            this.btnXoaLo.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoaLo.Name = "btnXoaLo";
            this.btnXoaLo.Size = new System.Drawing.Size(209, 36);
            this.btnXoaLo.TabIndex = 2;
            this.btnXoaLo.Text = "Xóa lô hàng";
            this.btnXoaLo.UseVisualStyleBackColor = true;
            this.btnXoaLo.Click += new System.EventHandler(this.btnXoaLo_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(0, 35);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(209, 36);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // lMaLo
            // 
            this.lMaLo.AutoSize = true;
            this.lMaLo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMaLo.Location = new System.Drawing.Point(119, 282);
            this.lMaLo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMaLo.Name = "lMaLo";
            this.lMaLo.Size = new System.Drawing.Size(60, 25);
            this.lMaLo.TabIndex = 4;
            this.lMaLo.Text = "Mã lô";
            // 
            // lMaHang
            // 
            this.lMaHang.AutoSize = true;
            this.lMaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMaHang.Location = new System.Drawing.Point(90, 328);
            this.lMaHang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMaHang.Name = "lMaHang";
            this.lMaHang.Size = new System.Drawing.Size(89, 25);
            this.lMaHang.TabIndex = 5;
            this.lMaHang.Text = "Mã hàng";
            // 
            // lDonGia
            // 
            this.lDonGia.AutoSize = true;
            this.lDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lDonGia.Location = new System.Drawing.Point(100, 376);
            this.lDonGia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lDonGia.Name = "lDonGia";
            this.lDonGia.Size = new System.Drawing.Size(79, 25);
            this.lDonGia.TabIndex = 6;
            this.lDonGia.Text = "Đơn giá";
            // 
            // lHSD
            // 
            this.lHSD.AutoSize = true;
            this.lHSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lHSD.Location = new System.Drawing.Point(56, 426);
            this.lHSD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lHSD.Name = "lHSD";
            this.lHSD.Size = new System.Drawing.Size(123, 25);
            this.lHSD.TabIndex = 7;
            this.lHSD.Text = "Hạn sử dụng";
            // 
            // lNSX
            // 
            this.lNSX.AutoSize = true;
            this.lNSX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lNSX.Location = new System.Drawing.Point(42, 473);
            this.lNSX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lNSX.Name = "lNSX";
            this.lNSX.Size = new System.Drawing.Size(137, 25);
            this.lNSX.TabIndex = 8;
            this.lNSX.Text = "Ngày sản xuất";
            // 
            // lSoLuong
            // 
            this.lSoLuong.AutoSize = true;
            this.lSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lSoLuong.Location = new System.Drawing.Point(89, 524);
            this.lSoLuong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lSoLuong.Name = "lSoLuong";
            this.lSoLuong.Size = new System.Drawing.Size(90, 25);
            this.lSoLuong.TabIndex = 9;
            this.lSoLuong.Text = "Số lượng";
            // 
            // btnThem
            // 
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(145, 577);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(159, 36);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Location = new System.Drawing.Point(145, 577);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(159, 36);
            this.btnCapNhat.TabIndex = 11;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(386, 276);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(120, 36);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(386, 276);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(120, 36);
            this.btnTim.TabIndex = 13;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // txtMaLo
            // 
            this.txtMaLo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaLo.Location = new System.Drawing.Point(203, 279);
            this.txtMaLo.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaLo.MaxLength = 8;
            this.txtMaLo.Name = "txtMaLo";
            this.txtMaLo.Size = new System.Drawing.Size(162, 30);
            this.txtMaLo.TabIndex = 14;
            // 
            // txtMaHang
            // 
            this.txtMaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaHang.Location = new System.Drawing.Point(203, 325);
            this.txtMaHang.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaHang.MaxLength = 5;
            this.txtMaHang.Name = "txtMaHang";
            this.txtMaHang.Size = new System.Drawing.Size(162, 30);
            this.txtMaHang.TabIndex = 15;
            // 
            // txtDonGia
            // 
            this.txtDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDonGia.Location = new System.Drawing.Point(203, 373);
            this.txtDonGia.Margin = new System.Windows.Forms.Padding(4);
            this.txtDonGia.MaxLength = 7;
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(162, 30);
            this.txtDonGia.TabIndex = 16;
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoLuong.Location = new System.Drawing.Point(203, 521);
            this.txtSoLuong.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoLuong.MaxLength = 4;
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(162, 30);
            this.txtSoLuong.TabIndex = 19;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(555, 13);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(814, 627);
            this.dataGridView1.TabIndex = 20;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // dpHSD
            // 
            this.dpHSD.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpHSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpHSD.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpHSD.Location = new System.Drawing.Point(203, 423);
            this.dpHSD.Margin = new System.Windows.Forms.Padding(4);
            this.dpHSD.Name = "dpHSD";
            this.dpHSD.Size = new System.Drawing.Size(162, 28);
            this.dpHSD.TabIndex = 21;
            // 
            // dpNSX
            // 
            this.dpNSX.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpNSX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpNSX.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpNSX.Location = new System.Drawing.Point(203, 470);
            this.dpNSX.Margin = new System.Windows.Forms.Padding(4);
            this.dpNSX.Name = "dpNSX";
            this.dpNSX.Size = new System.Drawing.Size(162, 28);
            this.dpNSX.TabIndex = 22;
            // 
            // btnCuonLenTren
            // 
            this.btnCuonLenTren.BackgroundImage = global::WebeApp.Properties.Resources.upArrow;
            this.btnCuonLenTren.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonLenTren.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCuonLenTren.Location = new System.Drawing.Point(518, 575);
            this.btnCuonLenTren.Name = "btnCuonLenTren";
            this.btnCuonLenTren.Size = new System.Drawing.Size(30, 30);
            this.btnCuonLenTren.TabIndex = 23;
            this.btnCuonLenTren.UseVisualStyleBackColor = true;
            this.btnCuonLenTren.Click += new System.EventHandler(this.btnCuonLenTren_Click);
            // 
            // btnCuonDenCuoi
            // 
            this.btnCuonDenCuoi.BackgroundImage = global::WebeApp.Properties.Resources.downArrow;
            this.btnCuonDenCuoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonDenCuoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCuonDenCuoi.Location = new System.Drawing.Point(518, 610);
            this.btnCuonDenCuoi.Name = "btnCuonDenCuoi";
            this.btnCuonDenCuoi.Size = new System.Drawing.Size(30, 30);
            this.btnCuonDenCuoi.TabIndex = 24;
            this.btnCuonDenCuoi.UseVisualStyleBackColor = true;
            this.btnCuonDenCuoi.Click += new System.EventHandler(this.btnCuonDenCuoi_Click);
            // 
            // frmLoHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnCuonDenCuoi);
            this.Controls.Add(this.btnCuonLenTren);
            this.Controls.Add(this.dpNSX);
            this.Controls.Add(this.dpHSD);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtSoLuong);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.txtMaHang);
            this.Controls.Add(this.txtMaLo);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lSoLuong);
            this.Controls.Add(this.lNSX);
            this.Controls.Add(this.lHSD);
            this.Controls.Add(this.lDonGia);
            this.Controls.Add(this.lMaHang);
            this.Controls.Add(this.lMaLo);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnXoaLo);
            this.Controls.Add(this.btnCapNhatThongTin);
            this.Controls.Add(this.btnThemLo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLoHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Lô Hàng - Webe Coffee";
            this.Load += new System.EventHandler(this.frmLoHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemLo;
        private System.Windows.Forms.Button btnCapNhatThongTin;
        private System.Windows.Forms.Button btnXoaLo;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lMaLo;
        private System.Windows.Forms.Label lMaHang;
        private System.Windows.Forms.Label lDonGia;
        private System.Windows.Forms.Label lHSD;
        private System.Windows.Forms.Label lNSX;
        private System.Windows.Forms.Label lSoLuong;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnCapNhat;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtMaLo;
        private System.Windows.Forms.TextBox txtMaHang;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dpHSD;
        private System.Windows.Forms.DateTimePicker dpNSX;
        private System.Windows.Forms.Button btnCuonLenTren;
        private System.Windows.Forms.Button btnCuonDenCuoi;
    }
}