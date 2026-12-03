using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScheduleSync.Infrastructure.Persistence;
using ScheduleSync.Infrastructure.Tristar;
using ScheduleSync.Presentation.WinForms.Misc;

namespace ScheduleSync.Presentation.WinForms.Forms
{
    public partial class StopListTestForm : Form
    {
        private readonly StopListSyncService _stopListSyncService;

        public StopListTestForm()
        {
            InitializeComponent();
            _stopListSyncService = new StopListSyncService();
            AppendLog("Gotowe do pobrania listy przystanków.");
        }

        private async void retrieveStopsButton_Click(object sender, EventArgs e)
        {
            try
            {
                retrieveStopsButton.Enabled = false;
                saveStopsCheckBox.Enabled = false;
                stopsGrid.DataSource = null;
                AppendLog("Rozpoczęto pobieranie listy przystanków.");

                IProgress<string> progress = new Progress<string>(AppendLog);
                StopSyncResult result = await _stopListSyncService.RetrieveAndSyncAsync(saveStopsCheckBox.Checked, progress);
                AppendLog("Odpowiedź API: HTTP 200 OK.");
                if (result.EmptySnapshot)
                {
                    AppendLog("Odpowiedź API jest pusta. Synchronizacja nie została wykonana.");
                }
                else
                {
                    AppendLog("Poprawnie zweryfikowano przystanków: " + result.ReceivedCount + ".");
                    if (result.Saved)
                    {
                        AppendLog("Dodano: " + result.AddedCount + ", zaktualizowano: " + result.UpdatedCount +
                            ", reaktywowano: " + result.ReactivatedCount + ", dezaktywowano: " + result.DeactivatedCount + ".");
                    }
                    else
                    {
                        AppendLog("Zapis do bazy danych był wyłączony; dane lokalne nie zostały zmienione.");
                    }
                }
            }
            catch (TristarApiException exception)
            {
                AppendLog("Błąd odpowiedzi API: HTTP " + (int)exception.StatusCode + " " + exception.ReasonPhrase + ".");
                if (!string.IsNullOrWhiteSpace(exception.ResponseBody))
                {
                    AppendLog("Treść odpowiedzi: " + exception.ResponseBody);
                }
            }
            catch (HttpRequestException exception)
            {
                AppendLog("Błąd połączenia z API: " + exception.Message);
            }
            catch (SerializationException exception)
            {
                AppendLog("Nie udało się odczytać odpowiedzi API: " + exception.Message);
            }
            catch (StopSnapshotValidationException exception)
            {
                AppendLog("Nieprawidłowa odpowiedź API; baza danych nie została zmieniona. " + exception.Message);
            }
            catch (ScheduleSyncDatabaseBusyException)
            {
                AppendLog("Nie można rozpocząć synchronizacji: trwa już inna synchronizacja.");
            }
            catch (TaskCanceledException)
            {
                AppendLog("Zapytanie do API przekroczyło limit czasu.");
            }
            catch (Exception exception)
            {
                AppendLog("Błąd synchronizacji: " + exception.Message);
                AppHelper.HandleException(exception);
            }
            finally
            {
                try
                {
                    IList<StopGridItem> persistedStops = await _stopListSyncService.GetPersistedStopsAsync();
                    stopsGrid.DataSource = persistedStops;
                    SetStopColumnHeaders();
                    AppendLog("Wczytano z bazy " + persistedStops.Count + " przystanków (aktywnych: " +
                        CountActiveStops(persistedStops) + ").");
                }
                catch (Exception exception)
                {
                    stopsGrid.DataSource = null;
                    AppendLog("Nie udało się odczytać lokalnej bazy danych: " + exception.Message);
                    AppHelper.HandleException(exception);
                }

                saveStopsCheckBox.Enabled = true;
                retrieveStopsButton.Enabled = true;
            }
        }

        private static int CountActiveStops(IList<StopGridItem> stops)
        {
            int count = 0;
            foreach (StopGridItem stop in stops)
            {
                if (stop.Status == StopStatus.Active)
                {
                    count++;
                }
            }

            return count;
        }

        private void SetStopColumnHeaders()
        {
            SetColumnHeader("StopId", "ID");
            SetColumnHeader("StopCode", "Kod");
            SetColumnHeader("StopName", "Nazwa");
            SetColumnHeader("StopLatitude", "Szerokość geograficzna");
            SetColumnHeader("StopLongitude", "Długość geograficzna");
            SetColumnHeader("StopGroupName", "Grupa przystanków");
            SetColumnHeader("TarifZoneName", "Strefa taryfowa");
            SetColumnHeader("Status", "Status");
            SetColumnHeader("UpdatedAt", "Ostatnia aktualizacja");
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            if (stopsGrid.Columns.Contains(columnName))
            {
                stopsGrid.Columns[columnName].HeaderText = headerText;
            }
        }

        private void AppendLog(string message)
        {
            logTextBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message + Environment.NewLine);
        }
    }
}
