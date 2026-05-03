namespace WebeApp
{
    partial class frmNhapKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhapKho));
            this.lMaChuyen = new System.Windows.Forms.Label();
            this.lMaNV = new System.Windows.Forms.Label();
            this.lMaKho = new System.Windows.Forms.Label();
            this.btnThemNhap = new System.Windows.Forms.Button();
            this.btnThemNhapCT = new System.Windows.Forms.Button();
            this.btnCapNhatNhap = new System.Windows.Forms.Button();
            this.btnTimNhap = new System.Windows.Forms.Button();
            this.lNgayDuKien = new System.Windows.Forms.Label();
            this.lNgayThucTe = new System.Windows.Forms.Label();
            this.lTrangThai = new System.Windows.Forms.Label();
            this.txtMaChuyen = new System.Windows.Forms.TextBox();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.txtMaKho = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dpNgayDuKien = new System.Windows.Forms.DateTimePicker();
            this.dpNgayThucTe = new System.Windows.Forms.DateTimePicker();
            this.rbChoXacNhan = new System.Windows.Forms.RadioButton();
            this.rbDaXacNhan = new System.Windows.Forms.RadioButton();
            this.rbDangThucHien = new System.Windows.Forms.RadioButton();
            this.rbHoanThanh = new System.Windows.Forms.RadioButton();
            this.rbHuy = new System.Windows.Forms.RadioButton();
            this.btnTimNhapCT = new System.Windows.Forms.Button();
            this.btnXemBangNhap = new System.Windows.Forms.Button();
            this.btnXemBangNhapCT = new System.Windows.Forms.Button();
            this.btnThem1 = new System.Windows.Forms.Button();
            this.btnThem2 = new System.Windows.Forms.Button();
            this.btnTim1 = new System.Windows.Forms.Button();
            this.btnTim2 = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.lSoLuongHang = new System.Windows.Forms.Label();
            this.lDonGia = new System.Windows.Forms.Label();
            this.txtSoLuongHang = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.txtMaLo = new System.Windows.Forms.TextBox();
            this.lMaLo = new System.Windows.Forms.Label();
            this.btnCuonDenCuoi = new System.Windows.Forms.Button();
            this.btnCuonLenTren = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lMaChuyen
            // 
            this.lMaChuyen.AutoSize = true;
            this.lMaChuyen.Location = new System.Drawing.Point(91, 213);
            this.lMaChuyen.Name = "lMaChuyen";
            this.lMaChuyen.Size = new System.Drawing.Size(109, 25);
            this.lMaChuyen.TabIndex = 0;
            this.lMaChuyen.Text = "Mã chuyển";
            // 
            // lMaNV
            // 
            this.lMaNV.AutoSize = true;
            this.lMaNV.Location = new System.Drawing.Point(70, 259);
            this.lMaNV.Name = "lMaNV";
            this.lMaNV.Size = new System.Drawing.Size(130, 25);
            this.lMaNV.TabIndex = 1;
            this.lMaNV.Text = "Mã nhân viên";
            // 
            // lMaKho
            // 
            this.lMaKho.AutoSize = true;
            this.lMaKho.Location = new System.Drawing.Point(123, 301);
            this.lMaKho.Name = "lMaKho";
            this.lMaKho.Size = new System.Drawing.Size(77, 25);
            this.lMaKho.TabIndex = 2;
            this.lMaKho.Text = "Mã kho";
            // 
            // btnThemNhap
            // 
            this.btnThemNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemNhap.Location = new System.Drawing.Point(0, 0);
            this.btnThemNhap.Name = "btnThemNhap";
            this.btnThemNhap.Size = new System.Drawing.Size(286, 36);
            this.btnThemNhap.TabIndex = 3;
            this.btnThemNhap.Text = "Thêm phiếu nhập";
            this.btnThemNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemNhap.UseVisualStyleBackColor = true;
            this.btnThemNhap.Click += new System.EventHandler(this.btnThemNhap_Click);
            // 
            // btnThemNhapCT
            // 
            this.btnThemNhapCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemNhapCT.Location = new System.Drawing.Point(0, 34);
            this.btnThemNhapCT.Name = "btnThemNhapCT";
            this.btnThemNhapCT.Size = new System.Drawing.Size(286, 36);
            this.btnThemNhapCT.TabIndex = 4;
            this.btnThemNhapCT.Text = "Thêm chi tiết phiếu nhập";
            this.btnThemNhapCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemNhapCT.UseVisualStyleBackColor = true;
            this.btnThemNhapCT.Click += new System.EventHandler(this.btnThemNhapCT_Click);
            // 
            // btnCapNhatNhap
            // 
            this.btnCapNhatNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatNhap.Location = new System.Drawing.Point(0, 135);
            this.btnCapNhatNhap.Name = "btnCapNhatNhap";
            this.btnCapNhatNhap.Size = new System.Drawing.Size(286, 36);
            this.btnCapNhatNhap.TabIndex = 5;
            this.btnCapNhatNhap.Text = "Cập nhật thông tin phiếu nhập";
            this.btnCapNhatNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapNhatNhap.UseVisualStyleBackColor = true;
            this.btnCapNhatNhap.Click += new System.EventHandler(this.btnCapNhatNhap_Click);
            // 
            // btnTimNhap
            // 
            this.btnTimNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimNhap.Location = new System.Drawing.Point(0, 68);
            this.btnTimNhap.Name = "btnTimNhap";
            this.btnTimNhap.Size = new System.Drawing.Size(286, 36);
            this.btnTimNhap.TabIndex = 6;
            this.btnTimNhap.Text = "Tìm phiếu nhập";
            this.btnTimNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimNhap.UseVisualStyleBackColor = true;
            this.btnTimNhap.Click += new System.EventHandler(this.btnTimNhap_Click);
            // 
            // lNgayDuKien
            // 
            this.lNgayDuKien.AutoSize = true;
            this.lNgayDuKien.Location = new System.Drawing.Point(74, 351);
            this.lNgayDuKien.Name = "lNgayDuKien";
            this.lNgayDuKien.Size = new System.Drawing.Size(126, 25);
            this.lNgayDuKien.TabIndex = 7;
            this.lNgayDuKien.Text = "Ngày dự kiến";
            // 
            // lNgayThucTe
            // 
            this.lNgayThucTe.AutoSize = true;
            this.lNgayThucTe.Location = new System.Drawing.Point(79, 397);
            this.lNgayThucTe.Name = "lNgayThucTe";
            this.lNgayThucTe.Size = new System.Drawing.Size(121, 25);
            this.lNgayThucTe.TabIndex = 8;
            this.lNgayThucTe.Text = "Ngày thực tế";
            // 
            // lTrangThai
            // 
            this.lTrangThai.AutoSize = true;
            this.lTrangThai.Location = new System.Drawing.Point(100, 441);
            this.lTrangThai.Name = "lTrangThai";
            this.lTrangThai.Size = new System.Drawing.Size(100, 25);
            this.lTrangThai.TabIndex = 9;
            this.lTrangThai.Text = "Trạng thái";
            // 
            // txtMaChuyen
            // 
            this.txtMaChuyen.Location = new System.Drawing.Point(215, 210);
            this.txtMaChuyen.MaxLength = 9;
            this.txtMaChuyen.Name = "txtMaChuyen";
            this.txtMaChuyen.Size = new System.Drawing.Size(134, 30);
            this.txtMaChuyen.TabIndex = 10;
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(215, 257);
            this.txtMaNV.MaxLength = 6;
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(134, 30);
            this.txtMaNV.TabIndex = 11;
            // 
            // txtMaKho
            // 
            this.txtMaKho.Location = new System.Drawing.Point(215, 302);
            this.txtMaKho.MaxLength = 4;
            this.txtMaKho.Name = "txtMaKho";
            this.txtMaKho.Size = new System.Drawing.Size(134, 30);
            this.txtMaKho.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(552, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(818, 629);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // dpNgayDuKien
            // 
            this.dpNgayDuKien.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpNgayDuKien.Location = new System.Drawing.Point(215, 349);
            this.dpNgayDuKien.Name = "dpNgayDuKien";
            this.dpNgayDuKien.Size = new System.Drawing.Size(134, 30);
            this.dpNgayDuKien.TabIndex = 14;
            // 
            // dpNgayThucTe
            // 
            this.dpNgayThucTe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpNgayThucTe.Location = new System.Drawing.Point(215, 395);
            this.dpNgayThucTe.Name = "dpNgayThucTe";
            this.dpNgayThucTe.Size = new System.Drawing.Size(134, 30);
            this.dpNgayThucTe.TabIndex = 15;
            // 
            // rbChoXacNhan
            // 
            this.rbChoXacNhan.AutoSize = true;
            this.rbChoXacNhan.Location = new System.Drawing.Point(215, 438);
            this.rbChoXacNhan.Name = "rbChoXacNhan";
            this.rbChoXacNhan.Size = new System.Drawing.Size(155, 29);
            this.rbChoXacNhan.TabIndex = 16;
            this.rbChoXacNhan.TabStop = true;
            this.rbChoXacNhan.Text = "Chờ xác nhận";
            this.rbChoXacNhan.UseVisualStyleBackColor = true;
            // 
            // rbDaXacNhan
            // 
            this.rbDaXacNhan.AutoSize = true;
            this.rbDaXacNhan.Location = new System.Drawing.Point(215, 467);
            this.rbDaXacNhan.Name = "rbDaXacNhan";
            this.rbDaXacNhan.Size = new System.Drawing.Size(143, 29);
            this.rbDaXacNhan.TabIndex = 17;
            this.rbDaXacNhan.TabStop = true;
            this.rbDaXacNhan.Text = "Đã xác nhận";
            this.rbDaXacNhan.UseVisualStyleBackColor = true;
            // 
            // rbDangThucHien
            // 
            this.rbDangThucHien.AutoSize = true;
            this.rbDangThucHien.Location = new System.Drawing.Point(215, 498);
            this.rbDangThucHien.Name = "rbDangThucHien";
            this.rbDangThucHien.Size = new System.Drawing.Size(164, 29);
            this.rbDangThucHien.TabIndex = 18;
            this.rbDangThucHien.TabStop = true;
            this.rbDangThucHien.Text = "Đang thực hiện";
            this.rbDangThucHien.UseVisualStyleBackColor = true;
            // 
            // rbHoanThanh
            // 
            this.rbHoanThanh.AutoSize = true;
            this.rbHoanThanh.Location = new System.Drawing.Point(215, 530);
            this.rbHoanThanh.Name = "rbHoanThanh";
            this.rbHoanThanh.Size = new System.Drawing.Size(134, 29);
            this.rbHoanThanh.TabIndex = 19;
            this.rbHoanThanh.TabStop = true;
            this.rbHoanThanh.Text = "Hoàn thành";
            this.rbHoanThanh.UseVisualStyleBackColor = true;
            // 
            // rbHuy
            // 
            this.rbHuy.AutoSize = true;
            this.rbHuy.Location = new System.Drawing.Point(215, 562);
            this.rbHuy.Name = "rbHuy";
            this.rbHuy.Size = new System.Drawing.Size(68, 29);
            this.rbHuy.TabIndex = 20;
            this.rbHuy.TabStop = true;
            this.rbHuy.Text = "Hủy";
            this.rbHuy.UseVisualStyleBackColor = true;
            // 
            // btnTimNhapCT
            // 
            this.btnTimNhapCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimNhapCT.Location = new System.Drawing.Point(0, 102);
            this.btnTimNhapCT.Name = "btnTimNhapCT";
            this.btnTimNhapCT.Size = new System.Drawing.Size(286, 36);
            this.btnTimNhapCT.TabIndex = 21;
            this.btnTimNhapCT.Text = "Tìm chi tiết nhập";
            this.btnTimNhapCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimNhapCT.UseVisualStyleBackColor = true;
            this.btnTimNhapCT.Click += new System.EventHandler(this.btnTimNhapCT_Click);
            // 
            // btnXemBangNhap
            // 
            this.btnXemBangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemBangNhap.Location = new System.Drawing.Point(324, 0);
            this.btnXemBangNhap.Name = "btnXemBangNhap";
            this.btnXemBangNhap.Size = new System.Drawing.Size(202, 36);
            this.btnXemBangNhap.TabIndex = 22;
            this.btnXemBangNhap.Text = "Xem bảng nhập";
            this.btnXemBangNhap.UseVisualStyleBackColor = true;
            this.btnXemBangNhap.Click += new System.EventHandler(this.btnXemBangNhap_Click);
            // 
            // btnXemBangNhapCT
            // 
            this.btnXemBangNhapCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemBangNhapCT.Location = new System.Drawing.Point(324, 34);
            this.btnXemBangNhapCT.Name = "btnXemBangNhapCT";
            this.btnXemBangNhapCT.Size = new System.Drawing.Size(202, 36);
            this.btnXemBangNhapCT.TabIndex = 23;
            this.btnXemBangNhapCT.Text = "Xem bảng nhập CT";
            this.btnXemBangNhapCT.UseVisualStyleBackColor = true;
            this.btnXemBangNhapCT.Click += new System.EventHandler(this.btnXemBangNhapCT_Click);
            // 
            // btnThem1
            // 
            this.btnThem1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem1.Location = new System.Drawing.Point(56, 611);
            this.btnThem1.Name = "btnThem1";
            this.btnThem1.Size = new System.Drawing.Size(112, 36);
            this.btnThem1.TabIndex = 24;
            this.btnThem1.Text = "Thêm";
            this.btnThem1.UseVisualStyleBackColor = true;
            this.btnThem1.Click += new System.EventHandler(this.btnThem1_Click);
            // 
            // btnThem2
            // 
            this.btnThem2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem2.Location = new System.Drawing.Point(157, 611);
            this.btnThem2.Name = "btnThem2";
            this.btnThem2.Size = new System.Drawing.Size(112, 36);
            this.btnThem2.TabIndex = 25;
            this.btnThem2.Text = "Thêm";
            this.btnThem2.UseVisualStyleBackColor = true;
            this.btnThem2.Click += new System.EventHandler(this.btnThem2_Click);
            // 
            // btnTim1
            // 
            this.btnTim1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim1.Location = new System.Drawing.Point(379, 207);
            this.btnTim1.Name = "btnTim1";
            this.btnTim1.Size = new System.Drawing.Size(112, 36);
            this.btnTim1.TabIndex = 26;
            this.btnTim1.Text = "Tìm";
            this.btnTim1.UseVisualStyleBackColor = true;
            this.btnTim1.Click += new System.EventHandler(this.btnTim1_Click);
            // 
            // btnTim2
            // 
            this.btnTim2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim2.Location = new System.Drawing.Point(379, 235);
            this.btnTim2.Name = "btnTim2";
            this.btnTim2.Size = new System.Drawing.Size(112, 36);
            this.btnTim2.TabIndex = 27;
            this.btnTim2.Text = "Tìm";
            this.btnTim2.UseVisualStyleBackColor = true;
            this.btnTim2.Click += new System.EventHandler(this.btnTim2_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Location = new System.Drawing.Point(292, 611);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(112, 36);
            this.btnCapNhat.TabIndex = 28;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // lSoLuongHang
            // 
            this.lSoLuongHang.AutoSize = true;
            this.lSoLuongHang.Location = new System.Drawing.Point(110, 305);
            this.lSoLuongHang.Name = "lSoLuongHang";
            this.lSoLuongHang.Size = new System.Drawing.Size(90, 25);
            this.lSoLuongHang.TabIndex = 29;
            this.lSoLuongHang.Text = "Số lượng";
            // 
            // lDonGia
            // 
            this.lDonGia.AutoSize = true;
            this.lDonGia.Location = new System.Drawing.Point(121, 351);
            this.lDonGia.Name = "lDonGia";
            this.lDonGia.Size = new System.Drawing.Size(79, 25);
            this.lDonGia.TabIndex = 30;
            this.lDonGia.Text = "Đơn giá";
            // 
            // txtSoLuongHang
            // 
            this.txtSoLuongHang.Location = new System.Drawing.Point(215, 302);
            this.txtSoLuongHang.MaxLength = 4;
            this.txtSoLuongHang.Name = "txtSoLuongHang";
            this.txtSoLuongHang.Size = new System.Drawing.Size(134, 30);
            this.txtSoLuongHang.TabIndex = 31;
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(215, 349);
            this.txtDonGia.MaxLength = 8;
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(134, 30);
            this.txtDonGia.TabIndex = 32;
            // 
            // txtMaLo
            // 
            this.txtMaLo.Location = new System.Drawing.Point(215, 257);
            this.txtMaLo.MaxLength = 8;
            this.txtMaLo.Name = "txtMaLo";
            this.txtMaLo.Size = new System.Drawing.Size(134, 30);
            this.txtMaLo.TabIndex = 33;
            // 
            // lMaLo
            // 
            this.lMaLo.AutoSize = true;
            this.lMaLo.Location = new System.Drawing.Point(140, 258);
            this.lMaLo.Name = "lMaLo";
            this.lMaLo.Size = new System.Drawing.Size(60, 25);
            this.lMaLo.TabIndex = 34;
            this.lMaLo.Text = "Mã lô";
            // 
            // btnCuonDenCuoi
            // 
            this.btnCuonDenCuoi.BackgroundImage = global::WebeApp.Properties.Resources.downArrow;
            this.btnCuonDenCuoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonDenCuoi.Location = new System.Drawing.Point(516, 611);
            this.btnCuonDenCuoi.Name = "btnCuonDenCuoi";
            this.btnCuonDenCuoi.Size = new System.Drawing.Size(30, 30);
            this.btnCuonDenCuoi.TabIndex = 36;
            this.btnCuonDenCuoi.UseVisualStyleBackColor = true;
            this.btnCuonDenCuoi.Click += new System.EventHandler(this.btnCuonDenCuoi_Click);
            // 
            // btnCuonLenTren
            // 
            this.btnCuonLenTren.BackgroundImage = global::WebeApp.Properties.Resources.upArrow;
            this.btnCuonLenTren.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonLenTren.Location = new System.Drawing.Point(516, 575);
            this.btnCuonLenTren.Name = "btnCuonLenTren";
            this.btnCuonLenTren.Size = new System.Drawing.Size(30, 30);
            this.btnCuonLenTren.TabIndex = 35;
            this.btnCuonLenTren.UseVisualStyleBackColor = true;
            this.btnCuonLenTren.Click += new System.EventHandler(this.btnCuonLenTren_Click);
            // 
            // frmNhapKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnCuonDenCuoi);
            this.Controls.Add(this.btnCuonLenTren);
            this.Controls.Add(this.lMaLo);
            this.Controls.Add(this.txtMaLo);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.txtSoLuongHang);
            this.Controls.Add(this.lDonGia);
            this.Controls.Add(this.lSoLuongHang);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnTim2);
            this.Controls.Add(this.btnTim1);
            this.Controls.Add(this.btnThem2);
            this.Controls.Add(this.btnThem1);
            this.Controls.Add(this.btnXemBangNhapCT);
            this.Controls.Add(this.btnXemBangNhap);
            this.Controls.Add(this.btnTimNhapCT);
            this.Controls.Add(this.rbHuy);
            this.Controls.Add(this.rbHoanThanh);
            this.Controls.Add(this.rbDangThucHien);
            this.Controls.Add(this.rbDaXacNhan);
            this.Controls.Add(this.rbChoXacNhan);
            this.Controls.Add(this.dpNgayThucTe);
            this.Controls.Add(this.dpNgayDuKien);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtMaKho);
            this.Controls.Add(this.txtMaNV);
            this.Controls.Add(this.txtMaChuyen);
            this.Controls.Add(this.lTrangThai);
            this.Controls.Add(this.lNgayThucTe);
            this.Controls.Add(this.lNgayDuKien);
            this.Controls.Add(this.btnTimNhap);
            this.Controls.Add(this.btnCapNhatNhap);
            this.Controls.Add(this.btnThemNhapCT);
            this.Controls.Add(this.btnThemNhap);
            this.Controls.Add(this.lMaKho);
            this.Controls.Add(this.lMaNV);
            this.Controls.Add(this.lMaChuyen);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNhapKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Nhập Kho - Webe Coffee";
            this.Load += new System.EventHandler(this.frmNhapKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lMaChuyen;
        private System.Windows.Forms.Label lMaNV;
        private System.Windows.Forms.Label lMaKho;
        private System.Windows.Forms.Button btnThemNhap;
        private System.Windows.Forms.Button btnThemNhapCT;
        private System.Windows.Forms.Button btnCapNhatNhap;
        private System.Windows.Forms.Button btnTimNhap;
        private System.Windows.Forms.Label lNgayDuKien;
        private System.Windows.Forms.Label lNgayThucTe;
        private System.Windows.Forms.Label lTrangThai;
        private System.Windows.Forms.TextBox txtMaChuyen;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.TextBox txtMaKho;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dpNgayDuKien;
        private System.Windows.Forms.DateTimePicker dpNgayThucTe;
        private System.Windows.Forms.RadioButton rbChoXacNhan;
        private System.Windows.Forms.RadioButton rbDaXacNhan;
        private System.Windows.Forms.RadioButton rbDangThucHien;
        private System.Windows.Forms.RadioButton rbHoanThanh;
        private System.Windows.Forms.RadioButton rbHuy;
        private System.Windows.Forms.Button btnTimNhapCT;
        private System.Windows.Forms.Button btnXemBangNhap;
        private System.Windows.Forms.Button btnXemBangNhapCT;
        private System.Windows.Forms.Button btnThem1;
        private System.Windows.Forms.Button btnThem2;
        private System.Windows.Forms.Button btnTim1;
        private System.Windows.Forms.Button btnTim2;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Label lSoLuongHang;
        private System.Windows.Forms.Label lDonGia;
        private System.Windows.Forms.TextBox txtSoLuongHang;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.TextBox txtMaLo;
        private System.Windows.Forms.Label lMaLo;
        private System.Windows.Forms.Button btnCuonLenTren;
        private System.Windows.Forms.Button btnCuonDenCuoi;
    }
}