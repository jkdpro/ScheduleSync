using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ScheduleSync.Infrastructure.Tristar;
using ScheduleSync.Infrastructure.Tristar.Models;

namespace ScheduleSync.Infrastructure.Persistence
{
    public sealed class StopListSyncService
    {
        private static readonly CompareInfo NameCompareInfo = CultureInfo.GetCultureInfo("pl-PL").CompareInfo;
        private readonly TristarApiClient _apiClient;

        public StopListSyncService()
            : this(new TristarApiClient())
        {
        }

        public StopListSyncService(TristarApiClient apiClient)
        {
            if (apiClient == null)
            {
                throw new ArgumentNullException("apiClient");
            }

            _apiClient = apiClient;
        }

        public async Task<StopSyncResult> RetrieveAndSyncAsync(bool save, IProgress<string> progress)
        {
            if (progress != null)
            {
                progress.Report("Wysyłanie zapytania do " + _apiClient.StopsEndpoint + ".");
            }

            IList<TristarDtoStop> apiStops = await _apiClient.GetStopsAsync().ConfigureAwait(false);
            // TODO: API lock does not cover API retrieval and validation; consider adding a separate lock for the entire sync operation.
            // (actually I do not think it is serious - if the process that would not aquire lock exits - the worst thing that happens is that data is outdated for a minute)
            List<PreparedStop> preparedStops = ValidateAndPrepareStops(apiStops);

            if (progress != null)
            {
                progress.Report("Pobrano i zweryfikowano przystanków: " + preparedStops.Count + ".");
            }

            StopSyncResult result = new StopSyncResult
            {
                ReceivedCount = preparedStops.Count,
                EmptySnapshot = preparedStops.Count == 0
            };

            if (preparedStops.Count == 0)
            {
                // TODO: Add a user-facing warning for an empty API snapshot.
                return result;
            }

            if (save)
            {
                if (progress != null)
                {
                    progress.Report("Zapisywanie przystanków w lokalnej bazie danych.");
                }

                await Task.Run(() => SavePreparedStops(preparedStops, result)).ConfigureAwait(false);
                result.Saved = true;
            }

            return result;
        }

        public Task<IList<StopGridItem>> GetPersistedStopsAsync()
        {
            return Task.Run<IList<StopGridItem>>(() =>
            {
                using (ScheduleSyncDbContext context = new ScheduleSyncDbContext())
                {
                    return context.Stops
                        .AsNoTracking()
                        .OrderBy(stop => stop.StopId)
                        .Select(stop => new StopGridItem
                        {
                            StopId = stop.StopId,
                            StopCode = stop.StopCode,
                            StopName = stop.StopName,
                            StopLatitude = stop.StopLatitude,
                            StopLongitude = stop.StopLongitude,
                            StopGroupName = stop.StopGroup.StopGroupName,
                            TarifZoneName = stop.StopGroup.TarifZone.TarifZoneName,
                            Status = stop.Status,
                            UpdatedAt = stop.UpdatedAt
                        })
                        .ToList();
                }
            });
        }

        private static List<PreparedStop> ValidateAndPrepareStops(IList<TristarDtoStop> apiStops)
        {
            if (apiStops == null)
            {
                throw new StopSnapshotValidationException("Odpowiedź API nie zawiera listy przystanków.");
            }

            List<PreparedStop> preparedStops = new List<PreparedStop>(apiStops.Count);
            HashSet<int> stopIds = new HashSet<int>();

            for (int index = 0; index < apiStops.Count; index++)
            {
                TristarDtoStop source = apiStops[index];
                if (source == null)
                {
                    throw InvalidRecord(index, "rekord jest pusty");
                }

                if (source.StopId <= 0)
                {
                    throw InvalidRecord(index, "brak poprawnego dodatniego stopId");
                }

                int stopId = source.StopId;
                if (!stopIds.Add(stopId))
                {
                    throw InvalidRecord(index, "powielone stopId " + stopId);
                }

                string stopName = source.StopName == null ? null : source.StopName.Trim();
                if (string.IsNullOrEmpty(stopName) || !HasRequiredSuffix(stopName))
                {
                    throw InvalidRecord(index, "nazwa przystanku musi kończyć się spacją i dwiema cyframi");
                }

                if (stopName.Length > 100)
                {
                    stopName = stopName.Substring(0, 97) + stopName.Substring(stopName.Length - 3, 3);
                    // TODO: Log a warning when structured warning support is available.
                }

                string groupName = stopName.Substring(0, stopName.Length - 3).TrimEnd();
                if (string.IsNullOrWhiteSpace(groupName))
                {
                    throw InvalidRecord(index, "nazwa grupy przystanków jest pusta");
                }

                if (groupName.Length > 100)
                {
                    groupName = groupName.Substring(0, 100);
                    // TODO: Log a warning when structured warning support is available.
                }

                string zoneName = source.ZoneId == null ? null : source.ZoneId.Trim();
                if (string.IsNullOrEmpty(zoneName))
                {
                    throw InvalidRecord(index, "brak zoneId");
                }

                if (zoneName.Length > 50)
                {
                    zoneName = zoneName.Substring(0, 50);
                    // TODO: Log a warning when structured warning support is available.
                }

                string stopCode = source.StopCode;
                if (stopCode != null && stopCode.Length > 20)
                {
                    stopCode = null;
                    // TODO: Log a warning when structured warning support is available.
                }

                double? sourceLatitude = source.StopLatitude;
                double? sourceLongitude = source.StopLongitude;
                double? latitude = IsValidLatitude(sourceLatitude) ? sourceLatitude : null;
                double? longitude = IsValidLongitude(sourceLongitude) ? sourceLongitude : null;
                // TODO: Log a warning when coordinates are malformed or outside their geographic ranges.

                preparedStops.Add(new PreparedStop
                {
                    StopId = stopId,
                    StopCode = stopCode,
                    StopName = stopName,
                    StopLatitude = latitude,
                    StopLongitude = longitude,
                    StopGroupName = groupName,
                    TarifZoneName = zoneName
                });
            }

            return preparedStops;
        }

