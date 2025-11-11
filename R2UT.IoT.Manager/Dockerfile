FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
ARG NUGET_PASSWORD
ARG NUGET_USERNAME
ARG NUGET_REPOSITORY
ARG NUGET_REPOSITORY_NAME
RUN dotnet nuget add source "${NUGET_REPOSITORY}" --name "${NUGET_REPOSITORY_NAME}" --username "${NUGET_USERNAME}" --password "${NUGET_PASSWORD}" --store-password-in-clear-text
RUN dotnet restore "R2UT.IoT.Manager/R2UT.IoT.Manager.sln"
RUN dotnet build "R2UT.IoT.Manager/R2UT.IoT.Manager.sln" -c Release --no-restore

FROM build AS publish
RUN dotnet publish "R2UT.IoT.Manager/src/R2UT.IoT.Manager.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
RUN rm -rf /src
RUN addgroup --system --gid 5678 appgroup && adduser --system --uid 5678 --ingroup appgroup appuser
RUN chown -R appuser:appgroup /app
USER appuser
ENV ASPNETCORE_URLS=http://+:3000
EXPOSE 3000
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "R2UT.IoT.Manager.dll"]
