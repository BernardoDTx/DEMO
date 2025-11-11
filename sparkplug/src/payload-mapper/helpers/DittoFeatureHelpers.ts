import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { DittoHeaderHelpers } from "./DittoHeaderHelpers";
import { DittoTopicHelpers } from "./DittoTopicHelpers";

export class DittoFeatureHelpers {
  public static buildDittoProtocolFeatureCommandMessage(
    namespace: string,
    thingName: string,
    featureProperties: any,
    dittoAction: string,
    featureName: string
  ): DittoProtocolMessage {
    const dittoTopic = DittoTopicHelpers.getThingTopic(
      namespace,
      thingName,
      "twin",
      "commands",
      dittoAction
    );
    const dittoHeaders = DittoHeaderHelpers.getHeaders("commands", dittoAction);

    return new DittoProtocolMessage(
      dittoTopic,
      dittoHeaders,
      `/features/${featureName}`,
      {
        properties : featureProperties
      }
    );
  }
}