        private static void SavePreparedStops(IList<PreparedStop> preparedStops, StopSyncResult result)
        {
            using (ScheduleSyncDbContext context = new ScheduleSyncDbContext())
            {
                using (DbContextTransaction transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    AcquireSyncLock(context);
                    ScheduleSyncDatabaseInitializer.ValidateSchema(context);

                    DateTime updatedAt = context.Database.SqlQuery<DateTime>(
                        "SELECT CONVERT(datetime2(3), GETDATE())").Single();

                    List<TarifZone> zones = context.TarifZones.ToList();
                    foreach (PreparedStop item in preparedStops)
                    {
                        TarifZone zone = FindEquivalentZone(zones, item.TarifZoneName);
                        if (zone == null)
                        {
                            zone = new TarifZone
                            {
                                TarifZoneName = item.TarifZoneName,
                                Status = StopStatus.Active,
                                UpdatedAt = updatedAt
                            };
                            context.TarifZones.Add(zone);
                            zones.Add(zone);
                        }
                    }

                    context.SaveChanges();

                    List<StopGroup> groups = context.StopGroups.ToList();
                    foreach (PreparedStop item in preparedStops)
                    {
                        TarifZone zone = FindEquivalentZone(zones, item.TarifZoneName);
                        StopGroup group = FindEquivalentGroup(groups, zone.InternalId, item.StopGroupName);
                        if (group == null)
                        {
                            group = new StopGroup
                            {
                                StopGroupName = item.StopGroupName,
                                TarifZoneInternalId = zone.InternalId,
                                TarifZone = zone,
                                Status = StopStatus.Active,
                                UpdatedAt = updatedAt
                            };
                            context.StopGroups.Add(group);
                            groups.Add(group);
                        }
                    }

                    context.SaveChanges();

                    Dictionary<int, Stop> stops = context.Stops.ToDictionary(stop => stop.StopId);
                    HashSet<int> activeStopIds = new HashSet<int>();
                    foreach (PreparedStop item in preparedStops)
                    {
                        Stop stop;
                        bool isNew = !stops.TryGetValue(item.StopId, out stop);
                        if (isNew)
                        {
                            stop = new Stop
                            {
                                StopId = item.StopId,
                                UpdatedAt = updatedAt
                            };
                            context.Stops.Add(stop);
                            stops.Add(item.StopId, stop);
                            result.AddedCount++;
                        }

                        StopGroup group = FindEquivalentGroup(groups,
                            FindEquivalentZone(zones, item.TarifZoneName).InternalId, item.StopGroupName);
                        bool wasInactive = !isNew && stop.Status == StopStatus.Inactive;
                        bool changed = isNew || stop.Status != StopStatus.Active || stop.StopCode != item.StopCode ||
                            stop.StopName != item.StopName || stop.StopLatitude != item.StopLatitude ||
                            stop.StopLongitude != item.StopLongitude || stop.StopGroupId != group.InternalId;

                        stop.StopCode = item.StopCode;
                        stop.StopName = item.StopName;
                        stop.StopLatitude = item.StopLatitude;
                        stop.StopLongitude = item.StopLongitude;
                        stop.StopGroupId = group.InternalId;
                        stop.Status = StopStatus.Active;
                        if (changed)
                        {
                            stop.UpdatedAt = updatedAt;
                            if (!isNew && !wasInactive)
                            {
                                result.UpdatedCount++;
                            }
                            if (wasInactive)
                            {
                                result.ReactivatedCount++;
                            }
                        }

                        activeStopIds.Add(item.StopId);
                    }

                    // The prepared list represents the full API response, not a partial batch.
                    foreach (Stop stop in stops.Values)
                    {
                        if (!activeStopIds.Contains(stop.StopId) && stop.Status != StopStatus.Inactive)
                        {
                            stop.Status = StopStatus.Inactive;
                            stop.UpdatedAt = updatedAt;
                            result.DeactivatedCount++;
                        }
                    }

                    context.SaveChanges();

                    HashSet<int> activeGroupIds = new HashSet<int>(stops.Values
                        .Where(stop => stop.Status == StopStatus.Active)
                        .Select(stop => stop.StopGroupId));
                    foreach (StopGroup group in groups)
                    {
                        string desiredStatus = activeGroupIds.Contains(group.InternalId)
                            ? StopStatus.Active
                            : StopStatus.Inactive;
                        if (group.Status != desiredStatus)
                        {
                            group.Status = desiredStatus;
                            group.UpdatedAt = updatedAt;
                        }
                    }

                    HashSet<int> activeZoneIds = new HashSet<int>(groups
                        .Where(group => group.Status == StopStatus.Active)
                        .Select(group => group.TarifZoneInternalId));
                    foreach (TarifZone zone in zones)
                    {
                        string desiredStatus = activeZoneIds.Contains(zone.InternalId)
                            ? StopStatus.Active
                            : StopStatus.Inactive;
                        if (zone.Status != desiredStatus)
                        {
                            zone.Status = desiredStatus;
                            zone.UpdatedAt = updatedAt;
                        }
                    }

                    context.SaveChanges();
                    transaction.Commit();
                }
            }
        }

