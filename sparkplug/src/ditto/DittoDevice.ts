import { DittoAttributes } from "./DittoAttributes";
import { DittoFeature } from "./DittoFeature";

export class DittoDevice {
    thingId: string;
    policyId: string;
    attributes: DittoAttributes;
    features: Record<string, DittoFeature>;
    
    constructor(thingId: string, policyId: string, attributes: DittoAttributes, features: Record<string, DittoFeature>) {
        this.thingId = thingId;
        this.policyId = policyId;
        this.attributes = attributes;
        this.features = features;
    }
}