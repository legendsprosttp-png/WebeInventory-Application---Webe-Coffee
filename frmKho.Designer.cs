namespace WebeApp
{
    partial class frmKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKho));
            this.btnThemKho = new System.Windows.Forms.Button();
            this.btnCapNhatThongTin = new System.Windows.Forms.Button();
            this.btnXoaKho = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.lMaKho = new System.Windows.Forms.Label();
            this.lTenKho = new System.Windows.Forms.Label();
            this.lViTriKho = new System.Windows.Forms.Label();
            this.txtMaKho = new System.Windows.Forms.TextBox();
            this.txtTenKho = new System.Windows.Forms.TextBox();
            this.txtViTriKho = new System.Windows.Forms.TextBox();
            this.btnCuonLenTren = new System.Windows.Forms.Button();
            this.btnCuonDenCuoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemKho
            // 
            this.btnThemKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemKho.Location = new System.Drawing.Point(0, 0);
            this.btnThemKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThemKho.Name = "btnThemKho";
            this.btnThemKho.Size = new System.Drawing.Size(245, 36);
            this.btnThemKho.TabIndex = 0;
            this.btnThemKho.Text = "Thêm kho";
            this.btnThemKho.UseVisualStyleBackColor = true;
            this.btnThemKho.Click += new System.EventHandler(this.btnThemKho_Click);
            // 
            // btnCapNhatThongTin
            // 
            this.btnCapNhatThongTin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatThongTin.Location = new System.Drawing.Point(0, 34);
            this.btnCapNhatThongTin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCapNhatThongTin.Name = "btnCapNhatThongTin";
            this.btnCapNhatThongTin.Size = new System.Drawing.Size(245, 36);
            this.btnCapNhatThongTin.TabIndex = 1;
            this.btnCapNhatThongTin.Text = "Cập nhật thông tin";
            this.btnCapNhatThongTin.UseVisualStyleBackColor = true;
            this.btnCapNhatThongTin.Click += new System.EventHandler(this.btnCapNhatThongTin_Click);
            // 
            // btnXoaKho
            // 
            this.btnXoaKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaKho.Location = new System.Drawing.Point(0, 68);
            this.btnXoaKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoaKho.Name = "btnXoaKho";
            this.btnXoaKho.Size = new System.Drawing.Size(245, 36);
            this.btnXoaKho.TabIndex = 2;
            this.btnXoaKho.Text = "Xóa kho";
            this.btnXoaKho.UseVisualStyleBackColor = true;
            this.btnXoaKho.Click += new System.EventHandler(this.btnXoaKho_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(0, 102);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(245, 36);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnThem
            // 
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(258, 429);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(138, 36);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(668, 14);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(705, 628);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Location = new System.Drawing.Point(258, 429);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(138, 36);
            this.btnCapNhat.TabIndex = 6;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(427, 279);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(101, 36);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(427, 279);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(101, 36);
            this.btnTim.TabIndex = 8;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // lMaKho
            // 
            this.lMaKho.AutoSize = true;
            this.lMaKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMaKho.Location = new System.Drawing.Point(141, 285);
            this.lMaKho.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMaKho.Name = "lMaKho";
            this.lMaKho.Size = new System.Drawing.Size(77, 25);
            this.lMaKho.TabIndex = 9;
            this.lMaKho.Text = "Mã kho";
            // 
            // lTenKho
            // 
            this.lTenKho.AutoSize = true;
            this.lTenKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTenKho.Location = new System.Drawing.Point(132, 328);
            this.lTenKho.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lTenKho.Name = "lTenKho";
            this.lTenKho.Size = new System.Drawing.Size(84, 25);
            this.lTenKho.TabIndex = 10;
            this.lTenKho.Text = "Tên kho";
            // 
            // lViTriKho
            // 
            this.lViTriKho.AutoSize = true;
            this.lViTriKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lViTriKho.Location = new System.Drawing.Point(145, 378);
            this.lViTriKho.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lViTriKho.Name = "lViTriKho";
            this.lViTriKho.Size = new System.Drawing.Size(71, 25);
            this.lViTriKho.TabIndex = 11;
            this.lViTriKho.Text = "Địa chỉ";
            // 
            // txtMaKho
            // 
            this.txtMaKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaKho.Location = new System.Drawing.Point(242, 282);
            this.txtMaKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaKho.Name = "txtMaKho";
            this.txtMaKho.Size = new System.Drawing.Size(156, 30);
            this.txtMaKho.TabIndex = 12;
            // 
            // txtTenKho
            // 
            this.txtTenKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenKho.Location = new System.Drawing.Point(242, 325);
            this.txtTenKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenKho.Name = "txtTenKho";
            this.txtTenKho.Size = new System.Drawing.Size(250, 30);
            this.txtTenKho.TabIndex = 13;
            // 
            // txtViTriKho
            // 
            this.txtViTriKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtViTriKho.Location = new System.Drawing.Point(242, 375);
            this.txtViTriKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtViTriKho.Name = "txtViTriKho";
            this.txtViTriKho.Size = new System.Drawing.Size(250, 30);
            this.txtViTriKho.TabIndex = 14;
            // 
            // btnCuonLenTren
            // 
            this.btnCuonLenTren.BackgroundImage = global::WebeApp.Properties.Resources.upArrow;
            this.btnCuonLenTren.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonLenTren.Location = new System.Drawing.Point(630, 578);
            this.btnCuonLenTren.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCuonLenTren.Name = "btnCuonLenTren";
            this.btnCuonLenTren.Size = new System.Drawing.Size(30, 30);
            this.btnCuonLenTren.TabIndex = 15;
            this.btnCuonLenTren.UseVisualStyleBackColor = true;
            this.btnCuonLenTren.Click += new System.EventHandler(this.btnCuonLenTren_Click);
            // 
            // btnCuonDenCuoi
            // 
            this.btnCuonDenCuoi.BackgroundImage = global::WebeApp.Properties.Resources.downArrow;
            this.btnCuonDenCuoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonDenCuoi.Location = new System.Drawing.Point(630, 612);
            this.btnCuonDenCuoi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCuonDenCuoi.Name = "btnCuonDenCuoi";
            this.btnCuonDenCuoi.Size = new System.Drawing.Size(30, 30);
            this.btnCuonDenCuoi.TabIndex = 16;
            this.btnCuonDenCuoi.UseVisualStyleBackColor = true;
            this.btnCuonDenCuoi.Click += new System.EventHandler(this.btnCuonDenCuoi_Click);
            // 
            // frmKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnCuonDenCuoi);
            this.Controls.Add(this.btnCuonLenTren);
            this.Controls.Add(this.txtViTriKho);
            this.Controls.Add(this.txtTenKho);
            this.Controls.Add(this.txtMaKho);
            this.Controls.Add(this.lViTriKho);
            this.Controls.Add(this.lTenKho);
            this.Controls.Add(this.lMaKho);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnXoaKho);
            this.Controls.Add(this.btnCapNhatThongTin);
            this.Controls.Add(this.btnThemKho);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Thông Tin Kho - Webe Coffee";
            this.Load += new System.EventHandler(this.frmKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemKho;
        private System.Windows.Forms.Button btnCapNhatThongTin;
        private System.Windows.Forms.Button btnXoaKho;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label lMaKho;
        private System.Windows.Forms.Label lTenKho;
        private System.Windows.Forms.Label lViTriKho;
        private System.Windows.Forms.TextBox txtMaKho;
        private System.Windows.Forms.TextBox txtTenKho;
        private System.Windows.Forms.TextBox txtViTriKho;
        private System.Windows.Forms.Button btnCuonLenTren;
        private System.Windows.Forms.Button btnCuonDenCuoi;
    }
}