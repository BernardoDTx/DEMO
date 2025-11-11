import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { NodeConfiguration } from "../../common/NodeConfiguration";
import { getNodeId } from "../../common/Helpers";
import { DittoAttributeHelpers } from "../helpers/DittoAttributeHelpers";
import { DittoFeatureHelpers } from "../helpers/DittoFeatureHelpers";
import { BaseFeatureNames } from "../Constants";

export class NodeConfigurationToDittoConverter {
  public getMessages(message: NodeConfiguration): DittoProtocolMessage[] {
    const thingName = getNodeId(message.edge_node_id, message.group_id);
    const namespace = message.group_id.split(":")[0];
    const attributes = DittoAttributeHelpers.getNodeAttributes(
      message.edge_node_id,
      message.group_id
    );
    const attributesMessage =
      DittoAttributeHelpers.buildDittoProtocolWithAttributesCommandMessage(
        namespace,
        thingName,
        attributes
      );

    const { metrics, clients } = message;
    const dittoFeaturesMessage =
      DittoFeatureHelpers.buildDittoProtocolFeatureCommandMessage(
        namespace,
        thingName,
        {
          metrics,
          clients,
          commands: {
            update: {
              path: 'nodeConfiguration/update',
              name: "Apply updates to Node Configuration"
            },
          },
        },
        "modify",
        BaseFeatureNames.NODE_CONFIGURATION
      );

    return [attributesMessage, dittoFeaturesMessage];
  }
}
