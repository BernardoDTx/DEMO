using DTx.Base.ApplyMigrations;
using R2U.IoT.ResourcesQueue.Entities.Data;

/// <summary>
/// in root folder:
///
/// dotnet ef migrations add FirstMigration --output-dir ./Entities/Data/Migrations  --project ./resources-queue/src/R2U.IoT.ResourcesQueue/R2U.IoT.ResourcesQueue.csproj --startup-project ./resources-queue/deploy/ApplyMigrations/ApplyMigrations.csproj --context ResourcesQueueDbContext
/// dotnet ef database update --project ./resources-queue/src/R2U.IoT.ResourcesQueue/R2U.IoT.ResourcesQueue.csproj --startup-project ./resources-queue/deploy/ApplyMigrations/ApplyMigrations.csproj --context ResourcesQueueDbContext
/// dotnet ef migrations remove --project ./resources-queue/src/R2U.IoT.ResourcesQueue/R2U.IoT.ResourcesQueue.csproj --startup-project ./resources-queue/deploy/ApplyMigrations/ApplyMigrations.csproj --context ResourcesQueueDbContext
/// 
/// </summary>
/// 

string connectionStringName = "EFConnection";

await new ConnectionStringProvider(c => c
    .GetConnectionString(connectionStringName)!)
    .ApplyDatabaseMigrationsAsync<ResourcesQueueDbContext>(args); 