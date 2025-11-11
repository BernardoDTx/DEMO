import { TypeStr, UPropertyValue } from "sparkplug-payload/lib/sparkplugbpayload";

export interface NodeConfigurationMetric {
    id: string;
    name: string;
    datatype: TypeStr;
    metadata: any;
    properties: Record<string, UPropertyValue>;
}   