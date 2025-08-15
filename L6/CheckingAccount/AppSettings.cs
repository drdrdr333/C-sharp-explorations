using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckingAccount
{
    public class AppSettings
    {
        public string dataFilePath { get; set; }

        public override string ToString()
        {
            return $"dataFilePath: {dataFilePath}";
        }
    }
}
