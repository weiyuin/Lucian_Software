using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

//Implements ITcpClient, xử lý đóng gói/mở gói \r\n
namespace TCP_SOFTWARE.Network
{
    public class TcpClientService : ITcpService
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _readCts;
        private readonly string _terminator = "\r\n"; // Ký tự kết thúc

        public bool IsConnected => _client != null && _client.Connected;

        public event Action<string> OnDataReceived;
        public event Action OnDisconnected;
        public event Action<string> OnError;

        public async Task<bool> ConnectAsync(string ip, int port)
        {
            try
            {
                // 1. Dọn dẹp kết nối cũ (nếu có)
                Disconnect();

                // 2. TẠO BIẾN CỤC BỘ (Không dùng trực tiếp _client ở bước này)
                TcpClient tempClient = new TcpClient();

                // 3. Thực hiện kết nối trên biến cục bộ
                // Điều này đảm bảo dù Disconnect() có bị gọi ở đâu đó, nó cũng không làm null tempClient
                await tempClient.ConnectAsync(ip, port);

                // 4. Khi kết nối THÀNH CÔNG mới gán vào biến class và khởi tạo stream
                _client = tempClient;
                _stream = _client.GetStream();

                _readCts = new CancellationTokenSource();
                _ = ReadLoopAsync(_readCts.Token);

                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Connection error: {ex.Message}");
                // Nếu lỗi, đảm bảo dọn dẹp biến tạm
                return false;
            }
        }

        public void Disconnect()
        {
            // Fix Bug 1: Chặn đệ quy. Nếu _client đã null tức là đã xử lý ngắt rồi, không làm lại nữa.
            if (_client == null) return;

            _readCts?.Cancel();
            _stream?.Close();
            _client?.Close();

            // Xóa rỗng các biến để giải phóng bộ nhớ và chặn hàm này chạy lần 2
            _client = null;
            _stream = null;
            _readCts?.Dispose();
            _readCts = null;

            OnDisconnected?.Invoke();
        }   

        public async Task SendAsync(string data)
        {
            if (!IsConnected) return;
            try
            {
                // Đảm bảo luôn có ký tự kết thúc trước khi gửi
                string message = data.EndsWith(_terminator) ? data : data + _terminator;
                byte[] buffer = Encoding.ASCII.GetBytes(message);
                await _stream.WriteAsync(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Send error: {ex.Message}");
                Disconnect();
            }
        }

        private async Task ReadLoopAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (IsConnected && !token.IsCancellationRequested)
                {
                    // Đọc dữ liệu từ luồng mạng
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0) break; // Server đã ngắt kết nối

                    // Chuyển raw bytes sang chuỗi
                    string text = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    // TEST NGAY LẬP TỨC: Bắn thẳng lên UI không cần gom chuỗi hay cắt \n
                    OnDataReceived?.Invoke(text);
                }
            }
            catch (Exception) { /* Bỏ qua lỗi khi Cancel */ }
            finally
            {
                Disconnect();
            }
        }
    }
}
