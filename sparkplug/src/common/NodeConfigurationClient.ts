import { NodeConfigurationConnector } from "./NodeConfigurationConnector";

export interface NodeConfigurationClient {
    type: string;
    connectors: NodeConfigurationConnector[];
}