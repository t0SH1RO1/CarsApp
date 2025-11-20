using System;
using System.Windows.Forms;

namespace CarsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Data.AppDbContext.EnsureDb();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}