using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TCP_SOFTWARE; // <-- allow referencing MainForm in TCP_SOFTWARE

namespace TCP_SOFTWARE.UI
{
    public partial class frmMDI : Form
    {
        public frmMDI()
        {
            InitializeComponent();
        }
        private Form currentFormCon;
        // Biến lưu ngôn ngữ hiện tại (mặc định là tiếng Việt)
        private string currentLanguage = "zh";
        private void openFormCon(Form FormCon)
        {
            if (currentFormCon != null)
            {
                currentFormCon.Close();
            }
            currentFormCon = FormCon;
            FormCon.TopLevel = false;
            FormCon.FormBorderStyle = FormBorderStyle.None;
            FormCon.Dock = DockStyle.Fill;
            panelMain.Controls.Add(currentFormCon);
            panelMain.Tag = FormCon;
            FormCon.BringToFront();
            FormCon.Show();
            // TỰ ĐỘNG ÁP DỤNG NGÔN NGỮ ĐÃ LƯU CHO FORM MỚI
            if (currentFormCon is ILocalizableForm f)
            {
                f.UpdateLanguage(currentLanguage);
            }
        }
        private void ChangeLanguage(string culture)
        {
            // Lưu lại trạng thái ngôn ngữ mới nhất
            currentLanguage = culture;

            // Cập nhật ngay cho form đang mở
            if (currentFormCon is ILocalizableForm f)
            {
                f.UpdateLanguage(currentLanguage);
            }
        }
        private void HighlightMenu(ToolStripMenuItem activeMenu)
        {
            // 1. Reset màu các menu chuyển form về mặc định
            tCPSoftwareToolStripMenuItem.BackColor = SystemColors.Control;
            calibration9PointToolStripMenuItem.BackColor = SystemColors.Control;
            gRRToolStripMenuItem.BackColor = SystemColors.Control;

            // 2. Đổi màu menu đang được click
            activeMenu.BackColor = Color.LightSkyBlue; // Có thể đổi màu khác tùy ý
        }
        private void frmMDI_Load(object sender, EventArgs e)
        {
            openFormCon(new MainForm());
            HighlightMenu(tCPSoftwareToolStripMenuItem);
        }

        private void tCPSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFormCon(new MainForm());
            HighlightMenu((ToolStripMenuItem)sender);
        }

        private void calibration9PointToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFormCon(new Calibration9Point());
            HighlightMenu((ToolStripMenuItem)sender);
        }

        private void authorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Author: Nguyen Cong Tung - 阮公松 - LUCIAN\nEmail: lucian.nguyen.it@gmail.com", "Author Information");
            //HighlightMenu((ToolStripMenuItem)sender);
        }

        private void vietnameseToolStripMenuItem_Click(object sender, EventArgs e) => ChangeLanguage("vi");

        private void chineseToolStripMenuItem_Click(object sender, EventArgs e) => ChangeLanguage("zh");

        private void englishToolStripMenuItem_Click(object sender, EventArgs e) => ChangeLanguage("en");

        private void gRRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFormCon(new GRR());
            HighlightMenu((ToolStripMenuItem)sender);
        }

        private void staticDynamicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFormCon(new StaticAndDynamic());
            HighlightMenu((ToolStripMenuItem)sender);
        }
    }
}
