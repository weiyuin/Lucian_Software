using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TCP_SOFTWARE.Models;

//Tách chuỗi, kiểm tra điều kiện OK/NG
namespace TCP_SOFTWARE.Logic
{
    // Trong file DataParser.cs
    //public static class DataParser
    //{
    //    public static bool CheckCondition(string receivedData, ConditionConfig config, string currentStep)
    //    {
    //        try
    //        {
    //            // 1. Loại bỏ rác ở 2 đầu chuỗi
    //            receivedData = receivedData.Trim();

    //            string[] parts = receivedData.Split(config.Delimiter);
    //            if (parts.Length <= config.TargetIndex) return false;

    //            // 2. Trim từng phần tử trước khi so sánh
    //            string cmd = parts[0].Trim();
    //            string step = parts[1].Trim();
    //            string value = parts[config.TargetIndex].Trim();

    //            // 3. So sánh chuẩn
    //            return cmd == "C2" &&
    //                   step == currentStep.Trim() &&
    //                   value == config.ExpectedValue.Trim();
    //        }
    //        catch { return false; }
    //    }
    //}
    public static class DataParser
    {
        public static bool CheckCondition(string receivedData, ConditionConfig config, string currentStep)
        {
            if (string.IsNullOrEmpty(receivedData)) return false;

            // Nếu check vào "Chỉ cần tín hiệu", nhận được bất kỳ data nào cũng trả về True để gửi tiếp
            if (config.IsSignalOnly) return true;

            try
            {
                receivedData = receivedData.Trim();
                string[] parts = receivedData.Split(config.Delimiter);
                if (parts.Length <= config.TargetIndex) return false;

                string cmd = parts[0].Trim();
                string step = parts[1].Trim();
                string value = parts[config.TargetIndex].Trim();

                return cmd == "C2" &&
                       step == currentStep.Trim() &&
                       value == config.ExpectedValue.Trim();
            }
            catch { return false; }
        }
    }
}
