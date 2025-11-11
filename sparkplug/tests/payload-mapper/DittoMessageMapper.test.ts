import jest from "@jest/globals";
import { DittoMessageMapper } from "../../src/payload-mapper/DittoMessageMapper";
import { DittoProtocolMessage } from "../../src/ditto/DittoProtocolMessage";
import { get } from "sparkplug-payload";
import { SparkplugDeviceCommand } from "../../src/common/SparkplugDeviceCommand";
import { SparkplugNodeCommand } from "../../src/common/SparkplugNodeCommand";
import {
  payloadDDATA,
  payloadNDATA,
  payloadDDATAwithCommand,
  payloadDDATAwithMultipleCommands,
  payloadDDEATH,
  payloadNDEATH,
  payloadNBIRTH,
  payloadDBIRTH,
  payloadDBIRTHwithProtocolName
} from "./inputs/UPayloadInputs";
import { cmd_path_with_alias, cmd_path_with_name, cmd_topic, cmd_value, cmd_wrong_path, device_fake, device_with_metric_alias, device_with_metric_name, dittoCommandMessage } from "./inputs/CommandMessages";
import DBIRTH_Test from "./outputs/DBIRTH_Test.json";
import DBIRTHwithwithProtocolName_Test from "./outputs/DBIRTHwithProtocolNameProperty_Test.json";
import NBIRTH_Test from "./outputs/NBIRTH_Test.json";
import DDEATH_Test from "./outputs/DDEATH_Test.json";
import NDEATH_Test from "./outputs/NDEATH_Test.json";
import DDATA_Test from "./outputs/DDATA_Test.json";
import NDATA_Test from "./outputs/NDATA_Test.json";
import Node_Config from "./outputs/Node_Config.json";
import Node_Config_Ditto from "./outputs/Node_Config_Ditto.json";
import Node_Ditto_Config_Message from "./outputs/Node_Ditto_Config_Message.json";
import DDATAwithCommand_Test from "./outputs/DDATAwithCommand_Test.json";
import DDATAwithMultipleCommands_Test from "./outputs/DDATAwithMultipleCommands_Test.json";
import { DittoToSparkplugMessageConverter } from "../../src/payload-mapper/converters/DittoToSparkplugMessageConverter";
import { metricWithName, spbCommandFakeDevice, spbCommandWithAlias, spbCommandWithName } from "./outputs/DCMD_Playload";

var sparkplug = get("spBv1.0");
const namespace = "MyTenant";
const group = "MyTenant:AssetgroupTest";
const device = "Dev1";
const node = "node1";
const thingIdNode = `${namespace}:${group}:${node}`;

jest.describe("DittoMessageMapper toDitto tests", () => {
  jest.test("toDittoMessage should return empty array if topic does not start with spBv1.0/", () => {
    // Arrange
    const topic = "test";

    const encodedPayload = {
      test: "encpayload"
    };

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, encodedPayload);
    const expected: DittoProtocolMessage[] = [];

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });

  jest.test("toDittoMessage should register device and node if DDATA", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DDATA/${node}/${device}`;

    const payload = payloadDDATA;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DDATA_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should register device and node if DBIRTH, with modify clause", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DBIRTH/${node}/${device}`;

    const payload = payloadDBIRTH;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DBIRTH_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should register device and node if DBIRTH, and set protocol name", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DBIRTH/${node}/${device}`;

    const payload = payloadDBIRTHwithProtocolName;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DBIRTHwithwithProtocolName_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should register node if NDATA", () => {
    // Arrange
    const topic = `spBv1.0/${group}/NDATA/${node}`;

    const payload = payloadNDATA;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = NDATA_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should register metric commands", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DDATA/${node}/${device}`;

    const payload = payloadDDATAwithCommand;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DDATAwithCommand_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should register metric commands when receiving multiple commands", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DDATA/${node}/${device}`;

    const payload = payloadDDATAwithMultipleCommands;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DDATAwithMultipleCommands_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should return DDEATH", () => {
    // Arrange
    const topic = `spBv1.0/${group}/DDEATH/${node}/${device}`;

    const payload = payloadDDEATH;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = DDEATH_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should deal with NDEATH", () => {
    // Arrange
    const topic = `spBv1.0/${group}/NDEATH/${node}`;

    const payload = payloadNDEATH;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = NDEATH_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });

  jest.test("toDittoMessage should deal with NBIRTH", () => {
    // Arrange
    const topic = `spBv1.0/${group}/NBIRTH/${node}`;

    const payload = payloadNBIRTH;

    // Act
    const obtained = DittoMessageMapper.toDittoMessage(topic, sparkplug!.encodePayload(payload));
    const expected = NBIRTH_Test;

    // Assert
    jest.expect(jsonStringWithoutId(obtained)).toStrictEqual(jsonStringWithoutId(expected));
  });
});

