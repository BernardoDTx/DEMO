import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { IToSparkplugDittoMessageConverter } from "./IToSparkplugDittoMessageConverter";
import { SparkplugMessage } from "../../common/SparkplugMessage";
import { SparkplugDeviceMessage } from "../../common/SparkplugDeviceMessage";
import { getThingId } from "../../common/Helpers";
import { SparkplugToDittoBaseConverter } from "./SparkplugToDittoBaseConverter";
import { DittoAttributeHelpers } from "../helpers/DittoAttributeHelpers";
import { BaseFeatureNames, MESSAGE_TYPE_DITTO_ACTION, MESSAGE_TYPE_FROM_DEVICE_CONNECTION_STATUS_PROPERTIES } from "../Constants";
import { DittoFeatureHelpers } from "../helpers/DittoFeatureHelpers";
import { DEVICE_TYPE, DEVICE_TYPE_KEY, MESSAGE_TYPE , MESSAGE_TYPE_TOPIC_TYPE} from "../../common/Constants";
import { deleteProperty } from "../utils";

export class SparkplugDeviceToDittoConverter
  extends SparkplugToDittoBaseConverter
  implements IToSparkplugDittoMessageConverter
{
  public getMessages(message: SparkplugMessage): DittoProtocolMessage[] {
    let dittoMessages: DittoProtocolMessage[] = [];

    if (message instanceof SparkplugDeviceMessage) {
      dittoMessages = dittoMessages.concat(this.getDeviceDittoMessage(message));
    }

    return dittoMessages;
  }

  private getDeviceDittoMessage(
    sparkplugMessage: SparkplugDeviceMessage
  ): DittoProtocolMessage[] {
    if (sparkplugMessage.payload == null) {
      throw new Error("Payload is null");
    }

    const isBirth = sparkplugMessage.topic.indexOf(MESSAGE_TYPE_TOPIC_TYPE[MESSAGE_TYPE.CREATE_DEVICE], 0) !== -1;
    const group = sparkplugMessage.group;
    const isDevice = true;
    const [metricsFeatures, extraProps, metricNames] = super.getFeatures(sparkplugMessage.payload, isDevice);
    const namespace = group.split(":")[0];
    const node = getThingId(namespace, sparkplugMessage.node);

    const deviceType = extraProps[DEVICE_TYPE_KEY] ?? DEVICE_TYPE;
    const extraProperties = deleteProperty(extraProps, DEVICE_TYPE_KEY);

    const attributes = DittoAttributeHelpers.getDeviceAttributes(
      sparkplugMessage.name,
      node,
      sparkplugMessage.nodeName,
      group,
      metricNames,
      deviceType,
      extraProperties,
      isBirth
    );

    const dittoWithAttributesMessage =
      DittoAttributeHelpers.buildDittoProtocolWithAttributesCommandMessage(
        namespace,
        sparkplugMessage.id,
        attributes
      );

    const dittoAction = MESSAGE_TYPE_DITTO_ACTION[sparkplugMessage.messageType];

    if(dittoAction === ""){
      return [dittoWithAttributesMessage];
    }

    const connectionStatusProperties = MESSAGE_TYPE_FROM_DEVICE_CONNECTION_STATUS_PROPERTIES[sparkplugMessage.messageType];
    metricsFeatures[BaseFeatureNames.CONNECTION_STATUS] = this.getConnectionStatus(sparkplugMessage,connectionStatusProperties);

    const dittoFeaturesMessage = DittoFeatureHelpers.buildDittoProtocolFeatureCommandMessage(
      namespace,
      sparkplugMessage.id,
      metricsFeatures,
      dittoAction,
      BaseFeatureNames.METRICS
    );

    if (sparkplugMessage.messageType === MESSAGE_TYPE.CREATE_DEVICE) {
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
}
