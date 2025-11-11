using DTx.Base.ApplyMigrations;
using R2UT.IoT.Ingestor.Entities.Data;

/// <summary>
/// dotnet ef migrations add IncludePhysicalDeviceName --project ./src/app/R2UT.IoT.Ingestor.csproj --startup-project ./deploy/ApplyMigrations/ApplyMigrations.csproj --context IngestorDbContext --output-dir ./Entities/Data/Migrations
/// dotnet ef database update --project ./src/app/R2UT.IoT.Ingestor.csproj --startup-project ./deploy/ApplyMigrations/ApplyMigrations.csproj --context IngestorDbContext
/// dotnet ef migrations remove --project ./src/app/R2UT.IoT.Ingestor.csproj --startup-project ./deploy/ApplyMigrations/ApplyMigrations.csproj --context IngestorDbContext
/// This program applies the database migrations for the IngestorDbContext.
/// </summary>
string connectionStringName = "R2U_EFConnection";

await new ConnectionStringProvider(c=> c
    .GetConnectionString(connectionStringName)!)
    .ApplyDatabaseMigrationsAsync<IngestorDbContext>(args);
