export class DittoAttributeProtocol {
    type: "sparkplug";
    deviceType: "device" | "node";
    group: string;
    node: string;
    device?: string;
    cmdPrefix?: string;

    constructor(deviceType: "device" | "node", group: string, node: string, device?: string, cmdPrefix?: string) {
        this.type = "sparkplug";
        this.deviceType = deviceType;
        this.group = group;
        this.node = node;
        this.device = device;
        this.cmdPrefix = cmdPrefix;
    }
}