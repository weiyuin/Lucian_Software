using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace TCP_SOFTWARE.UI
{
    public partial class GRR : Form
    {
        public GRR()
        {
            InitializeComponent();
        }

        private void dgvInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                string copiedData = Clipboard.GetText();
                string[] lines = copiedData.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                dgvInput.RowCount = lines.Length;

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] cells = lines[i].Split('\t');
                    if (dgvInput.ColumnCount < cells.Length) dgvInput.ColumnCount = cells.Length;

                    for (int j = 0; j < cells.Length; j++)
                    {
                        dgvInput.Rows[i].Cells[j].Value = cells[j];
                    }
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra và chuẩn hóa Delta
            string inputDelta = txtDelta.Text.Replace(',', '.');
            if (!double.TryParse(inputDelta, NumberStyles.Any, CultureInfo.InvariantCulture, out double delta) || delta < 0)
            {
                MessageBox.Show("Vui lòng nhập giá trị Delta là một số hợp lệ (>= 0)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra dữ liệu bảng mẫu
            if (dgvInput.RowCount == 0)
            {
                MessageBox.Show("Vui lòng dán dữ liệu vào bảng mẫu trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Random rnd = new Random();
            dgvOutput.RowCount = dgvInput.RowCount;
            dgvOutput.ColumnCount = dgvInput.ColumnCount;

            // 3. Định dạng hiển thị số thực lùi 3 chữ số thập phân
            for (int col = 0; col < dgvOutput.ColumnCount; col++)
            {
                dgvOutput.Columns[col].DefaultCellStyle.Format = "0.000";
            }

            // 4. Cài đặt số thứ tự hàng in đậm
            dgvOutput.RowHeadersWidth = 50;
            dgvOutput.RowHeadersDefaultCellStyle.Font = new Font(dgvOutput.Font, FontStyle.Bold);

            // 5. Xử lý tính toán và xuất dữ liệu
            for (int i = 0; i < dgvInput.RowCount; i++)
            {
                dgvOutput.Rows[i].HeaderCell.Value = (i + 1).ToString();

                for (int j = 0; j < dgvInput.ColumnCount; j++)
                {
                    // Lấy giá trị ô, đổi phẩy thành chấm để parse chuẩn quốc tế
                    string cellString = dgvInput.Rows[i].Cells[j].Value?.ToString().Replace(',', '.');

                    if (!string.IsNullOrEmpty(cellString) && double.TryParse(cellString, NumberStyles.Any, CultureInfo.InvariantCulture, out double originalValue))
                    {
                        double offset = (rnd.NextDouble() * 2 * delta) - delta;

                        // Lưu dưới dạng double, làm tròn 3 chữ số
                        dgvOutput.Rows[i].Cells[j].Value = Math.Round(originalValue + offset, 3);
                    }
                    else
                    {
                        // Nếu là chữ hoặc chuỗi không phải số thì giữ nguyên
                        dgvOutput.Rows[i].Cells[j].Value = dgvInput.Rows[i].Cells[j].Value;
                    }
                }
            }
        }

        private void dgvInput_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Tạo số thứ tự (bắt đầu từ 1)
            string rowNumber = (e.RowIndex + 1).ToString();

            // Căn giữa chữ số
            StringFormat format = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            // Khung vẽ chữ vừa với kích thước của Row Header
            Rectangle bounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, dgvInput.RowHeadersWidth, e.RowBounds.Height);

            // Vẽ số thứ tự
            e.Graphics.DrawString(rowNumber, new Font(dgvInput.Font, FontStyle.Bold), SystemBrushes.ControlText, bounds, format);
        }
    }
}
