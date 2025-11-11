ARG DITTO_VERSION=3.8.3

FROM eclipse/ditto-policies:${DITTO_VERSION} AS policies
FROM eclipse/ditto-things:${DITTO_VERSION} AS things
FROM eclipse/ditto-things-search:${DITTO_VERSION} AS things-search
FROM eclipse/ditto-ui:${DITTO_VERSION} AS ui


FROM node:20 AS keycloak-build
WORKDIR /usr/src/app
COPY ./keycloak .
RUN npm install
RUN npm run build


FROM node:20 AS sparkplug-build
WORKDIR /usr/src/app
COPY ./sparkplug .
RUN npm install
RUN npm run build


FROM eclipse/ditto-connectivity:${DITTO_VERSION} AS connectivity
COPY --from=keycloak-build /usr/src/app/dist/r2u-keycloak.js /opt/commonjs-modules/r2u-keycloak.js
COPY --from=sparkplug-build /usr/src/app/dist/sparkplug.js /opt/commonjs-modules/sparkplug.js


FROM eclipse/ditto-gateway:${DITTO_VERSION} AS gateway
COPY ./configurations/gateway-extension.conf /opt/ditto/gateway-extension.conf


# Run tests
FROM sparkplug-build AS sparkplug-tests
ENTRYPOINT npm run test


FROM keycloak-build AS keycloak-tests
ENTRYPOINT npm run test


# Stage 1: Build R2U.IoT.ResourcesQueue
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS resources-queue-build
WORKDIR /src
COPY . .
WORKDIR /src/resources-queue
ARG NUGET_PASSWORD
ARG NUGET_USERNAME
ARG NUGET_REPOSITORY
ARG NUGET_REPOSITORY_NAME
ARG SKIP_BUILD=false
RUN dotnet nuget add source "${NUGET_REPOSITORY}" \
    --name "${NUGET_REPOSITORY_NAME}" \
    --username "${NUGET_USERNAME}" \
    --password "${NUGET_PASSWORD}" \
    --store-password-in-clear-text
RUN if [ "$SKIP_BUILD" = "false" ]; then \
    dotnet restore "ResourcesQueue.sln" && \
    dotnet build "ResourcesQueue.sln" -c Release --no-restore; \
    fi


# Stage 2: Publish R2U.IoT.ResourcesQueue
FROM resources-queue-build AS resources-queue-publish
RUN dotnet publish "src/R2U.IoT.ResourcesQueue/R2U.IoT.ResourcesQueue.csproj" -c Release -o /src/resources-queue-build /p:UseAppHost=false


# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS resources-queue-final
WORKDIR /app
RUN rm -rf /src
RUN addgroup --system --gid 5678 appgroup && adduser --system --uid 5678 --ingroup appgroup appuser
RUN chown -R appuser:appgroup /app
USER appuser
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
COPY --from=resources-queue-publish /src/resources-queue-build .
ENTRYPOINT ["dotnet", "R2U.IoT.ResourcesQueue.dll"]


FROM resources-queue-build AS sonarscanner
WORKDIR /src
RUN dotnet tool install --global dotnet-reportgenerator-globaltool
RUN dotnet tool install --global dotnet-sonarscanner --version 8.*
RUN echo "export PATH=\"$PATH:/root/.dotnet/tools\"" >> /root/.bashrc
RUN echo "$PATH:/root/.dotnet/tools"
ENV PATH="$PATH:/root/.dotnet/tools"
COPY deploy/Scripts/run-sonarqube-analysis.sh run-sonarqube-analysis.sh
RUN chmod +x run-sonarqube-analysis.sh


# Stage 4: Integration Tests resources-queue
FROM resources-queue-build AS resources-queue-integration-tests
COPY deploy/Scripts/run-tests.sh ./run-tests.sh
RUN chmod +x ./run-tests.sh
ENV TEST_PATH="tests/R2U.IoT.ResourcesQueue.Tests/R2U.IoT.ResourcesQueue.Tests.csproj"
ENTRYPOINT [ "./run-tests.sh" ]


FROM sonarscanner AS sonarqube-analysis-queue
ENV SOLUTION_PATH="resources-queue/ResourcesQueue.sln"
ENTRYPOINT ["./run-sonarqube-analysis.sh"]


# Stage 5: Update Database resources-queue
FROM resources-queue-build AS update-db-resources-queue-publish
RUN dotnet publish "deploy/ApplyMigrations/ApplyMigrations.csproj" -c Release -o /app/publish /p:UseAppHost=false --self-contained false


FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled AS update-db-resources-queue
WORKDIR /app
COPY --from=update-db-resources-queue-publish /app/publish .
ENTRYPOINT ["dotnet", "ApplyMigrations.dll"]


# Stage 1: Build integration-tests
FROM resources-queue-build AS integration-tests-build
WORKDIR /src
ARG SKIP_BUILD=false
RUN if ! dotnet nuget list source | grep -q "${NUGET_REPOSITORY}"; then \
    dotnet nuget add source "${NUGET_REPOSITORY}" \
    --name "${NUGET_REPOSITORY_NAME}" \
    --username "${NUGET_USERNAME}" \
    --password "${NUGET_PASSWORD}" \
    --store-password-in-clear-text; \
    fi
RUN if [ "$SKIP_BUILD" = "false" ]; then \
    dotnet restore "DAE-IoT-Integration-Tests/DAE-IoT-Integration-Tests.sln" && \
    dotnet build "DAE-IoT-Integration-Tests/DAE-IoT-Integration-Tests.sln" -c Release --no-restore; \
    fi


# Stage 2: Run integration tests
FROM integration-tests-build AS integration-tests
COPY deploy/Scripts/run-tests.sh run-tests.sh
RUN chmod +x run-tests.sh
ENV TEST_PATH="DAE-IoT-Integration-Tests/tests/DAE.IoT.Integration.Tests/DAE.IoT.Integration.Tests.csproj"
ENTRYPOINT ["./run-tests.sh"]


FROM sonarscanner AS sonarqube-analysis-ingestor
ENV SOLUTION_PATH="R2UT.IoT.Ingestor/R2UT.IoT.Ingestor.sln"
ENTRYPOINT ["./run-sonarqube-analysis.sh"]


FROM sonarscanner AS sonarqube-analysis-manager
ENV SOLUTION_PATH="R2UT.IoT.Manager/R2UT.IoT.Manager.sln"
ENTRYPOINT ["./run-sonarqube-analysis.sh"]


# Pack nuget packages
FROM integration-tests-build AS pack
ARG APP_VERSION
RUN dotnet pack "DAE-IoT-Integration-Tests/DAE-IoT-Integration-Tests.sln" --no-build --output /nupkgs -p:PackageVersion=${APP_VERSION}


FROM pack AS publish
ARG NUGET_REPOSITORY
RUN dotnet nuget push /nupkgs/*.nupkg --source ${NUGET_REPOSITORY} --skip-duplicate