        private static void AcquireSyncLock(ScheduleSyncDbContext context)
        {
            using (DbCommand command = context.Database.Connection.CreateCommand())
            {
                command.Transaction = context.Database.CurrentTransaction.UnderlyingTransaction;
                command.CommandText = "DECLARE @result int; EXEC @result = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 0; SELECT @result;";
                DbParameter resource = command.CreateParameter();
                resource.ParameterName = "@resource";
                resource.Value = "ScheduleSync.StopListSync";
                command.Parameters.Add(resource);

                int result = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                if (result < 0)
                {
                    throw new ScheduleSyncDatabaseBusyException();
                }
            }
        }

        private static TarifZone FindEquivalentZone(IEnumerable<TarifZone> zones, string name)
        {
            // TODO: Warn when truncation or case normalization merges distinct source names.
            return zones.FirstOrDefault(zone => NamesEqual(zone.TarifZoneName, name));
        }

        private static StopGroup FindEquivalentGroup(IEnumerable<StopGroup> groups, int zoneId, string name)
        {
            // TODO: Warn when truncation or case normalization merges distinct source names.
            return groups.FirstOrDefault(group => group.TarifZoneInternalId == zoneId &&
                NamesEqual(group.StopGroupName, name));
        }

        private static bool NamesEqual(string left, string right)
        {
            return NameCompareInfo.Compare(left, right, CompareOptions.IgnoreCase) == 0;
        }

        private static bool HasRequiredSuffix(string name)
        {
            int suffixStart = name.Length - 3;
            return suffixStart >= 0 && name[suffixStart] == ' ' &&
                name[suffixStart + 1] >= '0' && name[suffixStart + 1] <= '9' &&
                name[suffixStart + 2] >= '0' && name[suffixStart + 2] <= '9';
        }

        private static bool IsValidLatitude(double? value)
        {
            return !value.HasValue || (!double.IsNaN(value.Value) && !double.IsInfinity(value.Value) &&
                value.Value >= -90 && value.Value <= 90);
        }

        private static bool IsValidLongitude(double? value)
        {
            return !value.HasValue || (!double.IsNaN(value.Value) && !double.IsInfinity(value.Value) &&
                value.Value >= -180 && value.Value <= 180);
        }

        private static StopSnapshotValidationException InvalidRecord(int index, string reason)
        {
            return new StopSnapshotValidationException(
                "Nieprawidłowy rekord przystanku nr " + (index + 1) + ": " + reason + ".");
        }

        private sealed class PreparedStop
        {
            public int StopId { get; set; }

            public string StopCode { get; set; }

            public string StopName { get; set; }

            public double? StopLatitude { get; set; }

            public double? StopLongitude { get; set; }

            public string StopGroupName { get; set; }

            public string TarifZoneName { get; set; }
        }
    }
}