jest.describe("DittoMessageMapper from ditto tests", () => {
  jest.test("DittoToSparkplugMessageConverter deviceCommand should be ok if everything ok", () => {
    // Arrange
    const protocolMessage = new DittoProtocolMessage(
      cmd_topic,
      {},
      cmd_path_with_name,
      cmd_value,
      device_with_metric_name
    );
    const expected = spbCommandWithName;

    // Act
    const obtainedCommand = new DittoToSparkplugMessageConverter().getMessage(
      protocolMessage
    );

    (expected.payload as any)["timestamp"] = (obtainedCommand?.payload as any)["timestamp"];

    // Assert
    jest.expect(obtainedCommand).toStrictEqual(expected);
  });

  jest.test("DittoToSparkplugMessageConverter deviceCommand with alias should be ok if everything ok", () => {
    // Arrange
    const protocolMessage = new DittoProtocolMessage(
      cmd_topic,
      {},
      cmd_path_with_alias,
      cmd_value,
      device_with_metric_alias
    );
    const expected = spbCommandWithAlias;

    // Act
    const obtainedCommand = new DittoToSparkplugMessageConverter().getMessage(
      protocolMessage
    );

    (expected.payload as any)["timestamp"] = (obtainedCommand?.payload as any)["timestamp"];

    // Assert
    jest.expect(obtainedCommand).toStrictEqual(expected);
  });

  jest.test("DittoToSparkplugMessageConverter deviceCommand with fake device should be ok if everything ok", () => {
    // Arrange
    const protocolMessage = new DittoProtocolMessage(
      cmd_topic,
      {},
      cmd_path_with_alias,
      cmd_value,
      device_fake
    );
    const expected = spbCommandFakeDevice;

    // Act
    const obtainedCommand = new DittoToSparkplugMessageConverter().getMessage(
      protocolMessage
    );

    (expected.payload as any)["timestamp"] = (obtainedCommand?.payload as any)["timestamp"];

    // Assert
    jest.expect(obtainedCommand).toStrictEqual(expected);
  });

  jest.test("fromDittoProtocolMessage deviceCommand with name should be ok if everything ok", () => {
    // Arrange
    const message = JSON.parse(JSON.stringify(dittoCommandMessage));

    console.log("dittoCommandMessage", dittoCommandMessage.extra.features.metrics);

    // Act
    const obtained = DittoMessageMapper.fromDittoProtocolMessage(message);
    const commandDev = new SparkplugDeviceCommand(
      group,
      node,
      device,
      { 
        timestamp: sparkplug?.decodePayload(obtained.bytePayload).timestamp, 
        metrics: [ 
          metricWithName
        ]
      });

    const expected = {
      headers:  { "mqtt.topic" : commandDev.getTopic() },
      textPayload: null,
      bytePayload: commandDev.getEncodedPayload(),
      contentType: "application/octet-stream",
     };

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });


  jest.test("fromDittoProtocolMessage deviceCommand should fail if wrong path", () => {
    // Arrange
    const message = JSON.parse(JSON.stringify(dittoCommandMessage));
    message.path = cmd_wrong_path;

    // Act
    const obtained = DittoMessageMapper.fromDittoProtocolMessage(message);
    const expected = null;

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });


  jest.test("fromDittoProtocolMessage nodeCommand should be ok if everything ok", () => {
    // Arrange
    const message = JSON.parse(JSON.stringify(dittoCommandMessage));
    message.extra.thingId = thingIdNode;
    message.extra.policyId = "devices:global";
    message.extra.attributes = {
      "name": device,
      "type": "device" as "device",
      "protocol": {
        "type": "sparkplug" as "sparkplug",
        "deviceType": "node" as "node",
        "group": group,
        "node": node
      },
      "referenceKeys": [
      ],
      "references": {
        "group": group,
        "parentId": group
      }
    };

    // Act
    const obtained = DittoMessageMapper.fromDittoProtocolMessage(message);
    const command = new SparkplugNodeCommand(
      group,
      node,
      { 
        timestamp: sparkplug?.decodePayload(obtained.bytePayload).timestamp, 
        metrics: [ 
          metricWithName
        ]
      });

    const expected = {
      headers: { "mqtt.topic" : command.getTopic() },
      textPayload: null,
      bytePayload: command.getEncodedPayload(),
      contentType: "application/octet-stream",
     };

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });
});

jest.describe("DittoMessageMapper nodeConfiguration tests", () => {
  jest.test("nodeConfigurationToDittoMessage should be ok if everything ok", () => {
    // Arrange
    const topic = `spBv1.0/${node}/NBIRTH/abc-x1`;
    const payload = JSON.stringify(Node_Config);

    // Act
    const obtained = jsonStringWithoutId(DittoMessageMapper.nodeConfigurationToDittoMessage(topic, payload));
    const expected = jsonStringWithoutId(Node_Config_Ditto);

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });

  jest.test("nodeConfigurationFromDittoProtocolMessage should be ok if everything ok", () => {
    // Arrange
    const payload = Node_Ditto_Config_Message;

    // Act
    const obtained = DittoMessageMapper.nodeConfigurationFromDittoProtocolMessage(payload);

    const expected = {
      headers: obtained!.headers,
      textPayload: JSON.stringify(Node_Config),
      bytePayload: null,
      contentType: "application/json"
    }

    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });

  jest.test("nodeConfigurationFromDittoProtocolMessage should fail if wrong path", () => {
    // Arrange
    const topic = `spBv1.0/${group}/NBIRTH/abc-x1`;
    const payload = Node_Ditto_Config_Message;

    // Act
    const obtained = DittoMessageMapper.nodeConfigurationFromDittoProtocolMessage({
      topic: topic,
      headers: {},
      path: "/inbox/features/Configuration",
      value: payload,
      extra: {}
    });
    const expected = null;
    // Assert
    jest.expect(obtained).toStrictEqual(expected);
  });
});

function jsonStringWithoutId(obj: any): string {
  // The replacer function: if the key is 'id', return undefined (which omits it)
  const jsonStringWithoutId = JSON.stringify(obj, (key, value) => {
    if (key === 'id') {
      return undefined;
    }
    return value;
    });

    return jsonStringWithoutId;
}