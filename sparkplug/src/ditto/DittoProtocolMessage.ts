import { TypeStr } from "sparkplug-payload/lib/sparkplugbpayload";
import { DittoDevice } from "./DittoDevice";
import { DittoFeatureProperty } from "./DittoFeatureProperty";
import { DittoProtocolHeaders } from "./DittoProtocolHeaders";

export class DittoProtocolMessage {
  topic: string;
  headers: DittoProtocolHeaders;
  path: string;
  value: any | DittoDevice;
  extra?: any | DittoDevice

  constructor(
    topic: string,
    headers: DittoProtocolHeaders,
    path: string,
    value?: any,
    extra?: DittoDevice
  ) {
    this.topic = topic;
    this.headers = headers;
    this.path = decodeURIComponent(path);
    this.value = value;
    this.extra = extra
  }

  isMetricsInboxMessage(): boolean {
    const pathParts = this.path.split("/");

    return pathParts[1] === "inbox" && pathParts[3] === "metrics";
  }

  isNodeConfigurationInboxMessage(): boolean {
    const pathParts = this.path.split("/");

    return pathParts[1] === "inbox" && pathParts[3] === "nodeConfiguration";
  }
  

  isSparkplugThingFromExtra(): boolean{
    return this.extra?.attributes.protocol.type === "sparkplug";
  }

  isNodeFromExtra(): boolean{
    return this.extra?.attributes.protocol.deviceType === "node";
  }
}
