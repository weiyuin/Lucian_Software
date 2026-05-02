using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Interface chung(Để sau này dễ đổi Client/Server)
namespace TCP_SOFTWARE.Network
{
    // Network/ITcpService.cs
    public interface ITcpService
    {
        bool IsConnected { get; }
        Task<bool> ConnectAsync(string ip, int port);
        void Disconnect();
        Task SendAsync(string data);

        // Các event để báo về UI hoặc Logic Layer
        event Action<string> OnDataReceived;
        event Action OnDisconnected;
        event Action<string> OnError;
    }
}
