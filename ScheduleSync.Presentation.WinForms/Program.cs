using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScheduleSync.Presentation.WinForms.Forms;

namespace ScheduleSync.Presentation.WinForms
{
    internal static class Program
    {
        // TODO: try adding ServiceProvider and DI to simplyfy code for forms and services

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // TODO: consider switching to ThrowException with event
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.Run(new MainForm());
        }

    }
}
