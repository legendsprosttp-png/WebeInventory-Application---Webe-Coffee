namespace WebeApp
{
    partial class frmNhaCungCap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhaCungCap));
            this.themNCCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.capNhatNCCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xoaNCCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timKiemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lMaNCC = new System.Windows.Forms.Label();
            this.lTenNCC = new System.Windows.Forms.Label();
            this.lDiaChi = new System.Windows.Forms.Label();
            this.lSoDT = new System.Windows.Forms.Label();
            this.lNganHang = new System.Windows.Forms.Label();
            this.lSoTK = new System.Windows.Forms.Label();
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.txtTenNCC = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtSoDT = new System.Windows.Forms.TextBox();
            this.txtNganHang = new System.Windows.Forms.TextBox();
            this.txtSoTK = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // themNCCToolStripMenuItem
            // 
            this.themNCCToolStripMenuItem.Name = "themNCCToolStripMenuItem";
            this.themNCCToolStripMenuItem.Size = new System.Drawing.Size(223, 29);
            this.themNCCToolStripMenuItem.Text = "Thêm nhà cung cấp mới";
            this.themNCCToolStripMenuItem.Click += new System.EventHandler(this.themNCCToolStripMenuItem_Click);
            // 
            // capNhatNCCToolStripMenuItem
            // 
            this.capNhatNCCToolStripMenuItem.Name = "capNhatNCCToolStripMenuItem";
            this.capNhatNCCToolStripMenuItem.Size = new System.Drawing.Size(223, 29);
            this.capNhatNCCToolStripMenuItem.Text = "Cập nhật thông tin";
            this.capNhatNCCToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.capNhatNCCToolStripMenuItem.Click += new System.EventHandler(this.capNhatNCCToolStripMenuItem_Click);
            // 
            // xoaNCCToolStripMenuItem
            // 
            this.xoaNCCToolStripMenuItem.Name = "xoaNCCToolStripMenuItem";
            this.xoaNCCToolStripMenuItem.Size = new System.Drawing.Size(223, 29);
            this.xoaNCCToolStripMenuItem.Text = "Xóa nhà cung cấp";
            this.xoaNCCToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.xoaNCCToolStripMenuItem.Click += new System.EventHandler(this.xoaNCCToolStripMenuItem_Click);
            // 
            // timKiemToolStripMenuItem
            // 
            this.timKiemToolStripMenuItem.Name = "timKiemToolStripMenuItem";
            this.timKiemToolStripMenuItem.Size = new System.Drawing.Size(223, 29);
            this.timKiemToolStripMenuItem.Text = "Tìm kiếm";
            this.timKiemToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.timKiemToolStripMenuItem.Click += new System.EventHandler(this.timKiemToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.themNCCToolStripMenuItem,
            this.capNhatNCCToolStripMenuItem,
            this.xoaNCCToolStripMenuItem,
            this.timKiemToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(248, 653);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(265, 308);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1104, 331);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // lMaNCC
            // 
            this.lMaNCC.AutoSize = true;
            this.lMaNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMaNCC.Location = new System.Drawing.Point(408, 38);
            this.lMaNCC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMaNCC.Name = "lMaNCC";
            this.lMaNCC.Size = new System.Drawing.Size(163, 25);
            this.lMaNCC.TabIndex = 2;
            this.lMaNCC.Text = "Mã nhà cung cấp";
            // 
            // lTenNCC
            // 
            this.lTenNCC.AutoSize = true;
            this.lTenNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTenNCC.Location = new System.Drawing.Point(401, 83);
            this.lTenNCC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lTenNCC.Name = "lTenNCC";
            this.lTenNCC.Size = new System.Drawing.Size(170, 25);
            this.lTenNCC.TabIndex = 3;
            this.lTenNCC.Text = "Tên nhà cung cấp";
            // 
            // lDiaChi
            // 
            this.lDiaChi.AutoSize = true;
            this.lDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lDiaChi.Location = new System.Drawing.Point(500, 128);
            this.lDiaChi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lDiaChi.Name = "lDiaChi";
            this.lDiaChi.Size = new System.Drawing.Size(71, 25);
            this.lDiaChi.TabIndex = 4;
            this.lDiaChi.Text = "Địa chỉ";
            // 
            // lSoDT
            // 
            this.lSoDT.AutoSize = true;
            this.lSoDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lSoDT.Location = new System.Drawing.Point(448, 172);
            this.lSoDT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lSoDT.Name = "lSoDT";
            this.lSoDT.Size = new System.Drawing.Size(126, 25);
            this.lSoDT.TabIndex = 5;
            this.lSoDT.Text = "Số điện thoại";
            // 
            // lNganHang
            // 
            this.lNganHang.AutoSize = true;
            this.lNganHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lNganHang.Location = new System.Drawing.Point(463, 214);
            this.lNganHang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lNganHang.Name = "lNganHang";
            this.lNganHang.Size = new System.Drawing.Size(108, 25);
            this.lNganHang.TabIndex = 6;
            this.lNganHang.Text = "Ngân hàng";
            // 
            // lSoTK
            // 
            this.lSoTK.AutoSize = true;
            this.lSoTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lSoTK.Location = new System.Drawing.Point(453, 258);
            this.lSoTK.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lSoTK.Name = "lSoTK";
            this.lSoTK.Size = new System.Drawing.Size(121, 25);
            this.lSoTK.TabIndex = 7;
            this.lSoTK.Text = "Số tài khoản";
            // 
            // txtMaNCC
            // 
            this.txtMaNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNCC.Location = new System.Drawing.Point(582, 35);
            this.txtMaNCC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaNCC.MaxLength = 6;
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new System.Drawing.Size(148, 30);
            this.txtMaNCC.TabIndex = 8;
            // 
            // txtTenNCC
            // 
            this.txtTenNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNCC.Location = new System.Drawing.Point(582, 80);
            this.txtTenNCC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenNCC.MaxLength = 200;
            this.txtTenNCC.Name = "txtTenNCC";
            this.txtTenNCC.Size = new System.Drawing.Size(350, 30);
            this.txtTenNCC.TabIndex = 9;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiaChi.Location = new System.Drawing.Point(582, 125);
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(350, 30);
            this.txtDiaChi.TabIndex = 10;
            // 
            // txtSoDT
            // 
            this.txtSoDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoDT.Location = new System.Drawing.Point(582, 169);
            this.txtSoDT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoDT.MaxLength = 10;
            this.txtSoDT.Name = "txtSoDT";
            this.txtSoDT.Size = new System.Drawing.Size(350, 30);
            this.txtSoDT.TabIndex = 11;
            // 
            // txtNganHang
            // 
            this.txtNganHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNganHang.Location = new System.Drawing.Point(582, 211);
            this.txtNganHang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNganHang.MaxLength = 200;
            this.txtNganHang.Name = "txtNganHang";
            this.txtNganHang.Size = new System.Drawing.Size(350, 30);
            this.txtNganHang.TabIndex = 12;
            // 
            // txtSoTK
            // 
            this.txtSoTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoTK.Location = new System.Drawing.Point(582, 255);
            this.txtSoTK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoTK.MaxLength = 15;
            this.txtSoTK.Name = "txtSoTK";
            this.txtSoTK.Size = new System.Drawing.Size(350, 30);
            this.txtSoTK.TabIndex = 13;
            // 
            // btnThem
            // 
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(1005, 125);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(195, 56);
            this.btnThem.TabIndex = 14;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Location = new System.Drawing.Point(1005, 125);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(195, 56);
            this.btnCapNhat.TabIndex = 15;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(1005, 125);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(195, 56);
            this.btnXoa.TabIndex = 16;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(1005, 125);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(195, 56);
            this.btnTim.TabIndex = 17;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // frmNhaCungCap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtSoTK);
            this.Controls.Add(this.txtNganHang);
            this.Controls.Add(this.txtSoDT);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.txtTenNCC);
            this.Controls.Add(this.txtMaNCC);
            this.Controls.Add(this.lSoTK);
            this.Controls.Add(this.lNganHang);
            this.Controls.Add(this.lSoDT);
            this.Controls.Add(this.lDiaChi);
            this.Controls.Add(this.lTenNCC);
            this.Controls.Add(this.lMaNCC);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNhaCungCap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Nhà Cung Cấp - Webe Coffee";
            this.Load += new System.EventHandler(this.frmNhaCungCap_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem themNCCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem capNhatNCCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xoaNCCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem timKiemToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lMaNCC;
        private System.Windows.Forms.Label lTenNCC;
        private System.Windows.Forms.Label lDiaChi;
        private System.Windows.Forms.Label lSoDT;
        private System.Windows.Forms.Label lNganHang;
        private System.Windows.Forms.Label lSoTK;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.TextBox txtTenNCC;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtSoDT;
        private System.Windows.Forms.TextBox txtNganHang;
        private System.Windows.Forms.TextBox txtSoTK;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTim;
    }
}