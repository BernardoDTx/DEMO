import { TypeStr, UDataSet, UTemplate } from "sparkplug-payload/lib/sparkplugbpayload";
import { DittoCommand } from "./DittoCommand";

export class DittoFeatureProperty {
    name?: string;
    value?: Record<string, DittoFeatureProperty> | number | string | boolean | Long | Uint8Array | UDataSet | UTemplate | null;
    valuetype?: TypeStr;
    alias?: number;
    commands?: Record<string, DittoCommand>;
    timestamp?: number;
    isCommand?: boolean;
    extendedProps?: Record<string, any>;

    constructor(name: string, value: Record<string, DittoFeatureProperty> | number | string | boolean | Uint8Array | Long | UDataSet | UTemplate | null) {
        this.name = name;

        this.value = value;
    }
}