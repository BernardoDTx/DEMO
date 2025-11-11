import { get } from "sparkplug-payload";

var sparkplug = get("spBv1.0");

export abstract class SparkplugCommand {
  group: string;
  node: string;
  payload: Object;

  constructor(group: string, node: string, payload: Object) {
    this.group = group;
    this.node = node;
    this.payload = payload;
  }

  getEncodedPayload(){
    return sparkplug?.encodePayload(this.payload);
  }

  abstract getTopic(): string;
}
