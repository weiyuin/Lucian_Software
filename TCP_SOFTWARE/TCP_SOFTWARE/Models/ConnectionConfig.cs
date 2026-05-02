using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Lưu IP, Port
namespace TCP_SOFTWARE.Models
{
    public class ConnectionConfig
    {
        // IP mặc định thường là localhost hoặc dải IP công nghiệp phổ biến
        public string IP { get; set; } = "127.0.0.1";

        // Port mặc định cho các hệ thống Vision thường là 8000, 5000 hoặc 2000
        public int Port { get; set; } = 6060;

        // Bạn có thể thêm các cấu hình khác nếu cần mở rộng sau này
        // Ví dụ: ConnectTimeout, ReadBufferSize...
    }
}
