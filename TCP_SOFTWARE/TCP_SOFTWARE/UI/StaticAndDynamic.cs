using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace TCP_SOFTWARE.UI
{
    public partial class StaticAndDynamic : Form
    {
        public StaticAndDynamic()
        {
            InitializeComponent();
        }
        private bool TryParseInput(string input, out double result)
        {
            return double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out result);
        }
        // Hàm cấu hình DataGridView
        private void SetupDataGridView(DataGridView dgv, int rowCount, string col1Name, string col2Name)
        {
            dgv.ColumnCount = 2;
            dgv.RowCount = rowCount;
            dgv.Columns[0].HeaderText = col1Name;
            dgv.Columns[1].HeaderText = col2Name;

            // Định dạng 3 số thập phân
            dgv.Columns[0].DefaultCellStyle.Format = "0.000";
            dgv.Columns[1].DefaultCellStyle.Format = "0.000";

            // Cấu hình số thứ tự in đậm
            dgv.RowHeadersWidth = 60;
            dgv.RowHeadersDefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
        }
        // Hàm xuất DataGridView ra file CSV (Mở bằng Excel)
        private void ExportToExcelCSV(DataGridView dgv)
        {
            if (dgv.RowCount == 0) return;

            SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV Excel File|*.csv", Title = "Save Data File" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Ghi tiêu đề cột
                    sw.WriteLine($"{dgv.Columns[0].HeaderText},{dgv.Columns[1].HeaderText}");

                    // Ghi dữ liệu
                    for (int i = 0; i < dgv.RowCount; i++)
                    {
                        // Dùng InvariantCulture để đảm bảo dấu chấm thập phân khi lưu file
                        string val1 = Convert.ToDouble(dgv.Rows[i].Cells[0].Value).ToString(CultureInfo.InvariantCulture);
                        string val2 = Convert.ToDouble(dgv.Rows[i].Cells[1].Value).ToString(CultureInfo.InvariantCulture);
                        sw.WriteLine($"{val1},{val2}");
                    }
                }
                MessageBox.Show("File exported successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Lấy và kiểm tra dữ liệu đầu vào
            if (!TryParseInput(txtX.Text, out double baseX) || !TryParseInput(txtY.Text, out double baseY) ||
                !TryParseInput(txtStaticDeltaX.Text, out double sDeltaX) || !TryParseInput(txtStaticDeltaY.Text, out double sDeltaY) ||
                !TryParseInput(txtDynamicX.Text, out double dDeltaX) || !TryParseInput(txtDynamicY.Text, out double dDeltaY))
            {
                MessageBox.Show("Please enter all values correctly!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int targetRows = 100;
            SetupDataGridView(dgvStatic, targetRows, "Static X", "Static Y");
            SetupDataGridView(dgvDynamic, targetRows, "Dynamic X", "Dynamic Y");

            Random rnd = new Random();

            for (int i = 0; i < targetRows; i++)
            {
                // 1. Gán số thứ tự hàng
                dgvStatic.Rows[i].HeaderCell.Value = (i + 1).ToString();
                dgvDynamic.Rows[i].HeaderCell.Value = (i + 1).ToString();

                // 2. Tính toán (Giá trị gốc + random trong khoảng -Delta đến +Delta)
                double staticValX = baseX + (rnd.NextDouble() * 2 * sDeltaX) - sDeltaX;
                double staticValY = baseY + (rnd.NextDouble() * 2 * sDeltaY) - sDeltaY;

                double dynamicValX = baseX + (rnd.NextDouble() * 2 * dDeltaX) - dDeltaX;
                double dynamicValY = baseY + (rnd.NextDouble() * 2 * dDeltaY) - dDeltaY;

                // 3. Gán vào bảng (làm tròn 3 số thập phân)
                dgvStatic.Rows[i].Cells[0].Value = Math.Round(staticValX, 3);
                dgvStatic.Rows[i].Cells[1].Value = Math.Round(staticValY, 3);

                dgvDynamic.Rows[i].Cells[0].Value = Math.Round(dynamicValX, 3);
                dgvDynamic.Rows[i].Cells[1].Value = Math.Round(dynamicValY, 3);
            }
        }

        private void btnExportExcelFileStatic_Click(object sender, EventArgs e)
        {
            ExportToExcelCSV(dgvStatic);
        }

        private void btnExportExcelFileDynamic_Click(object sender, EventArgs e)
        {
            ExportToExcelCSV(dgvDynamic);
        }
    }
}
