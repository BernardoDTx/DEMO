import { SparkplugMessage } from "./SparkplugMessage";
import type { Reader } from "protobufjs";
import { SparkplugNodeMessage } from "./SparkplugNodeMessage";
import { SparkplugDeviceMessage } from "./SparkplugDeviceMessage";

export class SparkplugMessageBuilder {
  static isNode(topic: string): boolean {
    return topic.split("/").length === 4;
  }

  static build(
    topic: string,
    encodedPayload: Uint8Array | Reader
  ): SparkplugMessage {
    if (this.isNode(topic)) {
      return new SparkplugNodeMessage(topic, encodedPayload);
    } else {
      return new SparkplugDeviceMessage(topic, encodedPayload);
    }
  }
}
