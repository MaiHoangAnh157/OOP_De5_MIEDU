using System;
using System.Windows.Forms;
using OOP_De5_MIEDU.Data;

namespace OOP_De5_MIEDU
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseInitializer.KhoiTaoDatabase();
            MessageBox.Show(DatabaseHelper.DuongDanDatabase);

            Application.Run(new Form1());
        }
    }
}