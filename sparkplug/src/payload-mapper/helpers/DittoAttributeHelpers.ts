import { POLICY_ID, PROTOCOL_NAME_KEY } from "../../common/Constants";
import { getThingId } from "../../common/Helpers";
import { DittoAttributeProtocol } from "../../ditto/DittoAttributeProtocol";
import { DittoAttributes } from "../../ditto/DittoAttributes";
import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { DittoHeaderHelpers } from "./DittoHeaderHelpers";
import { DittoTopicHelpers } from "./DittoTopicHelpers";
import { deleteProperty } from "../utils";

export class DittoAttributeHelpers {
  public static buildDittoProtocolWithAttributesCommandMessage(
    namespace: string,
    thingName: string,
    attributes: DittoAttributes
  ): DittoProtocolMessage {
    const dittoTopic = DittoTopicHelpers.getThingTopic(
      namespace,
      thingName,
      "twin",
      "commands",
      "merge"
    );
    const dittoHeaders =  DittoHeaderHelpers.getHeaders("commands", "merge", undefined, true);

    const thingId = getThingId(namespace, thingName);
    const policyId = POLICY_ID;

    return new DittoProtocolMessage(dittoTopic, dittoHeaders, "/", {
      thingId,
      policyId,
      attributes,
    });
  }

  public static buildDittoProtocolWithSpecialAttributesCommandMessage(
    namespace: string,
    thingName: string,
    metricNames: string[],
  ): DittoProtocolMessage {
    const dittoTopic = DittoTopicHelpers.getThingTopic(
      namespace,
      thingName,
      "twin",
      "commands",
      "merge"
    );
    const dittoHeaders =  DittoHeaderHelpers.getHeaders("commands", "merge", undefined, undefined, true);

    return new DittoProtocolMessage(dittoTopic, dittoHeaders, "/attributes",
    {
        properties: {
          metricNames: metricNames,
          metricsCount: metricNames.length
        },
        healthStatus: {
            healthy: true,
        }
    });
  }

  public static getNodeAttributes(
    name: string,
    group: string,
    isBirth?: boolean
  ): DittoAttributes {
    return new DittoAttributes(
      name,
      new DittoAttributeProtocol("node", group, name),
      ["node", "parentId"],
      {
        group: group,
        parentId: group,
      },
      [],
      "node",
      undefined,
      isBirth
    );
  }

  public static getDeviceAttributes(
    name: string,
    node: string,
    nodeName: string,
    group: string,
    metricNames: string[],
    deviceType: string,
    extraProps?: Record<string, any>,
    isBirth?: boolean
    ): DittoAttributes {
    let protocol = undefined;
    const type = "device";

    if (extraProps != null && extraProps[PROTOCOL_NAME_KEY] != null) {
      let protocolName = extraProps[PROTOCOL_NAME_KEY];
      protocol = new DittoAttributeProtocol(type, group, nodeName, protocolName, name),
      
      extraProps = deleteProperty(extraProps, PROTOCOL_NAME_KEY);
    }
    else {
      protocol = new DittoAttributeProtocol(type, group, nodeName, name);
    }

    return new DittoAttributes(
      name,
      protocol,
      [type],
      {
        group,
        node,
        parentId: node,
      },
      metricNames,
      deviceType,
      extraProps,
      isBirth
    );
  }
}
