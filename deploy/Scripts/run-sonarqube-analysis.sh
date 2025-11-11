#!/bin/bash

set -e

echo "Running tests and collecting coverage..."

if [ -z "$PROJECT_KEY" ] || [ -z "$SOLUTION_PATH" ] || [ -z "$SONAR_URL" ] || [ -z "$SONAR_TOKEN" ]; then
	echo "Error: One or more required environment variables are not set."
	exit 1
fi

function run_analysis {

	local project_key=$1
	local sonar_token=$2
	local sonar_url=$3
	local solution_path=$4

	echo "Project Key: ${project_key}. Solution Path: ${solution_path}. SonarQube URL: ${sonar_url}"

	echo "ls -la"

	ls -la

	rm -rf ./results/SonarQube.xml || true

	reportgenerator \
	-reports:./results/**/coverage.cobertura.xml \
	-targetdir:./results \
	-reporttypes:SonarQube

	echo "Searching for all **/SonarQube.xml files..."
	find . -name "SonarQube.xml" -print


	echo "Running SonarQube analysis for project ${project_key}..."

	dotnet sonarscanner begin /k:"${project_key}" \
		/d:sonar.host.url="${sonar_url}" \
		/d:sonar.token="${sonar_token}" \
		/d:sonar.verbose=true \
		/d:sonar.scanner.scanAll=false \
		/d:sonar.exclusions='**/bin/**,**/obj/**' \
		/d:sonar.inclusions='**/*.cs,**/*.json,**/*.yaml' \
		/d:sonar.test.inclusions='**/tests/**' \
		/d:sonar.cs.opencover.reportsPaths='./results/SonarQube.xml' \
		/d:sonar.analysis.mode='publish' \
		/d:sonar.scanner.metadata.generate=false

	dotnet restore "${solution_path}"

	dotnet build "${solution_path}" --configuration Release  --no-restore

	dotnet sonarscanner end /d:sonar.token="${sonar_token}"

	echo "SonarQube analysis finished."
}

run_analysis "${PROJECT_KEY}" "${SONAR_TOKEN}" "${SONAR_URL}" "${SOLUTION_PATH}"