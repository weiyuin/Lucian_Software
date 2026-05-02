using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TCP_SOFTWARE.Models;
using TCP_SOFTWARE.Network;

namespace TCP_SOFTWARE.Logic
{
    public class AutoRunManager
    {
        private readonly ITcpService _tcpService;
        private CancellationTokenSource _cts;

        public event Action<string> LogEvent;
        public event Action AutoFinished;

        public AutoRunManager(ITcpService tcpService)
        {
            _tcpService = tcpService;
        }

        public async Task StartAutoAsync(List<string> commands, ConditionConfig config, int timeoutMs)
        {
            if (commands == null || commands.Count == 0) return;

            // Khởi tạo CTS mới
            _cts = new CancellationTokenSource();

            try
            {
                foreach (var cmd in commands)
                {
                    if (_cts.Token.IsCancellationRequested) break;

                    // 1. Gửi lệnh (Bọc try-catch phòng lỗi Network)
                    try
                    {
                        await _tcpService.SendAsync(cmd);
                        LogEvent?.Invoke($"SEND: {cmd}");
                    }
                    catch (Exception ex)
                    {
                        LogEvent?.Invoke($"ERROR: Send fail - {ex.Message}");
                        break;
                    }

                    // 2. Wait for response
                    string response = await WaitForResponseAsync(timeoutMs, _cts.Token);

                    if (response == null)
                    {
                        LogEvent?.Invoke("ERROR: Timeout or stopped!");
                        break;
                    }

                    LogEvent?.Invoke($"RECV: {response}");

                    // 3. Phân tích kết quả (Kiểm tra độ dài mảng tránh crash)
                    // Trong AutoRunManager.cs, tìm đến phần 3. Phân tích kết quả:
                    // Trong AutoRunManager.cs, tìm đến phần 3. Phân tích kết quả:
                    string[] parts = cmd.Split(config.Delimiter);
                    if (parts.Length < 2)
                    {
                        LogEvent?.Invoke("ERROR: Invalid command format (missing Step)");
                        break;
                    }

                    // Bổ sung Trim() tại đây
                    string step = parts[1].Trim();
                    bool isOk = DataParser.CheckCondition(response, config, step);
                }
            }
            finally
            {
                // Giải phóng tài nguyên
                _cts?.Dispose();
                _cts = null;
                AutoFinished?.Invoke();
            }
        }

        public void StopAuto()
        {
            _cts?.Cancel();
        }

        private async Task<string> WaitForResponseAsync(int timeoutMs, CancellationToken token)
        {
            var tcs = new TaskCompletionSource<string>();
            Action<string> handler = (data) => tcs.TrySetResult(data);

            _tcpService.OnDataReceived += handler;

            try
            {
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token);
                linkedCts.CancelAfter(timeoutMs);

                // Đăng ký hủy TCS khi token bị hủy (Timeout hoặc User Stop)
                using (linkedCts.Token.Register(() => tcs.TrySetCanceled()))
                {
                    return await tcs.Task;
                }
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            finally
            {
                _tcpService.OnDataReceived -= handler;
            }
        }
    }
}