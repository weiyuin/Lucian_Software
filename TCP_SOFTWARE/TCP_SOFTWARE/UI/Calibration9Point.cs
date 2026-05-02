using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCP_SOFTWARE.UI
{
    public partial class Calibration9Point : Form, ILocalizableForm
    {
        public Calibration9Point()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Đọc và kiểm tra dữ liệu đầu vào (ép dùng chuẩn InvariantCulture)
            if (!double.TryParse(txtX.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double startX) ||
                !double.TryParse(txtY.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double startY) ||
                !double.TryParse(txtD.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double d) ||
                !double.TryParse(txtStep.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double step))
            {
                string currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                if (currentLang == "zh")
                {
                    MessageBox.Show("请输入有效的数字（使用点 '.' 作为小数点）。", "输入错误");
                }
                else if (currentLang == "vi")
                {
                    MessageBox.Show("Vui lòng nhập số hợp lệ (dùng dấu chấm '.' cho số thập phân).", "Lỗi nhập liệu");
                }
                else
                {
                    MessageBox.Show("Please enter a valid number (use '.' for decimal point).", "Input Error");
                }
                return;
            }

            string prefix = txtPrefix.Text;
            string suffix = txtSuffix.Text;
            bool isIndexStartFrom1 = chkIndexStart1.Checked;

            int[] dx = new int[9];
            int[] dy = new int[9];

            //Kiểu đi của trục
            if (radSpiral.Checked)
            {
                // Tâm - trái - lên - phải - phải - xuống - xuống - trái - trái
                dx = new int[] { 0, -1, -1, 0, 1, 1, 1, 0, -1 };
                dy = new int[] { 0, 0, 1, 1, 1, 0, -1, -1, -1 };
            }
            else if (radGIshLeft.Checked)
            {
                // Tâm - phải - xuống - trái - trái - lên - lên - phải - phải
                dx = new int[] { 0, 1, 1, 0, -1, -1, -1, 0, 1 };
                dy = new int[] { 0, 0, -1, -1, -1, 0, 1, 1, 1 };
            }
            else if (radGIshRight.Checked)
            {
                // Tâm - lên - phải - xuống - xuống - trái - trái - lên - lên
                dx = new int[] { 0, 0, 1, 1, 1, 0, -1, -1, -1 };
                dy = new int[] { 0, 1, 1, 0, -1, -1, -1, 0, 1 };
            }
            else if (radUShapeCenter.Checked)
            {
                // Tâm - xuống - trái - lên - lên - phải - phải - xuống - xuống
                dx = new int[] { 0, 0, -1, -1, -1, 0, 1, 1, 1 };
                dy = new int[] { 0, -1, -1, 0, 1, 1, 1, 0, -1 };
            }
            else
            {
                MessageBox.Show("Vui lòng chọn kiểu đi của trục.");
                return;
            }

            // Làm sạch ListBox trước khi hiển thị kết quả mới
            lstPreview.Items.Clear();

            // 3. Chọn đường dẫn lưu file, ghi dữ liệu và hiển thị lên ListBox
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text File (*.txt)|*.txt";
            sfd.FileName = "Calibration9Points_Custom.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        for (int i = 0; i < 9; i++)
                        {
                            double currentX = startX + (dx[i] * step);
                            double currentY = startY + (dy[i] * step);

                            int displayIndex = isIndexStartFrom1 ? (i + 1) : i;

                            // Tạo chuỗi định dạng
                            string line = $"{prefix},{displayIndex},{currentX.ToString(CultureInfo.InvariantCulture)},{currentY.ToString(CultureInfo.InvariantCulture)},{d.ToString(CultureInfo.InvariantCulture)},{suffix}";

                            // Ghi vào file txt
                            sw.WriteLine(line);

                            // Hiển thị lên ListBox
                            lstPreview.Items.Add(line);
                        }
                    }
                    MessageBox.Show("Lưu file tọa độ thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
                }
            }
        }

        private void Calibration9Point_Load(object sender, EventArgs e)
        {

        }
        public void UpdateLanguage(string culture)
        {
            if (culture == "vi")
            {
                // GroupBox & Labels
                groupBox1.Text = "Chế độ hướng đi của trục";
                label4.Text = "BƯỚC:"; // STEP
                label6.Text = "Định dạng: Prefix, Index, X, Y, D, Suffix";
                label8.Text = "Kết quả";
                btnGenerate.Text = "Tạo và xuất file .txt";
                chkIndexStart1.Text = "Index từ 1 đến 9 (Không tích mặc định 0-8)";

                // Radio Buttons (Các kiểu chạy của Robot)
                radGIshLeft.Text = "Mẫu chữ G từ tâm ra ngoài";
                radGIshRight.Text = "Mẫu chữ G hướng vào trong";
                radSpiral.Text = "Mẫu xoắn ốc từ tâm ra ngoài";
                radUShapeCenter.Text = "Mẫu chữ U hướng vào trong";
            }
            else if (culture == "zh")
            {
                // GroupBox & Labels
                groupBox1.Text = "轴运行模式"; // Chế độ hướng đi
                label4.Text = "步长:"; // STEP
                label6.Text = "格式: Prefix, 索引, X, Y, D, Suffix";
                label8.Text = "结果";
                btnGenerate.Text = "生成和导出.txt文件"; // TẠO (Generate)
                chkIndexStart1.Text = "索引从 1 到 9 (默认 0-8)";

                // Radio Buttons
                radGIshLeft.Text = "向外 G 形路径";
                radGIshRight.Text = "向内 G 形路径";
                radSpiral.Text = "向外螺旋路径";
                radUShapeCenter.Text = "向内 U 形路径";
            }
            else if (culture == "en")
            {
                groupBox1.Text = "Axis Direction Mode";
                label4.Text = "STEP:";
                label6.Text = "Format: Prefix, Index, X, Y, D, Suffix";
                label8.Text = "Result";
                btnGenerate.Text = "GENERATE AND EXPORT .TXT";
                chkIndexStart1.Text = "Index 1-9 (Default 0-8)";

                radGIshLeft.Text = "Center-Outward G-Pattern";
                radGIshRight.Text = "Inward G-Pattern";
                radSpiral.Text = "Center-Outward Spiral Pattern";
                radUShapeCenter.Text = "Inward U-Pattern";
            }
        }
    }
}
