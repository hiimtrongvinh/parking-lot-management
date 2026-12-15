namespace Quan_Ly_Bai_Do_Xe
{
    partial class formXe_Ra_Vao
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
            System.Windows.Forms.Button btnTraxe;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formXe_Ra_Vao));
            this.cbbTimkiem = new System.Windows.Forms.ComboBox();
            this.tbxTimkiem = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbVitri = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbBienso = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbLoaixe = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbMauxe = new System.Windows.Forms.TextBox();
            this.tbDongia = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tbMave = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnNhanxe = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            btnTraxe = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTraxe
            // 
            btnTraxe.BackColor = System.Drawing.Color.Red;
            btnTraxe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTraxe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnTraxe.ForeColor = System.Drawing.Color.White;
            btnTraxe.Image = ((System.Drawing.Image)(resources.GetObject("btnTraxe.Image")));
            btnTraxe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnTraxe.Location = new System.Drawing.Point(271, 184);
            btnTraxe.Margin = new System.Windows.Forms.Padding(6);
            btnTraxe.Name = "btnTraxe";
            btnTraxe.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            btnTraxe.Size = new System.Drawing.Size(127, 35);
            btnTraxe.TabIndex = 13;
            btnTraxe.Text = "Trả xe ra";
            btnTraxe.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnTraxe.UseVisualStyleBackColor = false;
            btnTraxe.Click += new System.EventHandler(this.btnTraxe_Click);
            // 
            // cbbTimkiem
            // 
            this.cbbTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbTimkiem.FormattingEnabled = true;
            this.cbbTimkiem.Items.AddRange(new object[] {
            "Tìm kiếm theo mã vé",
            "Tìm kiếm theo biển số"});
            this.cbbTimkiem.Location = new System.Drawing.Point(14, 229);
            this.cbbTimkiem.Name = "cbbTimkiem";
            this.cbbTimkiem.Size = new System.Drawing.Size(164, 30);
            this.cbbTimkiem.TabIndex = 12;
            // 
            // tbxTimkiem
            // 
            this.tbxTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxTimkiem.Location = new System.Drawing.Point(188, 231);
            this.tbxTimkiem.Name = "tbxTimkiem";
            this.tbxTimkiem.Size = new System.Drawing.Size(156, 28);
            this.tbxTimkiem.TabIndex = 11;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbVitri);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbBienso);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cbbLoaixe);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tbMauxe);
            this.groupBox1.Controls.Add(this.tbDongia);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.tbMave);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(10, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox1.Size = new System.Drawing.Size(472, 159);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin xe";
            // 
            // tbVitri
            // 
            this.tbVitri.Location = new System.Drawing.Point(319, 117);
            this.tbVitri.Margin = new System.Windows.Forms.Padding(4);
            this.tbVitri.Name = "tbVitri";
            this.tbVitri.Size = new System.Drawing.Size(122, 27);
            this.tbVitri.TabIndex = 69;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(257, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 20);
            this.label3.TabIndex = 58;
            this.label3.Text = "Vị trí";
            // 
            // tbBienso
            // 
            this.tbBienso.Location = new System.Drawing.Point(110, 29);
            this.tbBienso.Margin = new System.Windows.Forms.Padding(4);
            this.tbBienso.Name = "tbBienso";
            this.tbBienso.Size = new System.Drawing.Size(121, 27);
            this.tbBienso.TabIndex = 68;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(257, 32);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 20);
            this.label7.TabIndex = 67;
            this.label7.Text = "Mã vé";
            // 
            // cbbLoaixe
            // 
            this.cbbLoaixe.FormattingEnabled = true;
            this.cbbLoaixe.Items.AddRange(new object[] {
            "Xe ô tô",
            "Xe máy",
            "Xe đạp"});
            this.cbbLoaixe.Location = new System.Drawing.Point(110, 71);
            this.cbbLoaixe.Margin = new System.Windows.Forms.Padding(4);
            this.cbbLoaixe.Name = "cbbLoaixe";
            this.cbbLoaixe.Size = new System.Drawing.Size(121, 28);
            this.cbbLoaixe.TabIndex = 66;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 75);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 65;
            this.label5.Text = "Loại xe";
            // 
            // tbMauxe
            // 
            this.tbMauxe.Location = new System.Drawing.Point(319, 72);
            this.tbMauxe.Margin = new System.Windows.Forms.Padding(4);
            this.tbMauxe.Name = "tbMauxe";
            this.tbMauxe.Size = new System.Drawing.Size(122, 27);
            this.tbMauxe.TabIndex = 64;
            // 
            // tbDongia
            // 
            this.tbDongia.BackColor = System.Drawing.SystemColors.MenuBar;
            this.tbDongia.Enabled = false;
            this.tbDongia.Location = new System.Drawing.Point(110, 117);
            this.tbDongia.Margin = new System.Windows.Forms.Padding(4);
            this.tbDongia.Name = "tbDongia";
            this.tbDongia.Size = new System.Drawing.Size(121, 27);
            this.tbDongia.TabIndex = 39;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 120);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 38;
            this.label2.Text = "Đơn giá";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(36, 32);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 20);
            this.label6.TabIndex = 63;
            this.label6.Text = "Biển số";
            // 
            // tbMave
            // 
            this.tbMave.Location = new System.Drawing.Point(319, 29);
            this.tbMave.Margin = new System.Windows.Forms.Padding(4);
            this.tbMave.Name = "tbMave";
            this.tbMave.Size = new System.Drawing.Size(122, 27);
            this.tbMave.TabIndex = 62;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(257, 75);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 20);
            this.label8.TabIndex = 61;
            this.label8.Text = "Mẫu xe";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(14, 268);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(468, 339);
            this.tableLayoutPanel1.TabIndex = 41;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(497, 14);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(299, 285);
            this.tableLayoutPanel2.TabIndex = 42;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.Location = new System.Drawing.Point(497, 322);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(299, 285);
            this.tableLayoutPanel3.TabIndex = 43;
            // 
            // btnNhanxe
            // 
            this.btnNhanxe.BackColor = System.Drawing.Color.Green;
            this.btnNhanxe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanxe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhanxe.ForeColor = System.Drawing.Color.White;
            this.btnNhanxe.Image = ((System.Drawing.Image)(resources.GetObject("btnNhanxe.Image")));
            this.btnNhanxe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhanxe.Location = new System.Drawing.Point(104, 186);
            this.btnNhanxe.Margin = new System.Windows.Forms.Padding(5);
            this.btnNhanxe.Name = "btnNhanxe";
            this.btnNhanxe.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnNhanxe.Size = new System.Drawing.Size(156, 35);
            this.btnNhanxe.TabIndex = 16;
            this.btnNhanxe.Text = "Nhận xe vào";
            this.btnNhanxe.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNhanxe.UseVisualStyleBackColor = false;
            this.btnNhanxe.Click += new System.EventHandler(this.btnNhanxe_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnTimkiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiem.ForeColor = System.Drawing.Color.White;
            this.btnTimkiem.Image = ((System.Drawing.Image)(resources.GetObject("btnTimkiem.Image")));
            this.btnTimkiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimkiem.Location = new System.Drawing.Point(355, 225);
            this.btnTimkiem.Margin = new System.Windows.Forms.Padding(5);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTimkiem.Size = new System.Drawing.Size(127, 35);
            this.btnTimkiem.TabIndex = 15;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTimkiem.UseVisualStyleBackColor = false;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // formXe_Ra_Vao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 619);
            this.Controls.Add(this.btnNhanxe);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.btnTimkiem);
            this.Controls.Add(this.cbbTimkiem);
            this.Controls.Add(btnTraxe);
            this.Controls.Add(this.tbxTimkiem);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "formXe_Ra_Vao";
            this.Text = "Quản lý ra vào";
            this.Load += new System.EventHandler(this.formXe_Ra_Vao_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNhanxe;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.ComboBox cbbTimkiem;
        private System.Windows.Forms.TextBox tbxTimkiem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbBienso;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbDongia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbLoaixe;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbMauxe;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbMave;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox tbVitri;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
    }
}