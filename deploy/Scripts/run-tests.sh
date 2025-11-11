#!/bin/sh

set -e

if [ -z "$TEST_PATH" ] ; then
	echo "Error: test path is not set. Please set the TEST_PATH environment variable."
	exit 1
fi

echo "Running tests in $TEST_PATH and collecting coverage..."

dotnet test "$TEST_PATH" \
	--no-build -c Release \
	--collect:'XPlat Code Coverage' \
	--results-directory ./results \
	--logger:"console;verbosity=detailed"

echo "Done"


# 'tests/R2U.IoT.ResourcesQueue.Tests/R2U.IoT.ResourcesQueue.Tests.csproj'
# 'DAE-IoT-Integration-Tests/tests/DAE.IoT.Integration.Tests/DAE.IoT.Integration.Tests.csproj'