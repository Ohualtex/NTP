using System;
using System.Windows.Forms;

namespace Hafta12_Odev_HesapMakinesi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
