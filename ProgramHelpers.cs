using NuclearLeakSim_WinForms;
using System;
using System.Windows.Forms;

namespace MineCollapseSim_WinForms
{
    internal static class ProgramHelpers
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)


        {
            Application.EnableVisualStyles();
            //v;
            // Pastikan Form1 adalah nama kelas form utama Anda
            Application.Run(new Form2());
        }
    }
}