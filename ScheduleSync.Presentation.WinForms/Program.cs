using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScheduleSync.Infrastructure.Persistence;
using ScheduleSync.Presentation.WinForms.Forms;
using ScheduleSync.Presentation.WinForms.Misc;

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

            // TODO: (1) consider moving, this is not elegant (2) let user confirm db creation operations
            try
            {
                StopDatabaseInitializer.Initialize();
            }
            catch (Exception exception)
            {
                AppHelper.HandleException(new InvalidOperationException(
                    "Nie udało się przygotować bazy danych. Aplikacja zostanie zamknięta. " + exception.Message, exception));
                return;
            }

            Application.Run(new MainForm());
        }

    }
}
