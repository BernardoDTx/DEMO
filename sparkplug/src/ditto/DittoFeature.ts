import { DittoFeatureProperty } from "./DittoFeatureProperty";

export class DittoFeature {
    properties: Record<string, DittoFeatureProperty> | null;
    desiredProperties?: Record<string, DittoFeatureProperty> | null;

    constructor(properties: Record<string, DittoFeatureProperty>, desiredProperties?: Record<string, DittoFeatureProperty>) {
        this.properties = properties;
        this.desiredProperties = desiredProperties;
    }
}