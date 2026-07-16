using System;
using System.Windows.Forms;

namespace SmartCart
{
    internal static class Program
    {
        // main entry point for the application
        [STAThread]
        static void Main()
        {
            // enable Windows visual styles
            Application.EnableVisualStyles();

            // use default GDI+ text rendering
            Application.SetCompatibleTextRenderingDefault(false);

            // start application with MainWindow
            Application.Run(new MainWindow());
        }
    }
}
