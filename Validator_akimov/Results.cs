using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validator_akimov
{
    // by ryzenvpn/akimov: хранит общий статус получения данных и корректности ФИО между формой, API и записью в Word.
    public static class Results
    {
        public static bool IsGet { get; set; }
        public static bool IsCorrect { get; set; }
    }
}
