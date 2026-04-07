using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Validator_akimov
{
    internal static class Program
    {
        /// <summary>
        /// by ryzenvpn/akimov: запускает WinForms-приложение и открывает главную форму.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
