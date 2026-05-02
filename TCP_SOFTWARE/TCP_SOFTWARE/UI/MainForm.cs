using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TCP_SOFTWARE.Logic;
using TCP_SOFTWARE.Models;
using TCP_SOFTWARE.Network;

namespace TCP_SOFTWARE
{
    public partial class MainForm : Form, ILocalizableForm
    {
        private ITcpService _tcpService;
        private AutoRunManager _autoManager;
        //private readonly ITcpService _tcpService;

        public MainForm()
        {
            InitializeComponent();
            txt_IP.Text = "127.0.0.1";
            txt_Port.Text = "6060";

            _tcpService = new TcpClientService();
            _autoManager = new AutoRunManager(_tcpService);

            // Đăng ký sự kiện (Chỉ đăng ký 1 lần duy nhất)
            _tcpService.OnError += msg => UpdateLog($"ERROR: {msg}");
            _tcpService.OnDisconnected += () => UpdateStatus("Disconnected", Color.Red);
            _tcpService.OnDataReceived += (data) => UpdateLog($"RECV: {data}");

            _autoManager.LogEvent += msg => UpdateLog(msg);
            _autoManager.AutoFinished += () => {
                UpdateLog("--- AUTO FINISHED ---");
                SetUiState(true); // Mở khóa nút bấm khi xong
            };
        }
        private void UpdateLog(string message)
        {
            if (listBox_HistorySendRecv.InvokeRequired)
            {
                listBox_HistorySendRecv.Invoke(new Action(() => UpdateLog(message)));
                return;
            }

            // Thêm log với thời gian thực
            string logEntry = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
            listBox_HistorySendRecv.Items.Add(logEntry);

            // Luôn cuộn xuống cuối cùng
            listBox_HistorySendRecv.SelectedIndex = listBox_HistorySendRecv.Items.Count - 1;
        }
        private void SetUiState(bool enabled)
        {
            btn_RUN.Enabled = enabled;
            btn_StartConnection.Enabled = enabled;
            txt_FilePath.Enabled = enabled;
        }
        private void UpdateStatus(string status, Color color)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => UpdateStatus(status, color)));
                return;
            }
            lblStatus.Text = status;
            lblStatus.ForeColor = color;
        }

        // Added missing event handler for data received
        private void TcpService_OnDataReceived(string data)
        {
            // Forward received data to the UI log (UpdateLog is thread-safe)
            UpdateLog(data);
        }

        private async void btn_startConnect_Click(object sender, EventArgs e)
        {
            try
            {
                var config = new ConnectionConfig
                {
                    IP = txt_IP.Text.Trim(),
                    Port = int.Parse(txt_Port.Text.Trim())
                };

                UpdateLog($"SYSTEM: Connecting to {config.IP}:{config.Port}...");

                bool isSuccess = await _tcpService.ConnectAsync(config.IP, config.Port);

                if (isSuccess)
                {
                    UpdateStatus("Connected", Color.Green);
                    UpdateLog("SYSTEM: Connection successful!");
                }
                else
                {
                    UpdateStatus("Error", Color.Red);
                    UpdateLog("SYSTEM: Connection failed!");
                }
            }
            catch (FormatException)
            {
                UpdateLog("ERROR: Port must be an integer!");
            }
            catch (Exception ex)
            {
                UpdateLog($"ERROR: {ex.Message}");
            }
        }

        private async void btn_ManualSend_Click(object sender, EventArgs e)
        {
            string command = txt_Cmd.Text.Trim();
            if (string.IsNullOrEmpty(command) || !_tcpService.IsConnected) return;

            try
            {
                await _tcpService.SendAsync(command);
                UpdateLog($"SEND: {command}");
                txt_Cmd.Clear();
            }
            catch (Exception ex)
            {
                UpdateLog($"ERROR: {ex.Message}");
            }
        }

        private void btn_STOP_Click(object sender, EventArgs e)
        {
            _autoManager.StopAuto();
            UpdateLog("--- USER STOPPED ---");
            SetUiState(true);
        }

        private async void btn_RUN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_FilePath.Text))
            {
                MessageBox.Show("Please select a .txt file!");
                return;
            }

            try
            {
                // 1. Đọc file và lọc dòng trống
                var commands = System.IO.File.ReadAllLines(txt_FilePath.Text)
                                             .Where(line => !string.IsNullOrWhiteSpace(line))
                                             .ToList();

                // 2. Lấy cấu hình điều kiện từ UI
                var config = new ConditionConfig
                {
                    Delimiter = txt_Delimiter.Text.Length > 0 ? txt_Delimiter.Text[0] : ',',
                    TargetIndex = (int)num_Index.Value,
                    ExpectedValue = txt_Expected.Text,

                    // Đọc trạng thái từ Checkbox
                    IsSignalOnly = checkBox_IsSignalOnly.Checked
                };

                SetUiState(false); // Khóa nút bấm khi đang chạy
                UpdateLog("--- START AUTO ---");

                await _autoManager.StartAutoAsync(commands, config, 3000);
            }
            catch (Exception ex)
            {
                UpdateLog($"FILE ERROR: {ex.Message}");
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            listBox_HistorySendRecv.Items.Clear();
        }

        private void btn_CloseConnection_Click(object sender, EventArgs e)
        {
            if (_tcpService != null && _tcpService.IsConnected)
            {
                _tcpService.Disconnect();
                UpdateLog("SYSTEM: Disconnected.");
            }
        }

        private async void btn_EnableAuto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_FilePath.Text))
            {
                MessageBox.Show("Please select a .txt file!");
                return;
            }

            if (_tcpService == null || !_tcpService.IsConnected)
            {
                UpdateLog("ERROR: Not connected!");
                return;
            }

            try
            {
                // 1. Đọc danh sách lệnh, bỏ qua các dòng trống
                var commands = System.IO.File.ReadAllLines(txt_FilePath.Text)
                                             .Where(line => !string.IsNullOrWhiteSpace(line))
                                             .ToList();

                // 2. Load cấu hình điều kiện (bao gồm cả CheckBox tín hiệu)
                var config = new ConditionConfig
                {
                    Delimiter = txt_Delimiter.Text.Length > 0 ? txt_Delimiter.Text[0] : ',',
                    TargetIndex = (int)num_Index.Value,
                    ExpectedValue = txt_Expected.Text.Trim(),
                    IsSignalOnly = checkBox_IsSignalOnly.Checked
                };

                SetUiState(false); // Khóa giao diện tránh bấm nhầm
                UpdateLog("--- START AUTO ---");

                // Chạy Auto với timeout 5000ms
                await _autoManager.StartAutoAsync(commands, config, 5000);
            }
            catch (Exception ex)
            {
                UpdateLog($"FILE ERROR: {ex.Message}");
                SetUiState(true);
            }
        }

        private void btn_DisableAuto_Click(object sender, EventArgs e)
        {
            if (_autoManager != null)
            {
                _autoManager.StopAuto();
                UpdateLog("--- USER STOPPED AUTO ---");
                SetUiState(true); // Mở khóa giao diện
            }
        }

        private void btn_SelectTxtFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Lọc để chỉ hiển thị file .txt theo mặc định
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.Title = "Select Auto Command File";

                // Nếu người dùng chọn file và bấm OK
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Đẩy đường dẫn tuyệt đối của file lên TextBox
                    txt_FilePath.Text = openFileDialog.FileName;
                }
            }
        }
        public void UpdateLanguage(string culture)
        {
            if (culture == "vi")
            {
                // Kết nối & Trạng thái
                btn_StartConnection.Text = "Khởi tạo kết nối";
                btn_CloseConnection.Text = "Ngắt kết nối";
                lblStatus.Text = "Trạng thái: No";
                label1.Text = "Gửi thủ công";
                btn_ManualSend.Text = "Gửi";

                // GroupBox Chế độ Auto
                groupBox3.Text = "Chế độ auto gửi";
                label3.Text = "Đường dẫn file";
                btn_SelectTxtFile.Text = "Chọn file";
                btn_EnableAuto.Text = "Bật auto";
                btn_DisableAuto.Text = "Tắt auto";

                // GroupBox Điều kiện
                groupBox1.Text = "Điều kiện gửi tiếp";
                label4.Text = "Phân tách ký tự bằng:";
                label5.Text = "Dữ liệu thứ:";
                label6.Text = "Giá trị";
                checkBox_IsSignalOnly.Text = "Chỉ cần nhận được tín hiệu";
                btn_ApplyCondition.Text = "Áp dụng";

                // GroupBox Lịch sử & Nút điều khiển chính
                groupBox2.Text = "Lịch sử truyền thông";
                btn_Clear.Text = "Clear lịch sử";
                btn_RUN.Text = "CHẠY AUTO";
                btn_STOP.Text = "DỪNG"; // STOP
                label7.Text = "Tác giả: Nguyễn Công Tùng";
            }
            else if (culture == "zh")
            {
                // Kết nối & Trạng thái (Connection & Status)
                btn_StartConnection.Text = "建立连接"; // Khởi tạo kết nối
                btn_CloseConnection.Text = "断开连接"; // Ngắt kết nối
                lblStatus.Text = "状态: 无"; // Trạng thái: No
                label1.Text = "手动发送"; // Gửi thủ công
                btn_ManualSend.Text = "发送"; // Gửi

                // GroupBox Chế độ Auto (Auto Send Mode)
                groupBox3.Text = "自动发送模式";
                label3.Text = "文件路径";
                btn_SelectTxtFile.Text = "选择文件";
                btn_EnableAuto.Text = "启用自动";
                btn_DisableAuto.Text = "禁用自动";

                // GroupBox Điều kiện (Condition)
                groupBox1.Text = "发送条件";
                label4.Text = "分隔符:"; // Delimiter
                label5.Text = "数据索引:"; // Index
                label6.Text = "期望值"; // Expected Value
                checkBox_IsSignalOnly.Text = "仅需信号响应"; // Chỉ cần tín hiệu
                btn_ApplyCondition.Text = "应用"; // Áp dụng

                // GroupBox Lịch sử & Nút điều khiển chính
                groupBox2.Text = "通信历史";
                btn_Clear.Text = "清除历史";
                btn_RUN.Text = "自动运行"; // CHẠY AUTO
                btn_STOP.Text = "停止"; // STOP
                label7.Text = "作者: Nguyen Cong Tung";
            }
            else if (culture == "en")
            {
                btn_StartConnection.Text = "Connect";
                btn_CloseConnection.Text = "Disconnect";
                lblStatus.Text = "Status: No";
                label1.Text = "Manual Send";
                btn_ManualSend.Text = "Send";

                groupBox3.Text = "Auto Send Mode";
                label3.Text = "File Path";
                btn_SelectTxtFile.Text = "Browse";
                btn_EnableAuto.Text = "Enable Auto";
                btn_DisableAuto.Text = "Disable Auto";

                groupBox1.Text = "Next Send Condition";
                label4.Text = "Delimiter:";
                label5.Text = "Data Index:";
                label6.Text = "Expected Value";
                checkBox_IsSignalOnly.Text = "Signal received only";
                btn_ApplyCondition.Text = "Apply";

                groupBox2.Text = "Comm History";
                btn_Clear.Text = "Clear History";
                btn_RUN.Text = "AUTO RUN";
                btn_STOP.Text = "STOP";
            }
        }
    }
}
