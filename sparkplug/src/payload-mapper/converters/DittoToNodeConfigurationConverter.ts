import { NodeConfiguration } from "../../common/NodeConfiguration";
import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { BaseFeatureNames } from "../Constants";

export class DittoToNodeConfigurationConverter {
    public getMessage(message: DittoProtocolMessage): NodeConfiguration | undefined {
        const nodeId = message.extra.attributes.protocol.node;

        const jsonFeaturePointer = message.path.replace("/inbox/messages/", "");

        const commandFeaturePathParts = jsonFeaturePointer.split("/");
        const featureName = commandFeaturePathParts.shift() as string;
    
        if(featureName !== BaseFeatureNames.NODE_CONFIGURATION){
          return;
        }
        
        const configuration : NodeConfiguration = {
            edge_node_id: nodeId,
            group_id: message.extra!.attributes.protocol!.group,
            clients: message.value.clients,
            metrics: message.value.metrics
        }
    
        return configuration;
      }
    
}