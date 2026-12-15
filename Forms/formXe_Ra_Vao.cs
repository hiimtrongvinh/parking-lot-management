using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Quan_Ly_Bai_Do_Xe
{
    public partial class formXe_Ra_Vao : Form
    {
        private Button selectedButton = null;

        public formXe_Ra_Vao()
        {
            InitializeComponent();
        }

        private void formXe_Ra_Vao_Load(object sender, EventArgs e)
        {
            try
            {
                const string query = "SELECT Mavitri, Trangthai FROM ViTriDo";
                DataTable viTriDoTable = Database.Query(query);
                Dictionary<string, int> viTriDo = new Dictionary<string, int>();
                foreach (DataRow row in viTriDoTable.Rows)
                {
                    viTriDo[row["Mavitri"].ToString()] = Convert.ToInt32(row["Trangthai"]);
                }

                CreateButtons(tableLayoutPanel1, 'A', viTriDo);
                CreateButtons(tableLayoutPanel2, 'B', viTriDo);
                CreateButtons(tableLayoutPanel3, 'C', viTriDo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải sơ đồ bãi đỗ xe.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CreateButtons(TableLayoutPanel panel, char prefix, Dictionary<string, int> viTriDo)
        {
            for (int i = 0; i < panel.RowCount; i++)
            {
                for (int j = 0; j < panel.ColumnCount; j++)
                {
                    Button btn = new Button();
                    string maViTri = prefix.ToString() + (i * 5 + 1 + j);
                    bool isOccupied = viTriDo.ContainsKey(maViTri) && viTriDo[maViTri] == 1;
                    btn.Text = maViTri;
                    btn.Dock = DockStyle.Fill;
                    btn.BackColor = isOccupied ? Color.Gray : Color.LightGreen;
                    btn.Tag = isOccupied;
                    btn.Click += Btn_Click;
                    panel.Controls.Add(btn, j, i);
                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null)
            {
                return;
            }

            if (clickedButton == selectedButton)
            {
                UpdateButtonState(clickedButton);
                selectedButton = null;
                tbVitri.Text = string.Empty;
                tbDongia.Text = string.Empty;
                cbbLoaixe.SelectedItem = null;
            }
            else
            {
                if (selectedButton != null)
                {
                    UpdateButtonState(selectedButton);
                }

                selectedButton = clickedButton;
                selectedButton.BackColor = Color.Yellow;
                tbVitri.Text = selectedButton.Text;

                if (selectedButton.Text.StartsWith("A"))
                {
                    cbbLoaixe.SelectedItem = "Xe ô tô";
                    tbDongia.Text = "20000";
                }
                else if (selectedButton.Text.StartsWith("B"))
                {
                    cbbLoaixe.SelectedItem = "Xe máy";
                    tbDongia.Text = "10000";
                }
                else
                {
                    cbbLoaixe.SelectedItem = "Xe đạp";
                    tbDongia.Text = "5000";
                }
            }
        }

        private void UpdateButtonState(Button button)
        {
            try
            {
                string maViTri = button.Text;
                const string query = "SELECT Trangthai FROM ViTriDo WHERE Mavitri = @Mavitri";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Mavitri", maViTri }
                };

                DataTable result = Database.Query(query, dic);
                if (result.Rows.Count > 0)
                {
                    bool isOccupied = Convert.ToInt32(result.Rows[0]["Trangthai"]) == 1;
                    button.BackColor = isOccupied ? Color.Gray : Color.LightGreen;
                    button.Tag = isOccupied;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật trạng thái vị trí.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            tbBienso.Text = string.Empty;
            tbMave.Text = string.Empty;
            tbMauxe.Text = string.Empty;
            tbDongia.Text = string.Empty;
            tbVitri.Text = string.Empty;
            cbbLoaixe.SelectedItem = null;
        }

        private void btnNhanxe_Click(object sender, EventArgs e)
        {
            if (selectedButton == null || (bool)selectedButton.Tag)
            {
                MessageBox.Show("Ô đã có xe hoặc chưa chọn ô nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tbMave.Text.Trim(), out int maVe) || maVe <= 0)
            {
                MessageBox.Show("Vui lòng nhập mã vé là số nguyên dương!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbMave.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbBienso.Text))
            {
                MessageBox.Show("Vui lòng nhập biển số xe!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbBienso.Focus();
                return;
            }

            if (cbbLoaixe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại xe!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tbDongia.Text.Trim(), out int donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string sql = "EXEC ThemXeVao @Mave, @Bienso, @Loaixe, @Mauxe, @Vitri, @Dongia";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Mave", maVe },
                    { "@Bienso", tbBienso.Text.Trim() },
                    { "@Loaixe", cbbLoaixe.SelectedItem.ToString() },
                    { "@Mauxe", tbMauxe.Text.Trim() },
                    { "@Dongia", donGia },
                    { "@Vitri", selectedButton.Text }
                };

                Database.Execute(sql, dic);

                selectedButton.BackColor = Color.Gray;
                selectedButton.Tag = true;
                selectedButton = null;
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể nhận xe vào bãi.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnTraxe_Click(object sender, EventArgs e)
        {
            if (selectedButton == null || !(bool)selectedButton.Tag)
            {
                MessageBox.Show("Ô chưa có xe để trả hoặc chưa chọn ô nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận trả xe tại vị trí {0}?", selectedButton.Text),
                "Xác nhận trả xe",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                const string sql = "EXEC TraXeRa @Vitri";
                Dictionary<string, object> dic = new Dictionary<string, object>
                {
                    { "@Vitri", selectedButton.Text }
                };

                Database.Execute(sql, dic);

                selectedButton.BackColor = Color.LightGreen;
                selectedButton.Tag = false;
                selectedButton = null;
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể trả xe.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (cbbTimkiem.SelectedItem == null || string.IsNullOrWhiteSpace(tbxTimkiem.Text))
            {
                MessageBox.Show("Chưa chọn tiêu chí tìm kiếm hoặc chưa nhập giá trị tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            Dictionary<string, object> dic = new Dictionary<string, object>();
            string criteria = cbbTimkiem.SelectedItem.ToString();
            string keyword = tbxTimkiem.Text.Trim();

            if (criteria == "Tìm kiếm theo mã vé")
            {
                if (!int.TryParse(keyword, out int maVe))
                {
                    MessageBox.Show("Mã vé phải là số nguyên!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                query = "SELECT Vitri FROM VeXe WHERE Mave = @Mave AND Thoigiantra IS NULL";
                dic.Add("@Mave", maVe);
            }
            else if (criteria == "Tìm kiếm theo biển số")
            {
                query = "SELECT Vitri FROM VeXe WHERE Bienso = @Bienso AND Thoigiantra IS NULL";
                dic.Add("@Bienso", keyword);
            }
            else
            {
                MessageBox.Show("Tiêu chí tìm kiếm không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable result = Database.Query(query, dic);
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy xe phù hợp!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string viTri = result.Rows[0]["Vitri"].ToString();
                TableLayoutPanel[] panels = { tableLayoutPanel1, tableLayoutPanel2, tableLayoutPanel3 };
                foreach (TableLayoutPanel panel in panels)
                {
                    foreach (Control control in panel.Controls)
                    {
                        if (control is Button btn && btn.Text == viTri)
                        {
                            if (selectedButton != null && selectedButton != btn)
                            {
                                UpdateButtonState(selectedButton);
                            }

                            UpdateButtonState(btn);
                            btn.BackColor = Color.Yellow;
                            selectedButton = btn;
                            tbVitri.Text = btn.Text;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tìm kiếm xe.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
