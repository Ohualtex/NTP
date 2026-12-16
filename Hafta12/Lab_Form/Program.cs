using System;
using System.Windows.Forms;

namespace Hafta12_Form
{
    internal static class Program
    {
        /// <summary>
        /// Windows Forms uygulamasının ana giriş noktası.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
