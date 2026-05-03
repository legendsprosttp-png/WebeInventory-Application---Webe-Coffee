namespace WebeApp
{
    partial class frmGiao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiao));
            this.btnThemGiao = new System.Windows.Forms.Button();
            this.btnCapNhatGiao = new System.Windows.Forms.Button();
            this.btnXoaGiao = new System.Windows.Forms.Button();
            this.btnTimGiao = new System.Windows.Forms.Button();
            this.btnThemGiaoCT = new System.Windows.Forms.Button();
            this.btnCapNhatGiaoCT = new System.Windows.Forms.Button();
            this.btnXoaGiaoCT = new System.Windows.Forms.Button();
            this.btnTimGiaoCT = new System.Windows.Forms.Button();
            this.lMaPGH = new System.Windows.Forms.Label();
            this.lMaNCC = new System.Windows.Forms.Label();
            this.lNgayDat = new System.Windows.Forms.Label();
            this.txtMaPGH = new System.Windows.Forms.TextBox();
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.btnThem1 = new System.Windows.Forms.Button();
            this.btnCapNhat1 = new System.Windows.Forms.Button();
            this.btnXoa1 = new System.Windows.Forms.Button();
            this.btnTim1 = new System.Windows.Forms.Button();
            this.dpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lMaHang = new System.Windows.Forms.Label();
            this.lSoLuongDat = new System.Windows.Forms.Label();
            this.lSoLuongGiao = new System.Windows.Forms.Label();
            this.txtMaHang = new System.Windows.Forms.TextBox();
            this.txtSoLuongDat = new System.Windows.Forms.TextBox();
            this.txtSoLuongGiao = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lDonGia = new System.Windows.Forms.Label();
            this.btnXemGiao = new System.Windows.Forms.Button();
            this.btnXemGiaoCT = new System.Windows.Forms.Button();
            this.btnThem2 = new System.Windows.Forms.Button();
            this.btnCapNhat2 = new System.Windows.Forms.Button();
            this.btnXoa2 = new System.Windows.Forms.Button();
            this.btnTim2 = new System.Windows.Forms.Button();
            this.btnCuonLenTren = new System.Windows.Forms.Button();
            this.btnCuonDenCuoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemGiao
            // 
            this.btnThemGiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemGiao.Location = new System.Drawing.Point(0, 0);
            this.btnThemGiao.Name = "btnThemGiao";
            this.btnThemGiao.Size = new System.Drawing.Size(286, 36);
            this.btnThemGiao.TabIndex = 0;
            this.btnThemGiao.Text = "Thêm phiếu giao";
            this.btnThemGiao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemGiao.UseVisualStyleBackColor = true;
            this.btnThemGiao.Click += new System.EventHandler(this.btnThemGiao_Click);
            // 
            // btnCapNhatGiao
            // 
            this.btnCapNhatGiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatGiao.Location = new System.Drawing.Point(0, 140);
            this.btnCapNhatGiao.Name = "btnCapNhatGiao";
            this.btnCapNhatGiao.Size = new System.Drawing.Size(286, 36);
            this.btnCapNhatGiao.TabIndex = 1;
            this.btnCapNhatGiao.Text = "Cập nhật thông tin phiếu giao";
            this.btnCapNhatGiao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapNhatGiao.UseVisualStyleBackColor = true;
            this.btnCapNhatGiao.Click += new System.EventHandler(this.btnCapNhatGiao_Click);
            // 
            // btnXoaGiao
            // 
            this.btnXoaGiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaGiao.Location = new System.Drawing.Point(0, 210);
            this.btnXoaGiao.Name = "btnXoaGiao";
            this.btnXoaGiao.Size = new System.Drawing.Size(286, 36);
            this.btnXoaGiao.TabIndex = 2;
            this.btnXoaGiao.Text = "Xóa phiếu giao";
            this.btnXoaGiao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoaGiao.UseVisualStyleBackColor = true;
            this.btnXoaGiao.Click += new System.EventHandler(this.btnXoaGiao_Click);
            // 
            // btnTimGiao
            // 
            this.btnTimGiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimGiao.Location = new System.Drawing.Point(0, 70);
            this.btnTimGiao.Name = "btnTimGiao";
            this.btnTimGiao.Size = new System.Drawing.Size(286, 36);
            this.btnTimGiao.TabIndex = 3;
            this.btnTimGiao.Text = "Tìm kiếm phiếu giao";
            this.btnTimGiao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimGiao.UseVisualStyleBackColor = true;
            this.btnTimGiao.Click += new System.EventHandler(this.btnTimGiao_Click);
            // 
            // btnThemGiaoCT
            // 
            this.btnThemGiaoCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemGiaoCT.Location = new System.Drawing.Point(0, 35);
            this.btnThemGiaoCT.Name = "btnThemGiaoCT";
            this.btnThemGiaoCT.Size = new System.Drawing.Size(286, 36);
            this.btnThemGiaoCT.TabIndex = 4;
            this.btnThemGiaoCT.Text = "Thêm chi tiết";
            this.btnThemGiaoCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemGiaoCT.UseVisualStyleBackColor = true;
            this.btnThemGiaoCT.Click += new System.EventHandler(this.btnThemGiaoCT_Click);
            // 
            // btnCapNhatGiaoCT
            // 
            this.btnCapNhatGiaoCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatGiaoCT.Location = new System.Drawing.Point(0, 175);
            this.btnCapNhatGiaoCT.Name = "btnCapNhatGiaoCT";
            this.btnCapNhatGiaoCT.Size = new System.Drawing.Size(286, 36);
            this.btnCapNhatGiaoCT.TabIndex = 5;
            this.btnCapNhatGiaoCT.Text = "Cập nhật chi tiết";
            this.btnCapNhatGiaoCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapNhatGiaoCT.UseVisualStyleBackColor = true;
            this.btnCapNhatGiaoCT.Click += new System.EventHandler(this.btnCapNhatGiaoCT_Click);
            // 
            // btnXoaGiaoCT
            // 
            this.btnXoaGiaoCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaGiaoCT.Location = new System.Drawing.Point(0, 245);
            this.btnXoaGiaoCT.Name = "btnXoaGiaoCT";
            this.btnXoaGiaoCT.Size = new System.Drawing.Size(286, 36);
            this.btnXoaGiaoCT.TabIndex = 6;
            this.btnXoaGiaoCT.Text = "Xóa chi tiết";
            this.btnXoaGiaoCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoaGiaoCT.UseVisualStyleBackColor = true;
            this.btnXoaGiaoCT.Click += new System.EventHandler(this.btnXoaGiaoCT_Click);
            // 
            // btnTimGiaoCT
            // 
            this.btnTimGiaoCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimGiaoCT.Location = new System.Drawing.Point(0, 105);
            this.btnTimGiaoCT.Name = "btnTimGiaoCT";
            this.btnTimGiaoCT.Size = new System.Drawing.Size(286, 36);
            this.btnTimGiaoCT.TabIndex = 7;
            this.btnTimGiaoCT.Text = "Tìm kiếm chi tiết";
            this.btnTimGiaoCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimGiaoCT.UseVisualStyleBackColor = true;
            this.btnTimGiaoCT.Click += new System.EventHandler(this.btnTimGiaoCT_Click);
            // 
            // lMaPGH
            // 
            this.lMaPGH.AutoSize = true;
            this.lMaPGH.Location = new System.Drawing.Point(58, 331);
            this.lMaPGH.Name = "lMaPGH";
            this.lMaPGH.Size = new System.Drawing.Size(135, 25);
            this.lMaPGH.TabIndex = 8;
            this.lMaPGH.Text = "Mã phiếu giao";
            // 
            // lMaNCC
            // 
            this.lMaNCC.AutoSize = true;
            this.lMaNCC.Location = new System.Drawing.Point(34, 375);
            this.lMaNCC.Name = "lMaNCC";
            this.lMaNCC.Size = new System.Drawing.Size(163, 25);
            this.lMaNCC.TabIndex = 9;
            this.lMaNCC.Text = "Mã nhà cung cấp";
            // 
            // lNgayDat
            // 
            this.lNgayDat.AutoSize = true;
            this.lNgayDat.Location = new System.Drawing.Point(103, 421);
            this.lNgayDat.Name = "lNgayDat";
            this.lNgayDat.Size = new System.Drawing.Size(90, 25);
            this.lNgayDat.TabIndex = 10;
            this.lNgayDat.Text = "Ngày đặt";
            // 
            // txtMaPGH
            // 
            this.txtMaPGH.Location = new System.Drawing.Point(207, 328);
            this.txtMaPGH.MaxLength = 8;
            this.txtMaPGH.Name = "txtMaPGH";
            this.txtMaPGH.Size = new System.Drawing.Size(123, 30);
            this.txtMaPGH.TabIndex = 12;
            // 
            // txtMaNCC
            // 
            this.txtMaNCC.Location = new System.Drawing.Point(207, 372);
            this.txtMaNCC.MaxLength = 6;
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new System.Drawing.Size(123, 30);
            this.txtMaNCC.TabIndex = 13;
            // 
            // btnThem1
            // 
            this.btnThem1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem1.Location = new System.Drawing.Point(135, 562);
            this.btnThem1.Name = "btnThem1";
            this.btnThem1.Size = new System.Drawing.Size(112, 36);
            this.btnThem1.TabIndex = 16;
            this.btnThem1.Text = "Thêm";
            this.btnThem1.UseVisualStyleBackColor = true;
            this.btnThem1.Click += new System.EventHandler(this.btnThem1_Click);
            // 
            // btnCapNhat1
            // 
            this.btnCapNhat1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat1.Location = new System.Drawing.Point(136, 562);
            this.btnCapNhat1.Name = "btnCapNhat1";
            this.btnCapNhat1.Size = new System.Drawing.Size(112, 36);
            this.btnCapNhat1.TabIndex = 17;
            this.btnCapNhat1.Text = "Cập nhật";
            this.btnCapNhat1.UseVisualStyleBackColor = true;
            this.btnCapNhat1.Click += new System.EventHandler(this.btnCapNhat1_Click);
            // 
            // btnXoa1
            // 
            this.btnXoa1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa1.Location = new System.Drawing.Point(358, 325);
            this.btnXoa1.Name = "btnXoa1";
            this.btnXoa1.Size = new System.Drawing.Size(112, 36);
            this.btnXoa1.TabIndex = 18;
            this.btnXoa1.Text = "Xóa";
            this.btnXoa1.UseVisualStyleBackColor = true;
            this.btnXoa1.Click += new System.EventHandler(this.btnXoa1_Click);
            // 
            // btnTim1
            // 
            this.btnTim1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim1.Location = new System.Drawing.Point(358, 325);
            this.btnTim1.Name = "btnTim1";
            this.btnTim1.Size = new System.Drawing.Size(112, 36);
            this.btnTim1.TabIndex = 19;
            this.btnTim1.Text = "Tìm";
            this.btnTim1.UseVisualStyleBackColor = true;
            this.btnTim1.Click += new System.EventHandler(this.btnTim1_Click);
            // 
            // dpNgayDat
            // 
            this.dpNgayDat.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpNgayDat.Location = new System.Drawing.Point(207, 419);
            this.dpNgayDat.Name = "dpNgayDat";
            this.dpNgayDat.Size = new System.Drawing.Size(123, 30);
            this.dpNgayDat.TabIndex = 20;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(621, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView1.Size = new System.Drawing.Size(749, 629);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // lMaHang
            // 
            this.lMaHang.AutoSize = true;
            this.lMaHang.Location = new System.Drawing.Point(104, 375);
            this.lMaHang.Name = "lMaHang";
            this.lMaHang.Size = new System.Drawing.Size(89, 25);
            this.lMaHang.TabIndex = 22;
            this.lMaHang.Text = "Mã hàng";
            // 
            // lSoLuongDat
            // 
            this.lSoLuongDat.AutoSize = true;
            this.lSoLuongDat.Location = new System.Drawing.Point(71, 424);
            this.lSoLuongDat.Name = "lSoLuongDat";
            this.lSoLuongDat.Size = new System.Drawing.Size(122, 25);
            this.lSoLuongDat.TabIndex = 23;
            this.lSoLuongDat.Text = "Số lượng đặt";
            // 
            // lSoLuongGiao
            // 
            this.lSoLuongGiao.AutoSize = true;
            this.lSoLuongGiao.Location = new System.Drawing.Point(61, 470);
            this.lSoLuongGiao.Name = "lSoLuongGiao";
            this.lSoLuongGiao.Size = new System.Drawing.Size(132, 25);
            this.lSoLuongGiao.TabIndex = 24;
            this.lSoLuongGiao.Text = "Số lượng giao";
            // 
            // txtMaHang
            // 
            this.txtMaHang.Location = new System.Drawing.Point(208, 372);
            this.txtMaHang.Name = "txtMaHang";
            this.txtMaHang.Size = new System.Drawing.Size(122, 30);
            this.txtMaHang.TabIndex = 25;
            // 
            // txtSoLuongDat
            // 
            this.txtSoLuongDat.Location = new System.Drawing.Point(207, 419);
            this.txtSoLuongDat.MaxLength = 4;
            this.txtSoLuongDat.Name = "txtSoLuongDat";
            this.txtSoLuongDat.Size = new System.Drawing.Size(123, 30);
            this.txtSoLuongDat.TabIndex = 26;
            // 
            // txtSoLuongGiao
            // 
            this.txtSoLuongGiao.Location = new System.Drawing.Point(208, 467);
            this.txtSoLuongGiao.MaxLength = 4;
            this.txtSoLuongGiao.Name = "txtSoLuongGiao";
            this.txtSoLuongGiao.Size = new System.Drawing.Size(122, 30);
            this.txtSoLuongGiao.TabIndex = 27;
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(208, 516);
            this.txtDonGia.MaxLength = 7;
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(122, 30);
            this.txtDonGia.TabIndex = 28;
            // 
            // lDonGia
            // 
            this.lDonGia.AutoSize = true;
            this.lDonGia.Location = new System.Drawing.Point(114, 519);
            this.lDonGia.Name = "lDonGia";
            this.lDonGia.Size = new System.Drawing.Size(79, 25);
            this.lDonGia.TabIndex = 29;
            this.lDonGia.Text = "Đơn giá";
            // 
            // btnXemGiao
            // 
            this.btnXemGiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemGiao.Location = new System.Drawing.Point(319, 0);
            this.btnXemGiao.Name = "btnXemGiao";
            this.btnXemGiao.Size = new System.Drawing.Size(202, 36);
            this.btnXemGiao.TabIndex = 30;
            this.btnXemGiao.Text = "Xem bảng giao";
            this.btnXemGiao.UseVisualStyleBackColor = true;
            this.btnXemGiao.Click += new System.EventHandler(this.btnXemGiao_Click);
            // 
            // btnXemGiaoCT
            // 
            this.btnXemGiaoCT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemGiaoCT.Location = new System.Drawing.Point(319, 35);
            this.btnXemGiaoCT.Name = "btnXemGiaoCT";
            this.btnXemGiaoCT.Size = new System.Drawing.Size(202, 36);
            this.btnXemGiaoCT.TabIndex = 31;
            this.btnXemGiaoCT.Text = "Xem bảng giao CT";
            this.btnXemGiaoCT.UseVisualStyleBackColor = true;
            this.btnXemGiaoCT.Click += new System.EventHandler(this.btnXemGiaoCT_Click);
            // 
            // btnThem2
            // 
            this.btnThem2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem2.Location = new System.Drawing.Point(135, 562);
            this.btnThem2.Name = "btnThem2";
            this.btnThem2.Size = new System.Drawing.Size(112, 36);
            this.btnThem2.TabIndex = 32;
            this.btnThem2.Text = "Thêm";
            this.btnThem2.UseVisualStyleBackColor = true;
            this.btnThem2.Click += new System.EventHandler(this.btnThem2_Click);
            // 
            // btnCapNhat2
            // 
            this.btnCapNhat2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat2.Location = new System.Drawing.Point(135, 562);
            this.btnCapNhat2.Name = "btnCapNhat2";
            this.btnCapNhat2.Size = new System.Drawing.Size(112, 36);
            this.btnCapNhat2.TabIndex = 33;
            this.btnCapNhat2.Text = "Cập nhật";
            this.btnCapNhat2.UseVisualStyleBackColor = true;
            this.btnCapNhat2.Click += new System.EventHandler(this.btnCapNhat2_Click);
            // 
            // btnXoa2
            // 
            this.btnXoa2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa2.Location = new System.Drawing.Point(358, 325);
            this.btnXoa2.Name = "btnXoa2";
            this.btnXoa2.Size = new System.Drawing.Size(112, 36);
            this.btnXoa2.TabIndex = 34;
            this.btnXoa2.Text = "Xóa";
            this.btnXoa2.UseVisualStyleBackColor = true;
            this.btnXoa2.Click += new System.EventHandler(this.btnXoa2_Click);
            // 
            // btnTim2
            // 
            this.btnTim2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim2.Location = new System.Drawing.Point(358, 325);
            this.btnTim2.Name = "btnTim2";
            this.btnTim2.Size = new System.Drawing.Size(112, 36);
            this.btnTim2.TabIndex = 35;
            this.btnTim2.Text = "Tìm";
            this.btnTim2.UseVisualStyleBackColor = true;
            this.btnTim2.Click += new System.EventHandler(this.btnTim2_Click);
            // 
            // btnCuonLenTren
            // 
            this.btnCuonLenTren.BackgroundImage = global::WebeApp.Properties.Resources.upArrow;
            this.btnCuonLenTren.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonLenTren.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCuonLenTren.Location = new System.Drawing.Point(585, 577);
            this.btnCuonLenTren.Name = "btnCuonLenTren";
            this.btnCuonLenTren.Size = new System.Drawing.Size(30, 30);
            this.btnCuonLenTren.TabIndex = 36;
            this.btnCuonLenTren.UseVisualStyleBackColor = true;
            this.btnCuonLenTren.Click += new System.EventHandler(this.btnCuonLenTren_Click);
            // 
            // btnCuonDenCuoi
            // 
            this.btnCuonDenCuoi.BackgroundImage = global::WebeApp.Properties.Resources.downArrow;
            this.btnCuonDenCuoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonDenCuoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCuonDenCuoi.Location = new System.Drawing.Point(585, 611);
            this.btnCuonDenCuoi.Name = "btnCuonDenCuoi";
            this.btnCuonDenCuoi.Size = new System.Drawing.Size(30, 30);
            this.btnCuonDenCuoi.TabIndex = 36;
            this.btnCuonDenCuoi.UseVisualStyleBackColor = true;
            this.btnCuonDenCuoi.Click += new System.EventHandler(this.btnCuonDenCuoi_Click);
            // 
            // frmGiao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnCuonLenTren);
            this.Controls.Add(this.btnCuonDenCuoi);
            this.Controls.Add(this.btnTim2);
            this.Controls.Add(this.btnXoa2);
            this.Controls.Add(this.btnCapNhat2);
            this.Controls.Add(this.btnThem2);
            this.Controls.Add(this.btnXemGiaoCT);
            this.Controls.Add(this.btnXemGiao);
            this.Controls.Add(this.lDonGia);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.txtSoLuongGiao);
            this.Controls.Add(this.txtSoLuongDat);
            this.Controls.Add(this.txtMaHang);
            this.Controls.Add(this.lSoLuongGiao);
            this.Controls.Add(this.lSoLuongDat);
            this.Controls.Add(this.lMaHang);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnTim1);
            this.Controls.Add(this.btnXoa1);
            this.Controls.Add(this.btnCapNhat1);
            this.Controls.Add(this.btnThem1);
            this.Controls.Add(this.txtMaPGH);
            this.Controls.Add(this.lMaPGH);
            this.Controls.Add(this.btnTimGiaoCT);
            this.Controls.Add(this.btnXoaGiaoCT);
            this.Controls.Add(this.btnCapNhatGiaoCT);
            this.Controls.Add(this.btnThemGiaoCT);
            this.Controls.Add(this.btnTimGiao);
            this.Controls.Add(this.btnXoaGiao);
            this.Controls.Add(this.btnCapNhatGiao);
            this.Controls.Add(this.btnThemGiao);
            this.Controls.Add(this.dpNgayDat);
            this.Controls.Add(this.lNgayDat);
            this.Controls.Add(this.txtMaNCC);
            this.Controls.Add(this.lMaNCC);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGiao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Giao Hàng - Webe Coffee";
            this.Load += new System.EventHandler(this.frmGiao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemGiao;
        private System.Windows.Forms.Button btnCapNhatGiao;
        private System.Windows.Forms.Button btnXoaGiao;
        private System.Windows.Forms.Button btnTimGiao;
        private System.Windows.Forms.Button btnThemGiaoCT;
        private System.Windows.Forms.Button btnCapNhatGiaoCT;
        private System.Windows.Forms.Button btnXoaGiaoCT;
        private System.Windows.Forms.Button btnTimGiaoCT;
        private System.Windows.Forms.Label lMaPGH;
        private System.Windows.Forms.Label lMaNCC;
        private System.Windows.Forms.Label lNgayDat;
        private System.Windows.Forms.TextBox txtMaPGH;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Button btnThem1;
        private System.Windows.Forms.Button btnCapNhat1;
        private System.Windows.Forms.Button btnXoa1;
        private System.Windows.Forms.Button btnTim1;
        private System.Windows.Forms.DateTimePicker dpNgayDat;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lMaHang;
        private System.Windows.Forms.Label lSoLuongDat;
        private System.Windows.Forms.Label lSoLuongGiao;
        private System.Windows.Forms.TextBox txtMaHang;
        private System.Windows.Forms.TextBox txtSoLuongDat;
        private System.Windows.Forms.TextBox txtSoLuongGiao;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lDonGia;
        private System.Windows.Forms.Button btnXemGiao;
        private System.Windows.Forms.Button btnXemGiaoCT;
        private System.Windows.Forms.Button btnThem2;
        private System.Windows.Forms.Button btnCapNhat2;
        private System.Windows.Forms.Button btnXoa2;
        private System.Windows.Forms.Button btnTim2;
        private System.Windows.Forms.Button btnCuonDenCuoi;
        private System.Windows.Forms.Button btnCuonLenTren;
    }
}