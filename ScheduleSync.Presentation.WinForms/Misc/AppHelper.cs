using System;
using System.Windows.Forms;

namespace ScheduleSync.Presentation.WinForms.Misc
{
    internal static class AppHelper
    {
        internal static void HandleException(Exception exception)
        {
            MessageBox.Show(exception.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
