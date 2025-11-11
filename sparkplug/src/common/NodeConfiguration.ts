import { NodeConfigurationClient } from "./NodeConfigurationClient";
import { NodeConfigurationMetric } from "./NodeConfigurationMetric";

export interface NodeConfiguration {
    edge_node_id: string;
    group_id: string;
    metrics: NodeConfigurationMetric[];
    clients: NodeConfigurationClient[];
}