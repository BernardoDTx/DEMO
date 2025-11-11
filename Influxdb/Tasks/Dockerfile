FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
ARG NUGET_PASSWORD
ARG NUGET_USERNAME
ARG NUGET_REPOSITORY
ARG NUGET_REPOSITORY_NAME
COPY Directory.Packages.props Influxdb/Tasks/Directory.Packages.props
RUN dotnet nuget add source "${NUGET_REPOSITORY}" --name "${NUGET_REPOSITORY_NAME}" --username "${NUGET_USERNAME}" --password "${NUGET_PASSWORD}" --store-password-in-clear-text
RUN dotnet restore "Influxdb/Tasks/AggregateTaskGenerator.sln"
RUN dotnet build "Influxdb/Tasks/AggregateTaskGenerator.sln" -c Release --no-restore

FROM build AS publish
RUN dotnet publish "Influxdb/Tasks/AggregateTaskGenerator/AggregateTaskGenerator.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
RUN rm -rf /src
RUN addgroup --system --gid 5678 appgroup && adduser --system --uid 5678 --ingroup appgroup appuser
RUN chown -R appuser:appgroup /app
USER appuser
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AggregateTaskGenerator.dll"]