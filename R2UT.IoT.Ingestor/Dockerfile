FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
ARG NUGET_PASSWORD
ARG NUGET_USERNAME
ARG NUGET_REPOSITORY
ARG NUGET_REPOSITORY_NAME
COPY Directory.Packages.props R2UT.IoT.Ingestor/Directory.Packages.props
RUN dotnet nuget add source "${NUGET_REPOSITORY}" --name "${NUGET_REPOSITORY_NAME}" --username "${NUGET_USERNAME}" --password "${NUGET_PASSWORD}" --store-password-in-clear-text
RUN dotnet restore "R2UT.IoT.Ingestor/R2UT.IoT.Ingestor.sln"
RUN dotnet build "R2UT.IoT.Ingestor/R2UT.IoT.Ingestor.sln" -c Release --no-restore

FROM build AS publish
RUN dotnet publish "R2UT.IoT.Ingestor/src/app/R2UT.IoT.Ingestor.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
RUN rm -rf /src
RUN addgroup --system --gid 5678 appgroup && adduser --system --uid 5678 --ingroup appgroup appuser
RUN chown -R appuser:appgroup /app
USER appuser
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "R2UT.IoT.Ingestor.dll"]


# create ApplyMigrations.dll
FROM build AS ingestor-update-db-publish
RUN dotnet publish "R2UT.IoT.Ingestor/deploy/ApplyMigrations/ApplyMigrations.csproj" -c Release -o /app/publish  --self-contained false

# run ApplyMigrations.dll
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled AS ingestor-update-db
WORKDIR /app
COPY --from=ingestor-update-db-publish /app/publish .
ENTRYPOINT ["dotnet", "ApplyMigrations.dll", "--force-cleanup"]