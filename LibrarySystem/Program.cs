using System;
using LibrarySystem.DataAccess;
using System.Windows.Forms;
using LibrarySystem.Forms;

namespace LibrarySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseHelper.InitializeDatabase();

            Application.Run(new MainForm());
        }
    }
}