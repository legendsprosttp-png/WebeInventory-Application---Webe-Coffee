namespace WebeApp
{
    partial class frmTonKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTonKho));
            this.btnXemTonKho = new System.Windows.Forms.Button();
            this.btnTimTheoLo = new System.Windows.Forms.Button();
            this.btnTimTheoKho = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lMaLo = new System.Windows.Forms.Label();
            this.lMaKho = new System.Windows.Forms.Label();
            this.txtMaLo = new System.Windows.Forms.TextBox();
            this.txtMaKho = new System.Windows.Forms.TextBox();
            this.btnTim1 = new System.Windows.Forms.Button();
            this.btnTim2 = new System.Windows.Forms.Button();
            this.btnCuonLenTren = new System.Windows.Forms.Button();
            this.btnCuonDenCuoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnXemTonKho
            // 
            this.btnXemTonKho.Location = new System.Drawing.Point(0, 0);
            this.btnXemTonKho.Name = "btnXemTonKho";
            this.btnXemTonKho.Size = new System.Drawing.Size(286, 36);
            this.btnXemTonKho.TabIndex = 0;
            this.btnXemTonKho.Text = "Xem số lượng tồn kho";
            this.btnXemTonKho.UseVisualStyleBackColor = true;
            this.btnXemTonKho.Click += new System.EventHandler(this.btnXemTonKho_Click);
            // 
            // btnTimTheoLo
            // 
            this.btnTimTheoLo.Location = new System.Drawing.Point(0, 35);
            this.btnTimTheoLo.Name = "btnTimTheoLo";
            this.btnTimTheoLo.Size = new System.Drawing.Size(286, 36);
            this.btnTimTheoLo.TabIndex = 1;
            this.btnTimTheoLo.Text = "Tìm theo lô";
            this.btnTimTheoLo.UseVisualStyleBackColor = true;
            this.btnTimTheoLo.Click += new System.EventHandler(this.btnTimTheoLo_Click);
            // 
            // btnTimTheoKho
            // 
            this.btnTimTheoKho.Location = new System.Drawing.Point(0, 70);
            this.btnTimTheoKho.Name = "btnTimTheoKho";
            this.btnTimTheoKho.Size = new System.Drawing.Size(286, 36);
            this.btnTimTheoKho.TabIndex = 2;
            this.btnTimTheoKho.Text = "Tìm theo kho";
            this.btnTimTheoKho.UseVisualStyleBackColor = true;
            this.btnTimTheoKho.Click += new System.EventHandler(this.btnTimTheoKho_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(707, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView1.Size = new System.Drawing.Size(663, 629);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // lMaLo
            // 
            this.lMaLo.AutoSize = true;
            this.lMaLo.Location = new System.Drawing.Point(110, 316);
            this.lMaLo.Name = "lMaLo";
            this.lMaLo.Size = new System.Drawing.Size(60, 25);
            this.lMaLo.TabIndex = 4;
            this.lMaLo.Text = "Mã lô";
            // 
            // lMaKho
            // 
            this.lMaKho.AutoSize = true;
            this.lMaKho.Location = new System.Drawing.Point(93, 316);
            this.lMaKho.Name = "lMaKho";
            this.lMaKho.Size = new System.Drawing.Size(77, 25);
            this.lMaKho.TabIndex = 5;
            this.lMaKho.Text = "Mã kho";
            // 
            // txtMaLo
            // 
            this.txtMaLo.Location = new System.Drawing.Point(191, 313);
            this.txtMaLo.MaxLength = 8;
            this.txtMaLo.Name = "txtMaLo";
            this.txtMaLo.Size = new System.Drawing.Size(113, 30);
            this.txtMaLo.TabIndex = 6;
            // 
            // txtMaKho
            // 
            this.txtMaKho.Location = new System.Drawing.Point(191, 313);
            this.txtMaKho.MaxLength = 4;
            this.txtMaKho.Name = "txtMaKho";
            this.txtMaKho.Size = new System.Drawing.Size(113, 30);
            this.txtMaKho.TabIndex = 7;
            // 
            // btnTim1
            // 
            this.btnTim1.Location = new System.Drawing.Point(122, 363);
            this.btnTim1.Name = "btnTim1";
            this.btnTim1.Size = new System.Drawing.Size(112, 36);
            this.btnTim1.TabIndex = 8;
            this.btnTim1.Text = "Tìm";
            this.btnTim1.UseVisualStyleBackColor = true;
            this.btnTim1.Click += new System.EventHandler(this.btnTim1_Click);
            // 
            // btnTim2
            // 
            this.btnTim2.Location = new System.Drawing.Point(122, 363);
            this.btnTim2.Name = "btnTim2";
            this.btnTim2.Size = new System.Drawing.Size(112, 36);
            this.btnTim2.TabIndex = 9;
            this.btnTim2.Text = "Tìm";
            this.btnTim2.UseVisualStyleBackColor = true;
            this.btnTim2.Click += new System.EventHandler(this.btnTim2_Click);
            // 
            // btnCuonLenTren
            // 
            this.btnCuonLenTren.BackgroundImage = global::WebeApp.Properties.Resources.upArrow;
            this.btnCuonLenTren.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonLenTren.Location = new System.Drawing.Point(671, 577);
            this.btnCuonLenTren.Name = "btnCuonLenTren";
            this.btnCuonLenTren.Size = new System.Drawing.Size(30, 30);
            this.btnCuonLenTren.TabIndex = 10;
            this.btnCuonLenTren.UseVisualStyleBackColor = true;
            this.btnCuonLenTren.Click += new System.EventHandler(this.btnCuonLenTren_Click);
            // 
            // btnCuonDenCuoi
            // 
            this.btnCuonDenCuoi.BackgroundImage = global::WebeApp.Properties.Resources.downArrow;
            this.btnCuonDenCuoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCuonDenCuoi.Location = new System.Drawing.Point(671, 611);
            this.btnCuonDenCuoi.Name = "btnCuonDenCuoi";
            this.btnCuonDenCuoi.Size = new System.Drawing.Size(30, 30);
            this.btnCuonDenCuoi.TabIndex = 11;
            this.btnCuonDenCuoi.UseVisualStyleBackColor = true;
            this.btnCuonDenCuoi.Click += new System.EventHandler(this.btnCuonDenCuoi_Click);
            // 
            // frmTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.btnCuonDenCuoi);
            this.Controls.Add(this.btnCuonLenTren);
            this.Controls.Add(this.btnTim2);
            this.Controls.Add(this.btnTim1);
            this.Controls.Add(this.txtMaKho);
            this.Controls.Add(this.txtMaLo);
            this.Controls.Add(this.lMaKho);
            this.Controls.Add(this.lMaLo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnTimTheoKho);
            this.Controls.Add(this.btnTimTheoLo);
            this.Controls.Add(this.btnXemTonKho);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Tồn Kho - Webe Coffee";
            this.Load += new System.EventHandler(this.frmTonKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnXemTonKho;
        private System.Windows.Forms.Button btnTimTheoLo;
        private System.Windows.Forms.Button btnTimTheoKho;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lMaLo;
        private System.Windows.Forms.Label lMaKho;
        private System.Windows.Forms.TextBox txtMaLo;
        private System.Windows.Forms.TextBox txtMaKho;
        private System.Windows.Forms.Button btnTim1;
        private System.Windows.Forms.Button btnTim2;
        private System.Windows.Forms.Button btnCuonLenTren;
        private System.Windows.Forms.Button btnCuonDenCuoi;
    }
}