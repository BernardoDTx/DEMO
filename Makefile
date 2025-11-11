.PHONY: build run test-sparkplug test-keycloak

build:
	docker compose build

build-mqtt:
	docker compose build mqtt

build-simulators: build-mqtt
	docker compose build dae-iot-simulators-1 dae-iot-simulators-2 dae-iot-simulators-3 dae-iot-simulators-4

build-ditto:
	docker compose build gateway connectivity dae-iot-ui mongodb policies things things-search

build-ditto-updater: build-ditto build-simulators
	docker compose build ditto-updater ditto-updater-tests

build-iot-manager:
	docker compose build r2ut-iot-manager

build-seed-influxdb-tasks:
	docker compose build seed-influxdb-tasks

build-ingestor:
	docker compose build r2ut-iot-ingestor influxdb ingestor-update-db

build-queue-service: 
	docker compose build resources-queue resources-queue-test update-db-resources-queue postgresql integration-tests-resources-queue

build-integration-tests: build-jest-tests build-ingestor build-iot-manager
	docker compose build integration-tests 

build-jest-tests:
	docker compose build sparkplug-tests keycloak-tests

run:
	docker compose up
	
run-r2u: build-ditto-updater build-iot-manager build-ingestor build-queue-service
	docker compose up -d ditto-updater r2ut-iot-manager r2ut-iot-ingestor resources-queue

test-sparkplug:
	docker compose up sparkplug-tests --exit-code-from sparkplug-tests

test-keycloak:
	docker compose up keycloak-tests --exit-code-from keycloak-tests

test-queue-service:
	docker compose up integration-tests-resources-queue --exit-code-from integration-tests-resources-queue 

run-queue-service:
	docker compose up -d resources-queue-test

test-iot-platform:
	docker compose up integration-tests --exit-code-from integration-tests

publish-nuget-package:
	docker compose up publish --build

cleanup:
	docker compose down --rmi local --remove-orphans
	docker compose -f ./deploy/Scripts/docker-compose.yaml down --remove-orphans
	docker volume prune -f

volume-test-results:
	docker volume create test-results

sonarqube-analysis-queue:
	docker compose -f ./deploy/Scripts/docker-compose.yaml up sonarqube-analysis-queue --build --exit-code-from sonarqube-analysis-queue

sonarqube-analysis-ingestor:
	docker compose -f ./deploy/Scripts/docker-compose.yaml up sonarqube-analysis-ingestor --build --exit-code-from sonarqube-analysis-ingestor

sonarqube-analysis-manager:
	docker compose -f ./deploy/Scripts/docker-compose.yaml up sonarqube-analysis-manager --build --exit-code-from sonarqube-analysis-manager

start-ditto: build-ditto build-ditto-updater
	docker compose up -d gateway connectivity mongodb policies things things-search ditto-updater ditto-updater-tests
