namespace Quan_Ly_Bai_Do_Xe
{
    partial class formQL_Doanh_Thu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formQL_Doanh_Thu));
            this.btnXuat = new System.Windows.Forms.Button();
            this.dgvVexe = new System.Windows.Forms.DataGridView();
            this.colMave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBienso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaixe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMauxe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVitri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDongia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoigiannhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoigiatra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVexe)).BeginInit();
            this.SuspendLayout();
            // 
            // btnXuat
            // 
            this.btnXuat.BackColor = System.Drawing.Color.DarkCyan;
            this.btnXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuat.ForeColor = System.Drawing.Color.Transparent;
            this.btnXuat.Image = ((System.Drawing.Image)(resources.GetObject("btnXuat.Image")));
            this.btnXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXuat.Location = new System.Drawing.Point(659, 14);
            this.btnXuat.Margin = new System.Windows.Forms.Padding(5);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnXuat.Size = new System.Drawing.Size(148, 36);
            this.btnXuat.TabIndex = 24;
            this.btnXuat.Text = "Xuất Excel";
            this.btnXuat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnXuat.UseVisualStyleBackColor = false;
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // dgvVexe
            // 
            this.dgvVexe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVexe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMave,
            this.colBienso,
            this.colLoaixe,
            this.colMauxe,
            this.colVitri,
            this.colDongia,
            this.colThoigiannhan,
            this.colThoigiatra,
            this.colGiave});
            this.dgvVexe.Location = new System.Drawing.Point(12, 58);
            this.dgvVexe.Name = "dgvVexe";
            this.dgvVexe.RowHeadersWidth = 51;
            this.dgvVexe.RowTemplate.Height = 24;
            this.dgvVexe.Size = new System.Drawing.Size(795, 565);
            this.dgvVexe.TabIndex = 25;
            // 
            // colMave
            // 
            this.colMave.DataPropertyName = "Mave";
            this.colMave.HeaderText = "Mã vé";
            this.colMave.MinimumWidth = 6;
            this.colMave.Name = "colMave";
            this.colMave.Width = 90;
            // 
            // colBienso
            // 
            this.colBienso.DataPropertyName = "Bienso";
            this.colBienso.HeaderText = "Biến số";
            this.colBienso.MinimumWidth = 6;
            this.colBienso.Name = "colBienso";
            this.colBienso.Width = 125;
            // 
            // colLoaixe
            // 
            this.colLoaixe.DataPropertyName = "Loaixe";
            this.colLoaixe.HeaderText = "Loại xe";
            this.colLoaixe.MinimumWidth = 6;
            this.colLoaixe.Name = "colLoaixe";
            this.colLoaixe.Width = 125;
            // 
            // colMauxe
            // 
            this.colMauxe.DataPropertyName = "Mauxe";
            this.colMauxe.HeaderText = "Mẫu xe";
            this.colMauxe.MinimumWidth = 6;
            this.colMauxe.Name = "colMauxe";
            this.colMauxe.Width = 125;
            // 
            // colVitri
            // 
            this.colVitri.DataPropertyName = "Vitri";
            this.colVitri.HeaderText = "Vị trí";
            this.colVitri.MinimumWidth = 6;
            this.colVitri.Name = "colVitri";
            this.colVitri.Width = 80;
            // 
            // colDongia
            // 
            this.colDongia.DataPropertyName = "Dongia";
            this.colDongia.HeaderText = "Đơn giá";
            this.colDongia.MinimumWidth = 6;
            this.colDongia.Name = "colDongia";
            this.colDongia.Width = 120;
            // 
            // colThoigiannhan
            // 
            this.colThoigiannhan.DataPropertyName = "Thoigiannhan";
            this.colThoigiannhan.HeaderText = "Thời gian nhận";
            this.colThoigiannhan.MinimumWidth = 6;
            this.colThoigiannhan.Name = "colThoigiannhan";
            this.colThoigiannhan.Width = 150;
            // 
            // colThoigiatra
            // 
            this.colThoigiatra.DataPropertyName = "Thoigiantra";
            this.colThoigiatra.HeaderText = "Thời gian trả";
            this.colThoigiatra.MinimumWidth = 6;
            this.colThoigiatra.Name = "colThoigiatra";
            this.colThoigiatra.Width = 150;
            // 
            // colGiave
            // 
            this.colGiave.DataPropertyName = "Giave";
            this.colGiave.HeaderText = "Giá vé";
            this.colGiave.MinimumWidth = 6;
            this.colGiave.Name = "colGiave";
            this.colGiave.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 25);
            this.label1.TabIndex = 26;
            this.label1.Text = "LỊCH SỬ VÉ XE";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // formQL_Doanh_Thu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 619);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvVexe);
            this.Controls.Add(this.btnXuat);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "formQL_Doanh_Thu";
            this.Text = "formQL_Doanh_Thu";
            this.Load += new System.EventHandler(this.formQL_Doanh_Thu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVexe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.DataGridView dgvVexe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBienso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaixe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMauxe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVitri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDongia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoigiannhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoigiatra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiave;
    }
}