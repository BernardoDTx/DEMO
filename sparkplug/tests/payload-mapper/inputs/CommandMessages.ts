import { DittoDevice } from "../../../src/ditto/DittoDevice";
import { DittoAttributes } from "../../../src/ditto/DittoAttributes";
import { DittoAttributeProtocol } from "../../../src/ditto/DittoAttributeProtocol";
import { DittoFeatureProperty } from "../../../src/ditto/DittoFeatureProperty";
import { DittoCommand } from "../../../src/ditto/DittoCommand";
import { UMetric } from "sparkplug-payload/lib/sparkplugbpayload";
import { DittoFeature } from "../../../src/ditto/DittoFeature";

const metricWithAlias: UMetric = {
  alias : 1,
  name: 'Temperature',
  type: 'Double',
  value: 22.5,
  timestamp: 1694790843000,
}

const metricWithName: UMetric = {
  alias: null,
  name: 'Outputs/Temperature',
  type: 'Double',
  value: 22.5,
  timestamp: 1694790843000,
}

const cmd_topic = "MyTenant/MyTenant:AssetgroupTest:node1:Dev1/things/live/messages";

const cmd_wrong_path = "/inbox/messages/Outputs/Temperature";

const cmd_path_with_name = "/inbox/messages/metrics/properties/Outputs/value/Temperature/commands/set";

const cmd_path_with_alias = "/inbox/messages/metrics/properties/1/commands/set";

const cmd_value = {
  value: 22.5
};

const attributeProtocol = new DittoAttributeProtocol(
  "device",
  "MyTenant:AssetgroupTest",
  "node1",
  "Dev1"
);

const attributeProtocolFakeDev: DittoAttributeProtocol = new DittoAttributeProtocol(
  "device",
  "MyTenant:AssetgroupTest",
  "node1",
  "Knx1",
  "Dev1"
);

function buildAttributes(protocol: DittoAttributeProtocol): DittoAttributes {
  return new DittoAttributes(
    "Dev1",
    protocol,
    [],
    {},
    [],
    "device"
  )
}

const dittoFeatureProperty: DittoFeatureProperty = {
  "name": "Outputs",
  "value": {
    "Temperature": {
      "name": "Temperature",
      "commands": {
        ...buildCommandsData("Outputs/Temperature", "Double")
      }
    }
  }
}

function buildCommandsData(name: string, type: string): Record<string, DittoCommand> {
  return {
    "set": {
        "protocol": {
            "path": name,
            "datatype": type
        },
        "name": "Set",
        "argumentSchema": {
            "type": "object",
            "properties": {
                "value": {
                    "title": "Value",
                    "type": "number"
                }
            }
        }
    } as DittoCommand
  } as Record<string, DittoCommand>;
}

function buildFeature(metric: UMetric): DittoFeature {
  const commandsData = buildCommandsData(metric.name!, metric.type);

  const featureProperty: DittoFeatureProperty = 
    metric.alias ? 
    {
      name: metric.name ?? undefined,
      value: metric.value,
      valuetype: metric.type,
      alias: parseInt(metric.alias?.toString() ?? "0"),
      timestamp: parseInt(metric.timestamp?.toString() ?? `${Date.now()}`),
      isCommand: true,
      commands: commandsData
    } :
    dittoFeatureProperty;

  return {
    properties: {
      [metric.alias?.toString() ?? "Outputs"]: featureProperty
    }
  }
}

function buildDevice(attributes: DittoAttributes, metric: UMetric): DittoDevice {
  return {
    thingId: "MyTenant:MyTenant:AssetgroupTest:node1:Dev1",
    policyId: "devices:global",
    attributes: attributes,
    features: {
      "metrics": buildFeature(metric)
    }
  } as DittoDevice;
}

const device_with_metric_name = buildDevice(buildAttributes(attributeProtocol), metricWithName);

const device_with_metric_alias = buildDevice(buildAttributes(attributeProtocol), metricWithAlias);

const device_fake = buildDevice(buildAttributes(attributeProtocolFakeDev), metricWithAlias);

const dittoCommandMessage = {
    "topic": "MyTenant/MyTenant:AssetgroupTest:node1:Dev1/things/live/messages",
    "headers": {
    },
    "path": "/inbox/messages/metrics/properties/Outputs/value/Temperature/commands/set",
    "value": {
        "value": 22.5
    },
    "extra": device_with_metric_name
};

export { 
  dittoCommandMessage,
  cmd_topic,
  cmd_path_with_name,
  cmd_path_with_alias,
  cmd_value,
  device_with_metric_name,
  device_with_metric_alias,
  device_fake,
  cmd_wrong_path
};