using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCP_SOFTWARE
{
    public interface ILocalizableForm
    {
        // Phương thức này buộc các form con phải có để thực hiện đổi chữ
        void UpdateLanguage(string culture);
    }
}
