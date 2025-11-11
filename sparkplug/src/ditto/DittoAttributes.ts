import { DEVICE_TYPE } from "../common/Constants";
import { DittoAttributeProperties } from "./DittoAttributeProperties";
import { DittoAttributeProtocol } from "./DittoAttributeProtocol";
import { DittoAttributeResource } from "./DittoAttributeResource";

export class DittoAttributes {
    properties: DittoAttributeProperties;
    resource: DittoAttributeResource
    protocol: DittoAttributeProtocol;
    referenceKeys: string[];
    references: Record<string, string>;
    healthStatus: Record<string, any> | undefined;

    constructor(name: string, protocol: DittoAttributeProtocol, referenceKeys: string[], references: Record<string, string>, metricNames: string[], deviceType: string, extraProps?: Record<string, any>, isBirth?: boolean) {
        this.properties = new DittoAttributeProperties(name, metricNames, deviceType, extraProps, isBirth);
        this.resource = new DittoAttributeResource(generateRandomId(), DEVICE_TYPE);
        this.protocol = protocol;
        this.referenceKeys = referenceKeys;
        this.references = references;

        if(!isBirth) {
            this.healthStatus = {
                healthy: true
            };
        }
    }
}

function generateRandomId() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function(c) {
      const r = Math.random() * 16 | 0;
      const v = c === 'x' ? r : (r & 0x3 | 0x8);
      return v.toString(16);
    });
  }