import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { SparkplugNodeMessage } from "../../common/SparkplugNodeMessage";
import { SparkplugMessage } from "../../common/SparkplugMessage";
import { SparkplugDeviceMessage } from "../../common/SparkplugDeviceMessage";
import { SparkplugToDittoBaseConverter } from "./SparkplugToDittoBaseConverter";
import { IToSparkplugDittoMessageConverter } from "./IToSparkplugDittoMessageConverter";
import { DittoAttributeHelpers } from "../helpers/DittoAttributeHelpers";
import { BaseFeatureNames, MESSAGE_TYPE_DITTO_ACTION, MESSAGE_TYPE_FROM_NODE_CONNECTION_STATUS_PROPERTIES, MetricFeatureNames } from "../Constants";
import { DittoFeatureHelpers } from "../helpers/DittoFeatureHelpers";
import { DittoFeatureProperty } from "../../ditto/DittoFeatureProperty";
import { MESSAGE_TYPE_TOPIC_TYPE, MESSAGE_TYPE } from "../../common/Constants";

export class SparkplugNodeToDittoConverter
  extends SparkplugToDittoBaseConverter
  implements IToSparkplugDittoMessageConverter
{
  public getMessages(message: SparkplugMessage): DittoProtocolMessage[] {
    let dittoMessages: DittoProtocolMessage[] = [];

    if (message instanceof SparkplugDeviceMessage) {
      dittoMessages = dittoMessages.concat(
        this.getNodeDittoMessageFromSparkplugDeviceMessage(message)
      );
    } else if (message instanceof SparkplugNodeMessage) {
      dittoMessages = dittoMessages.concat(this.getNodeDittoMessages(message));
    }

    return dittoMessages;
  }

  private getNodeDittoMessageFromSparkplugDeviceMessage(
    sparkplugMessage: SparkplugDeviceMessage
  ): DittoProtocolMessage[] {
    if (sparkplugMessage.payload == null) {
      throw new Error("Payload is null");
    }

    const group = sparkplugMessage.group;
    const namespace = group.split(":")[0];

    const attributes = DittoAttributeHelpers.getNodeAttributes(
      sparkplugMessage.nodeName,
      group
    );
    const dittoWithAttributesMessage =
      DittoAttributeHelpers.buildDittoProtocolWithAttributesCommandMessage(
        namespace,
        sparkplugMessage.node,
        attributes
      );

    const features: Record<string, DittoFeatureProperty> = {}
    const seqFeature = this.getSeqFeature(sparkplugMessage);

    if(seqFeature !== null) {
      features.seq = seqFeature;
    }

    const connectionStatusProperties = MESSAGE_TYPE_FROM_NODE_CONNECTION_STATUS_PROPERTIES[sparkplugMessage.messageType];
    features[BaseFeatureNames.CONNECTION_STATUS] = this.getConnectionStatus(sparkplugMessage,connectionStatusProperties);
    
    const dittoFeaturesMessage = DittoFeatureHelpers.buildDittoProtocolFeatureCommandMessage(
      namespace,
      sparkplugMessage.node,
      features,
      "merge",
      BaseFeatureNames.METRICS
    );

    return [dittoWithAttributesMessage, dittoFeaturesMessage];
  }

  private getNodeDittoMessages(
    sparkplugMessage: SparkplugNodeMessage
  ): DittoProtocolMessage[] {
    if (sparkplugMessage.payload == null) {
      throw new Error("Payload is null");
    }

    const isBirth = sparkplugMessage.topic.indexOf(MESSAGE_TYPE_TOPIC_TYPE[MESSAGE_TYPE.CREATE_NODE], 0) !== -1;
    const group = sparkplugMessage.group;
    const namespace = group.split(":")[0];

    const attributes = DittoAttributeHelpers.getNodeAttributes(
      sparkplugMessage.name,
      group,
      isBirth
    );
    const dittoWithAttributesMessage =
      DittoAttributeHelpers.buildDittoProtocolWithAttributesCommandMessage(
        namespace,
        sparkplugMessage.id,
        attributes
      );
    const dittoAction = MESSAGE_TYPE_DITTO_ACTION[sparkplugMessage.messageType];

    if (dittoAction === "") {
      return [dittoWithAttributesMessage];
    }

    const [metricsFeatures, _, metricNames] = super.getFeatures(sparkplugMessage.payload);
    const connectionStatusProperties = MESSAGE_TYPE_FROM_NODE_CONNECTION_STATUS_PROPERTIES[sparkplugMessage.messageType];
    metricsFeatures[BaseFeatureNames.CONNECTION_STATUS] = this.getConnectionStatus(sparkplugMessage,connectionStatusProperties);

    const dittoFeaturesMessage =
      DittoFeatureHelpers.buildDittoProtocolFeatureCommandMessage(
        namespace,
        sparkplugMessage.id,
        metricsFeatures,
        dittoAction,
        BaseFeatureNames.METRICS
          );

      if (sparkplugMessage.messageType === MESSAGE_TYPE.CREATE_NODE) {
          const dittoWithSpecialAttributesMessage =
            DittoAttributeHelpers.buildDittoProtocolWithSpecialAttributesCommandMessage(
                namespace,
                sparkplugMessage.id,
                metricNames
            );

          return [dittoWithAttributesMessage, dittoWithSpecialAttributesMessage, dittoFeaturesMessage];
      }

    return [dittoWithAttributesMessage, dittoFeaturesMessage];
  }

  private getSeqFeature(
    sparkplugMessage: SparkplugMessage
  ) : DittoFeatureProperty | null {
    if (sparkplugMessage?.payload?.seq !== undefined) {
      return {
        name: MetricFeatureNames.SEQ,
        value: parseInt(`${sparkplugMessage.payload.seq}`),
        timestamp: parseInt(
          sparkplugMessage.payload.timestamp?.toString() ?? `${Date.now()}`
        ),
      };
    }
    else {
      return null;
    }
  }
}
