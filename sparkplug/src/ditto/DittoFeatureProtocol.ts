import { TypeStr } from "sparkplug-payload/lib/sparkplugbpayload";

export class DittoFeatureProtocol {
    datatype: TypeStr;
    path: string;

    constructor(datatype: TypeStr, path: string) {
        this.datatype = datatype;
        this.path = path;
    }
}