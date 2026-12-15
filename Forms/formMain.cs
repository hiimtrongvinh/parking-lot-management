using System;
using System.Drawing;
using System.Windows.Forms;

namespace Quan_Ly_Bai_Do_Xe
{
    public partial class formMain : Form
    {
        private Form activeChildForm;

        public formMain()
        {
            InitializeComponent();
        }

        public void openChildForm(Form childForm)
        {
            if (activeChildForm != null)
            {
                pnlMain.Controls.Remove(activeChildForm);
                activeChildForm.Close();
                activeChildForm.Dispose();
                activeChildForm = null;
            }

            activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(childForm);
            pnlMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightNavButton(Button selectedButton)
        {
            Button[] navButtons = { btnBaidoxe, btnXeRaVao, btnQLNhanVien, btnQLDoanhThu };
            foreach (Button btn in navButtons)
            {
                btn.BackColor = (btn == selectedButton) ? Color.Firebrick : Color.DarkSlateGray;
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
        }

        private void panel9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel11_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel10_Click(object sender, EventArgs e)
        {
            this.WindowState = (this.WindowState == FormWindowState.Maximized)
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnBaidoxe_Click(object sender, EventArgs e)
        {
            HighlightNavButton(btnBaidoxe);
            openChildForm(new formBDX());
        }

        private void btnXeRaVao_Click(object sender, EventArgs e)
        {
            HighlightNavButton(btnXeRaVao);
            openChildForm(new formXe_Ra_Vao());
        }

        private void btnQLNhanVien_Click(object sender, EventArgs e)
        {
            HighlightNavButton(btnQLNhanVien);
            openChildForm(new formQL_Nhan_Vien());
        }

        private void btnQLDoanhThu_Click(object sender, EventArgs e)
        {
            HighlightNavButton(btnQLDoanhThu);
            openChildForm(new formQL_Doanh_Thu());
        }
    }
}
