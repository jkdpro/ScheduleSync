using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;

namespace ScheduleSync.Infrastructure.Persistence
{
    public static class ScheduleSyncDatabaseInitializer
    {
        private const string NameCollation = "Polish_100_CI_AS";

        public static void Initialize(bool applySchemaMigration = false)
        {
            using (ScheduleSyncDbContext context = new ScheduleSyncDbContext())
            {
                SqlConnectionStringBuilder connectionString = new SqlConnectionStringBuilder(context.Database.Connection.ConnectionString);
                string databaseName = connectionString.InitialCatalog;
                if (string.IsNullOrWhiteSpace(databaseName))
                {
                    throw new InvalidOperationException("The ScheduleSync database name is not configured.");
                }

                connectionString.InitialCatalog = "master";
                connectionString.Pooling = false;
                using (SqlConnection lockConnection = new SqlConnection(connectionString.ConnectionString))
                {
                    lockConnection.Open();
                    using (SqlCommand command = lockConnection.CreateCommand())
                    {
                        command.CommandTimeout = 40;
                        command.CommandText = "DECLARE @result int; EXEC @result = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 30000; SELECT @result;";
                        command.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value =
                            "ScheduleSync.DatabaseInitialization." + databaseName.ToUpperInvariant();
                        int result = (int)command.ExecuteScalar();
                        if (result < 0)
                        {
                            throw new InvalidOperationException("Could not acquire the database initialization lock. SQL Server result: " + result + ".");
                        }
                    }

                    bool databaseCreated = context.Database.CreateIfNotExists();
                    if (databaseCreated)
                    {
                        using (DbContextTransaction transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
                        {
                            EnsureRequiredSchema(context);
                            transaction.Commit();
                        }
                    }
                    else if (!IsSchemaCompatible(context))
                    {
                        if (!applySchemaMigration)
                        {
                            throw new ScheduleSyncDatabaseMigrationRequiredException();
                        }

                        ApplySchemaMigration(context);
                    }
                }
            }
        }

        private static void EnsureRequiredSchema(ScheduleSyncDbContext context)
        {
            context.Database.ExecuteSqlCommand(
                "IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[StopGroups]') AND name = N'UX_StopGroups_StopGroupName_TarifZoneInternalId') " +
                "DROP INDEX [UX_StopGroups_StopGroupName_TarifZoneInternalId] ON [dbo].[StopGroups];");
            context.Database.ExecuteSqlCommand(
                "IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[TarifZones]') AND name = N'UX_TarifZones_TarifZoneName') " +
                "DROP INDEX [UX_TarifZones_TarifZoneName] ON [dbo].[TarifZones];");
            context.Database.ExecuteSqlCommand(
                "IF OBJECT_ID(N'[dbo].[CK_Stops_Status]', N'C') IS NOT NULL ALTER TABLE [dbo].[Stops] DROP CONSTRAINT [CK_Stops_Status]; " +
                "IF OBJECT_ID(N'[dbo].[CK_StopGroups_Status]', N'C') IS NOT NULL ALTER TABLE [dbo].[StopGroups] DROP CONSTRAINT [CK_StopGroups_Status]; " +
                "IF OBJECT_ID(N'[dbo].[CK_TarifZones_Status]', N'C') IS NOT NULL ALTER TABLE [dbo].[TarifZones] DROP CONSTRAINT [CK_TarifZones_Status];");
            context.Database.ExecuteSqlCommand(
                "UPDATE [dbo].[StopGroups] SET [StopGroupName] = LEFT([StopGroupName], 100) WHERE LEN([StopGroupName]) > 100; " +
                "UPDATE [dbo].[TarifZones] SET [TarifZoneName] = LEFT([TarifZoneName], 50) WHERE LEN([TarifZoneName]) > 50;");
            context.Database.ExecuteSqlCommand(
                "ALTER TABLE [dbo].[StopGroups] ALTER COLUMN [StopGroupName] nvarchar(100) COLLATE " + NameCollation + " NOT NULL;");
            context.Database.ExecuteSqlCommand(
                "ALTER TABLE [dbo].[TarifZones] ALTER COLUMN [TarifZoneName] nvarchar(50) COLLATE " + NameCollation + " NOT NULL;");
            context.Database.ExecuteSqlCommand(
                "CREATE UNIQUE INDEX [UX_StopGroups_StopGroupName_TarifZoneInternalId] ON [dbo].[StopGroups] ([StopGroupName], [TarifZoneInternalId]);");
            context.Database.ExecuteSqlCommand(
                "CREATE UNIQUE INDEX [UX_TarifZones_TarifZoneName] ON [dbo].[TarifZones] ([TarifZoneName]);");
            context.Database.ExecuteSqlCommand(
                "ALTER TABLE [dbo].[Stops] ADD CONSTRAINT [CK_Stops_Status] CHECK ([Status] IN (N'ACTV', N'INAC'));");
            context.Database.ExecuteSqlCommand(
                "ALTER TABLE [dbo].[StopGroups] ADD CONSTRAINT [CK_StopGroups_Status] CHECK ([Status] IN (N'ACTV', N'INAC'));");
            context.Database.ExecuteSqlCommand(
                "ALTER TABLE [dbo].[TarifZones] ADD CONSTRAINT [CK_TarifZones_Status] CHECK ([Status] IN (N'ACTV', N'INAC'));");
        }

        private static void ApplySchemaMigration(ScheduleSyncDbContext context)
        {
            DbMigrator migrator = new DbMigrator(new ScheduleSyncDbMigrationsConfiguration());
            migrator.Update();

            using (DbContextTransaction transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                EnsureRequiredSchema(context);
                ValidateSchema(context);
                transaction.Commit();
            }
        }

        internal static bool IsSchemaCompatible(ScheduleSyncDbContext context)
        {
            int collations = context.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM sys.columns c INNER JOIN sys.tables t ON c.object_id = t.object_id " +
                "WHERE (t.name = 'StopGroups' AND c.name = 'StopGroupName' AND c.collation_name = @p0) " +
                "OR (t.name = 'TarifZones' AND c.name = 'TarifZoneName' AND c.collation_name = @p0)",
                NameCollation).Single();
            int uniqueIndexes = context.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM sys.indexes i INNER JOIN sys.tables t ON i.object_id = t.object_id " +
                "WHERE i.is_unique = 1 AND ((t.name = 'StopGroups' AND i.name = 'UX_StopGroups_StopGroupName_TarifZoneInternalId' " +
                "AND (SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal > 0) = 2 " +
                "AND EXISTS (SELECT 1 FROM sys.index_columns ic INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND c.name = 'StopGroupName' AND ic.key_ordinal > 0) " +
                "AND EXISTS (SELECT 1 FROM sys.index_columns ic INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND c.name = 'TarifZoneInternalId' AND ic.key_ordinal > 0)) " +
                "OR (t.name = 'TarifZones' AND i.name = 'UX_TarifZones_TarifZoneName' " +
                "AND (SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal > 0) = 1 " +
                "AND EXISTS (SELECT 1 FROM sys.index_columns ic INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND c.name = 'TarifZoneName' AND ic.key_ordinal > 0)))").Single();
            int statusConstraints = context.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM sys.check_constraints WHERE name IN ('CK_Stops_Status', 'CK_StopGroups_Status', 'CK_TarifZones_Status')").Single();
            bool modelCompatible = context.Database.CompatibleWithModel(false);

            return collations == 2 && uniqueIndexes == 2 && statusConstraints == 3 && modelCompatible;
        }

        internal static void ValidateSchema(ScheduleSyncDbContext context)
        {
            if (!IsSchemaCompatible(context))
            {
                throw new ScheduleSyncDatabaseMigrationRequiredException();
            }
        }
    }
}
