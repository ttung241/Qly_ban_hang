using System;
using System.Windows.Forms;

namespace Qly_ban_hang
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

         
            Application.Run(new FormLogin());
        }
    }
}
