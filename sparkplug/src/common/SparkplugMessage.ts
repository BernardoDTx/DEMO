import type { Reader } from "protobufjs";
import {
  commandMetricsPrefix,
  MESSAGE_TYPE,
  propertiesMetricsPrefix,
  TOPIC_TYPE_MESSAGE_TYPE,
} from "./Constants";
import { get } from "sparkplug-payload";
import { UMetric, UPayload } from "sparkplug-payload/lib/sparkplugbpayload";
import { getNodeId } from "./Helpers";

var sparkplug = get("spBv1.0");

export abstract class SparkplugMessage {
  group: string;
  topic: string;
  payload: UPayload | null = null;
  abstract id: string;
  abstract name: string;
  nodeId: string;
  messageType: MESSAGE_TYPE;

  constructor(topic: string, encodedPayload: Uint8Array | Reader) {
    this.topic = topic;
    const topicParts = topic.split("/");
    this.group = topicParts[1];

    if (topicParts[2] in TOPIC_TYPE_MESSAGE_TYPE) {
      this.messageType = TOPIC_TYPE_MESSAGE_TYPE[topicParts[2]];
      this.payload = sparkplug!.decodePayload(encodedPayload);
    } else {
      this.messageType = MESSAGE_TYPE.UNKNOWN;
    }

    this.nodeId = getNodeId(topicParts[3], topicParts[1])
  }

  isDataMessage = () => {
    const dataMessageTypes = [
      MESSAGE_TYPE.CREATE_DEVICE,
      MESSAGE_TYPE.CREATE_NODE,
      MESSAGE_TYPE.DATA_DEVICE,
      MESSAGE_TYPE.DATA_NODE,
    ];

    return dataMessageTypes.includes(this.messageType);
  };

  getReadOnlyMetrics(): UMetric[] {
    return (
      this.payload?.metrics?.filter(
        (metric) =>
          !commandMetricsPrefix.some((prefix) =>
            metric.name?.startsWith(prefix)
          )
      ) ?? []
    );
  }

  getPropertyMetrics(): UMetric[] {
    return (
      this.payload?.metrics?.filter(
        (metric) =>
          !propertiesMetricsPrefix.some((prefix) =>
            metric.name?.startsWith(prefix)
          )
      ) ?? []
    );
  }

  getCommandMetrics(): UMetric[] {
    return (
      this.payload?.metrics?.filter((metric) =>
        commandMetricsPrefix.some((prefix) => metric.name?.startsWith(prefix))
      ) ?? []
    );
  }
}
