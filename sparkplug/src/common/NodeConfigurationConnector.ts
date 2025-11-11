import { NodeConfigurationDevice } from "./NodeConfigurationDevice";

export interface NodeConfigurationConnector {
    type: string;
    host: string;
    tcp_port: string;
    devices: NodeConfigurationDevice[];

}