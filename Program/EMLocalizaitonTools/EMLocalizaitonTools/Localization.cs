using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMLocalizaitonTools
{
    public class LocalizationData
    {
        public string key;
        public Dictionary<string, string> languageToStr;

        public LocalizationData(string keyStr)
        {
            key = keyStr;
            languageToStr = new Dictionary<string, string>();
        }
    }
}
