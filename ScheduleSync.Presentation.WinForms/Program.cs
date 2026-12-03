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

            // TODO: Preview migration operations and allow the user to cancel individual destructive changes.
            try
            {
                ScheduleSyncDatabaseInitializer.Initialize();
            }
            catch (ScheduleSyncDatabaseMigrationRequiredException)
            {
                DialogResult result = MessageBox.Show(
                    "Wykryto niezgodny schemat bazy ScheduleSync. Wymagana jest migracja, która może spowodować utratę danych. Czy zastosować ją teraz?",
                    "Wymagana migracja bazy danych",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                {
                    return;
                }

                try
                {
                    ScheduleSyncDatabaseInitializer.Initialize(true);
                }
                catch (Exception migrationException)
                {
                    AppHelper.HandleException(new InvalidOperationException(
                        "Nie udało się przeprowadzić migracji bazy danych. Aplikacja zostanie zamknięta. " + migrationException.Message,
                        migrationException));
                    return;
                }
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
