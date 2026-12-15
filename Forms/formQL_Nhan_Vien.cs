using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Quan_Ly_Bai_Do_Xe
{
    public partial class formQL_Nhan_Vien : Form
    {
        public formQL_Nhan_Vien()
        {
            InitializeComponent();
        }

        private void formQL_Nhan_Vien_Load(object sender, EventArgs e)
        {
            dgvNhanvien.CellClick += dgvNhanvien_CellClick;
            LoadDgvNhanvien();
        }

        private void dgvNhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhanvien.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            DataGridViewRow row = dgvNhanvien.Rows[e.RowIndex];
            tbHotenNV.Text = row.Cells["colHoten"].Value?.ToString() ?? string.Empty;
            tbNamsinh.Text = row.Cells["colNamsinh"].Value?.ToString() ?? string.Empty;
            tbTaikhoan.Text = row.Cells["colTaikhoan"].Value?.ToString() ?? string.Empty;
            tbMatkhau.Text = row.Cells["colMatkhau"].Value?.ToString() ?? string.Empty;

            lbxCalamviec.ClearSelected();
            string caLamViec = row.Cells["colCalamviec"].Value?.ToString() ?? string.Empty;
            string[] shifts = caLamViec.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string shift in shifts)
            {
                int index = lbxCalamviec.FindStringExact(shift.Trim());
                if (index >= 0)
                {
                    lbxCalamviec.SetSelected(index, true);
                }
            }
        }

        private string GetSelectedShifts()
        {
            List<string> selectedValues = new List<string>();
            foreach (object item in lbxCalamviec.SelectedItems)
            {
                selectedValues.Add(item.ToString());
            }
            return string.Join(", ", selectedValues);
        }

        private bool ValidateEmployeeInputs(bool requireUsername, out int namSinh)
        {
            namSinh = 0;

            if (string.IsNullOrWhiteSpace(tbHotenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbHotenNV.Focus();
                return false;
            }

            if (!int.TryParse(tbNamsinh.Text.Trim(), out namSinh) || namSinh < 1950 || namSinh > DateTime.Now.Year)
            {
                MessageBox.Show("Vui lòng nhập năm sinh hợp lệ (từ 1950 đến hiện tại)!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNamsinh.Focus();
                return false;
            }

            if (requireUsername && string.IsNullOrWhiteSpace(tbTaikhoan.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbTaikhoan.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbMatkhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbMatkhau.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            tbHotenNV.Text = string.Empty;
            tbNamsinh.Text = string.Empty;
            tbTaikhoan.Text = string.Empty;
            tbMatkhau.Text = string.Empty;
            lbxCalamviec.ClearSelected();
        }

        private void LoadDgvNhanvien()
        {
            try
            {
                dgvNhanvien.DataSource = Database.Query("SELECT Hoten, Namsinh, Calamviec, Taikhoan, Matkhau FROM NhanVien");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhân viên.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateEmployeeInputs(requireUsername: true, out int namSinh))
            {
                return;
            }

            try
            {
                const string sql = "EXEC ThemNhanVien @Hoten, @Namsinh, @Calamviec, @Taikhoan, @Matkhau";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Hoten", tbHotenNV.Text.Trim() },
                    { "@Namsinh", namSinh },
                    { "@Calamviec", GetSelectedShifts() },
                    { "@Taikhoan", tbTaikhoan.Text.Trim() },
                    { "@Matkhau", tbMatkhau.Text.Trim() }
                };

                Database.Execute(sql, dic);
                LoadDgvNhanvien();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm nhân viên (tài khoản có thể đã tồn tại).\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanvien.CurrentRow == null || dgvNhanvien.CurrentRow.Cells["colTaikhoan"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string taiKhoan = dgvNhanvien.CurrentRow.Cells["colTaikhoan"].Value.ToString();
            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa nhân viên có tài khoản '{0}'?", taiKhoan),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                const string sql = "EXEC XoaNhanVien @Taikhoan";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Taikhoan", taiKhoan }
                };

                Database.Execute(sql, dic);
                LoadDgvNhanvien();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa nhân viên.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanvien.CurrentRow == null || dgvNhanvien.CurrentRow.Cells["colTaikhoan"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateEmployeeInputs(requireUsername: false, out int namSinh))
            {
                return;
            }

            try
            {
                const string sql = "EXEC SuaNhanVien @Hoten, @Namsinh, @Calamviec, @Taikhoan, @Matkhau";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Hoten", tbHotenNV.Text.Trim() },
                    { "@Namsinh", namSinh },
                    { "@Calamviec", GetSelectedShifts() },
                    { "@Taikhoan", dgvNhanvien.CurrentRow.Cells["colTaikhoan"].Value.ToString() },
                    { "@Matkhau", tbMatkhau.Text.Trim() }
                };

                Database.Execute(sql, dic);
                LoadDgvNhanvien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật thông tin nhân viên.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
