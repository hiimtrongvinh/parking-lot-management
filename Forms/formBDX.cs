using System;
using System.Windows.Forms;

namespace Quan_Ly_Bai_Do_Xe
{
    public partial class formBDX : Form
    {
        public formBDX()
        {
            InitializeComponent();
        }

        private void formBDX_Load(object sender, EventArgs e)
        {
            try
            {
                const string sql =
                    "SELECT Mave, Bienso, Loaixe, Mauxe, Vitri, Dongia, Thoigiannhan " +
                    "FROM VeXe WHERE Thoigiantra IS NULL ORDER BY Thoigiannhan DESC";
                dgvXetrongbai.DataSource = Database.Query(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách xe trong bãi.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
