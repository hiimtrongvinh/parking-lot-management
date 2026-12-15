using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Quan_Ly_Bai_Do_Xe
{
    public partial class formQL_Doanh_Thu : Form
    {
        public formQL_Doanh_Thu()
        {
            InitializeComponent();
        }

        private void formQL_Doanh_Thu_Load(object sender, EventArgs e)
        {
            try
            {
                const string sql = "SELECT * FROM VeXe ORDER BY Thoigiantra DESC";
                dgvVexe.DataSource = Database.Query(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu doanh thu.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvVexe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = "BaoCaoDoanhThu.xlsx";
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                Excel.Worksheet worksheet = null;

                try
                {
                    excelApp = new Excel.Application();
                    workbook = excelApp.Workbooks.Add(Type.Missing);
                    worksheet = (Excel.Worksheet)workbook.ActiveSheet;

                    for (int i = 0; i < dgvVexe.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1] = dgvVexe.Columns[i].HeaderText;
                    }

                    int rowIndex = 2;
                    for (int i = 0; i < dgvVexe.Rows.Count; i++)
                    {
                        if (dgvVexe.Rows[i].IsNewRow)
                        {
                            continue;
                        }

                        for (int j = 0; j < dgvVexe.Columns.Count; j++)
                        {
                            object cellValue = dgvVexe.Rows[i].Cells[j].Value;
                            worksheet.Cells[rowIndex, j + 1] = cellValue != null ? cellValue.ToString() : string.Empty;
                        }
                        rowIndex++;
                    }

                    workbook.SaveCopyAs(saveDialog.FileName);
                    workbook.Saved = true;
                    MessageBox.Show("Xuất báo cáo Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể xuất file Excel. Vui lòng kiểm tra máy đã cài đặt Microsoft Excel.\nChi tiết: " + ex.Message,
                        "Lỗi xuất Excel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                        Marshal.ReleaseComObject(workbook);
                    }
                    if (worksheet != null)
                    {
                        Marshal.ReleaseComObject(worksheet);
                    }
                    if (excelApp != null)
                    {
                        excelApp.Quit();
                        Marshal.ReleaseComObject(excelApp);
                    }
                }
            }
        }
    }
}
