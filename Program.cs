using System;
using System.Windows.Forms;

namespace EmployeeApp
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            // Required for Windows Forms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
