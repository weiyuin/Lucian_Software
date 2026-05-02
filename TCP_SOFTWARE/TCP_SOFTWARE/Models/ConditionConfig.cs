using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Lưu Delimiter, Index, Expected Value
namespace TCP_SOFTWARE.Models
{
    // Models/ConditionConfig.cs
    public class ConditionConfig
    {
        public char Delimiter { get; set; } = ',';
        public int TargetIndex { get; set; } = 0;
        public string ExpectedValue { get; set; } = "1";

        // Thêm cờ kiểm tra tín hiệu
        public bool IsSignalOnly { get; set; } = false;
    }
}
