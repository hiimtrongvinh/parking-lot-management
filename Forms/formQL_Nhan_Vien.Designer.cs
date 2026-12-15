namespace Quan_Ly_Bai_Do_Xe
{
    partial class formQL_Nhan_Vien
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
            System.Windows.Forms.Button btnSua;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formQL_Nhan_Vien));
            System.Windows.Forms.Button btnXoa;
            this.btnThem = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbHotenNV = new System.Windows.Forms.TextBox();
            this.tbNamsinh = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbxCalamviec = new System.Windows.Forms.ListBox();
            this.tbMatkhau = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbTaikhoan = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvNhanvien = new System.Windows.Forms.DataGridView();
            this.colHoten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNamsinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCalamviec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaikhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMatkhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanvien)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSua
            // 
            btnSua.BackColor = System.Drawing.SystemColors.Highlight;
            btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnSua.ForeColor = System.Drawing.Color.White;
            btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
            btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnSua.Location = new System.Drawing.Point(279, 223);
            btnSua.Margin = new System.Windows.Forms.Padding(5);
            btnSua.Name = "btnSua";
            btnSua.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            btnSua.Size = new System.Drawing.Size(236, 35);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa thông tin nhân viên";
            btnSua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            btnXoa.BackColor = System.Drawing.Color.Red;
            btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnXoa.ForeColor = System.Drawing.Color.White;
            btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
            btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnXoa.Location = new System.Drawing.Point(566, 223);
            btnXoa.Margin = new System.Windows.Forms.Padding(5);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            btnXoa.Size = new System.Drawing.Size(166, 35);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa nhân viên";
            btnXoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.Green;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Image = ((System.Drawing.Image)(resources.GetObject("btnThem.Image")));
            this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThem.Location = new System.Drawing.Point(51, 223);
            this.btnThem.Margin = new System.Windows.Forms.Padding(5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnThem.Size = new System.Drawing.Size(177, 35);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm nhân viên";
            this.btnThem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên nhân viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(73, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Năm sinh";
            // 
            // tbHotenNV
            // 
            this.tbHotenNV.Location = new System.Drawing.Point(172, 45);
            this.tbHotenNV.Name = "tbHotenNV";
            this.tbHotenNV.Size = new System.Drawing.Size(266, 27);
            this.tbHotenNV.TabIndex = 2;
            // 
            // tbNamsinh
            // 
            this.tbNamsinh.Location = new System.Drawing.Point(172, 83);
            this.tbNamsinh.Name = "tbNamsinh";
            this.tbNamsinh.Size = new System.Drawing.Size(101, 27);
            this.tbNamsinh.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(534, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Ca làm việc";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbxCalamviec);
            this.groupBox1.Controls.Add(this.tbMatkhau);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.tbTaikhoan);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbNamsinh);
            this.groupBox1.Controls.Add(this.tbHotenNV);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(8, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(798, 201);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin nhân viên";
            // 
            // lbxCalamviec
            // 
            this.lbxCalamviec.FormattingEnabled = true;
            this.lbxCalamviec.ItemHeight = 20;
            this.lbxCalamviec.Items.AddRange(new object[] {
            "Ngày thứ 2",
            "Đêm thứ 2",
            "Ngày thứ 3",
            "Đêm thứ 3",
            "Ngày thứ 4",
            "Đêm thứ 4",
            "Ngày thứ 5",
            "Đêm thứ 5",
            "Ngày thứ 6",
            "Đêm thứ 6",
            "Ngày thứ 7",
            "Đêm thứ 7",
            "Ngày chủ nhật",
            "Đêm chủ nhật"});
            this.lbxCalamviec.Location = new System.Drawing.Point(538, 62);
            this.lbxCalamviec.Name = "lbxCalamviec";
            this.lbxCalamviec.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lbxCalamviec.Size = new System.Drawing.Size(192, 124);
            this.lbxCalamviec.TabIndex = 30;
            // 
            // tbMatkhau
            // 
            this.tbMatkhau.Location = new System.Drawing.Point(172, 159);
            this.tbMatkhau.Name = "tbMatkhau";
            this.tbMatkhau.Size = new System.Drawing.Size(266, 27);
            this.tbMatkhau.TabIndex = 29;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(76, 162);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 20);
            this.label8.TabIndex = 28;
            this.label8.Text = "Mật khẩu";
            // 
            // tbTaikhoan
            // 
            this.tbTaikhoan.Location = new System.Drawing.Point(172, 121);
            this.tbTaikhoan.Name = "tbTaikhoan";
            this.tbTaikhoan.Size = new System.Drawing.Size(266, 27);
            this.tbTaikhoan.TabIndex = 27;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(73, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 20);
            this.label7.TabIndex = 26;
            this.label7.Text = "Tài khoản";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvNhanvien);
            this.groupBox2.Location = new System.Drawing.Point(8, 266);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(798, 363);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách nhân viên";
            // 
            // dgvNhanvien
            // 
            this.dgvNhanvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanvien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHoten,
            this.colNamsinh,
            this.colCalamviec,
            this.colTaikhoan,
            this.colMatkhau});
            this.dgvNhanvien.Location = new System.Drawing.Point(14, 26);
            this.dgvNhanvien.Name = "dgvNhanvien";
            this.dgvNhanvien.RowHeadersWidth = 51;
            this.dgvNhanvien.RowTemplate.Height = 24;
            this.dgvNhanvien.Size = new System.Drawing.Size(778, 331);
            this.dgvNhanvien.TabIndex = 0;
            // 
            // colHoten
            // 
            this.colHoten.DataPropertyName = "Hoten";
            this.colHoten.HeaderText = "Họ tên";
            this.colHoten.MinimumWidth = 6;
            this.colHoten.Name = "colHoten";
            this.colHoten.Width = 180;
            // 
            // colNamsinh
            // 
            this.colNamsinh.DataPropertyName = "Namsinh";
            this.colNamsinh.HeaderText = "Năm sinh";
            this.colNamsinh.MinimumWidth = 6;
            this.colNamsinh.Name = "colNamsinh";
            this.colNamsinh.Width = 108;
            // 
            // colCalamviec
            // 
            this.colCalamviec.DataPropertyName = "Calamviec";
            this.colCalamviec.HeaderText = "Ca làm việc";
            this.colCalamviec.MinimumWidth = 6;
            this.colCalamviec.Name = "colCalamviec";
            this.colCalamviec.Width = 250;
            // 
            // colTaikhoan
            // 
            this.colTaikhoan.DataPropertyName = "Taikhoan";
            this.colTaikhoan.HeaderText = "Tài khoản";
            this.colTaikhoan.MinimumWidth = 6;
            this.colTaikhoan.Name = "colTaikhoan";
            this.colTaikhoan.Width = 180;
            // 
            // colMatkhau
            // 
            this.colMatkhau.DataPropertyName = "Matkhau";
            this.colMatkhau.HeaderText = "Mật khẩu";
            this.colMatkhau.MinimumWidth = 6;
            this.colMatkhau.Name = "colMatkhau";
            this.colMatkhau.Width = 180;
            // 
            // formQL_Nhan_Vien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 619);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnSua);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnThem);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "formQL_Nhan_Vien";
            this.Text = "formQL_Nhan_Vien";
            this.Load += new System.EventHandler(this.formQL_Nhan_Vien_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanvien)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbHotenNV;
        private System.Windows.Forms.TextBox tbNamsinh;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbMatkhau;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbTaikhoan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvNhanvien;
        private System.Windows.Forms.ListBox lbxCalamviec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoten;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamsinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCalamviec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaikhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMatkhau;
    }
}