namespace Quan_Ly_Bai_Do_Xe
{
    partial class formBDX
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
            this.dgvXetrongbai = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.colMave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBienso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaixe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMauxe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVitrido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDongia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoigianvao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXetrongbai)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvXetrongbai
            // 
            this.dgvXetrongbai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvXetrongbai.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMave,
            this.colBienso,
            this.colLoaixe,
            this.colMauxe,
            this.colVitrido,
            this.colDongia,
            this.colThoigianvao});
            this.dgvXetrongbai.Location = new System.Drawing.Point(23, 45);
            this.dgvXetrongbai.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvXetrongbai.Name = "dgvXetrongbai";
            this.dgvXetrongbai.RowHeadersWidth = 51;
            this.dgvXetrongbai.RowTemplate.Height = 24;
            this.dgvXetrongbai.Size = new System.Drawing.Size(772, 562);
            this.dgvXetrongbai.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(394, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "DANH SÁCH XE TRONG BÃI HIỆN TẠI";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // colMave
            // 
            this.colMave.DataPropertyName = "Mave";
            this.colMave.HeaderText = "Mã vé";
            this.colMave.MinimumWidth = 6;
            this.colMave.Name = "colMave";
            this.colMave.Width = 125;
            // 
            // colBienso
            // 
            this.colBienso.DataPropertyName = "Bienso";
            this.colBienso.HeaderText = "Biển số";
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
            // colVitrido
            // 
            this.colVitrido.DataPropertyName = "Vitri";
            this.colVitrido.HeaderText = "Vị trí đỗ";
            this.colVitrido.MinimumWidth = 6;
            this.colVitrido.Name = "colVitrido";
            this.colVitrido.Width = 125;
            // 
            // colDongia
            // 
            this.colDongia.DataPropertyName = "Dongia";
            this.colDongia.HeaderText = "Đơn giá";
            this.colDongia.MinimumWidth = 6;
            this.colDongia.Name = "colDongia";
            this.colDongia.Width = 125;
            // 
            // colThoigianvao
            // 
            this.colThoigianvao.DataPropertyName = "Thoigiannhan";
            this.colThoigianvao.HeaderText = "Thời gian vào";
            this.colThoigianvao.MinimumWidth = 6;
            this.colThoigianvao.Name = "colThoigianvao";
            this.colThoigianvao.Width = 125;
            // 
            // formBDX
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 619);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvXetrongbai);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "formBDX";
            this.Text = "Quản lý bãi đỗ xe";
            this.Load += new System.EventHandler(this.formBDX_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvXetrongbai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvXetrongbai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBienso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaixe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMauxe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVitrido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDongia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoigianvao;
    }
}