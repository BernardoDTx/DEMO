import { NodeConfiguration } from "../common/NodeConfiguration";
import { SparkplugMessage } from "../common/SparkplugMessage";
import { SparkplugMessageBuilder } from "../common/SparkplugMessageBuilder";
import { DittoDevice } from "../ditto/DittoDevice";
import { DittoProtocolHeaders } from "../ditto/DittoProtocolHeaders";
import { DittoProtocolMessage } from "../ditto/DittoProtocolMessage";
import { DittoToNodeConfigurationConverter } from "./converters/DittoToNodeConfigurationConverter";
import { DittoToSparkplugMessageConverter } from "./converters/DittoToSparkplugMessageConverter";
import { IToSparkplugDittoMessageConverter } from "./converters/IToSparkplugDittoMessageConverter";
import { NodeConfigurationToDittoConverter } from "./converters/NodeConfigurationToDittoConverter";
import { SparkplugDeviceToDittoConverter } from "./converters/SparkplugDeviceToDittoConverter";
import { SparkplugNodeToDittoConverter } from "./converters/SparkplugNodeToDittoConverter";

export class DittoMessageMapper {
  private static readonly sparkplugConverters: IToSparkplugDittoMessageConverter[] =
    [
      new SparkplugNodeToDittoConverter(),
      new SparkplugDeviceToDittoConverter()
    ];

  public static toDittoMessage(
    topic: string,
    encodedPayload: any
  ): DittoProtocolMessage[] {
    if (!topic.startsWith("spBv1.0/")) {
      return [];
    }

    const sparkplugMessage: SparkplugMessage = SparkplugMessageBuilder.build(
      topic,
      encodedPayload
    );
    let messages: DittoProtocolMessage[] = [];

    this.sparkplugConverters.map(
      (converter: IToSparkplugDittoMessageConverter) => {
        messages = messages.concat(converter.getMessages(sparkplugMessage));
      }
    );

    return messages;
  }

  public static fromDittoProtocolMessage(message: {
    topic: string;
    headers: DittoProtocolHeaders;
    path: string;
    value: object;
    extra: DittoDevice;
  }): any {
    const protocolMessage = new DittoProtocolMessage(
      message.topic,
      message.headers,
      message.path,
      message.value,
      message.extra
    );

    if (
      protocolMessage.isMetricsInboxMessage() &&
      protocolMessage.isSparkplugThingFromExtra()
    ) {
      const command = new DittoToSparkplugMessageConverter().getMessage(
        protocolMessage
      );

      if(!command){
        return;
      }

      let headers = protocolMessage.headers;
      headers["mqtt.topic"] = command.getTopic();
      return {
        headers: headers,
        textPayload: null,
        bytePayload: command.getEncodedPayload(),
        contentType: "application/octet-stream",
      };
    }

    return null;
  }

  public static nodeConfigurationToDittoMessage(
    topic: string,
    payload: string
  ) {
    const jsonPayload: NodeConfiguration = JSON.parse(payload);
    return new NodeConfigurationToDittoConverter().getMessages(jsonPayload);
  }

  public static nodeConfigurationFromDittoProtocolMessage(message: {
    topic: string;
    headers: DittoProtocolHeaders;
    path: string;
    value: object;
    extra: any;
  }) {
    const protocolMessage = new DittoProtocolMessage(
      message.topic,
      message.headers,
      message.path,
      message.value,
      message.extra
    );

    if (protocolMessage.isNodeConfigurationInboxMessage()) {
      let headers: DittoProtocolHeaders = {};
      headers["mqtt.retain"] = true;
      headers["mqtt.qos"] = "1";
      headers["mqtt.topic"] = "node-configuration/" + protocolMessage.extra.thingId;
      return {
        headers: headers,
        textPayload: JSON.stringify(new DittoToNodeConfigurationConverter().getMessage(
          protocolMessage
        )),
        bytePayload: null,
        contentType: "application/json",
      };
    }

    return null;
  }
}
