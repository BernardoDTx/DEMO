import { NodeConfigurationDeviceMapping } from "./NodeConfigurationDeviceMapping";

export interface NodeConfigurationDevice {
    device_id: string;
    slave_id: number;
    polling_frequency: number;
    mappings: NodeConfigurationDeviceMapping[];
}