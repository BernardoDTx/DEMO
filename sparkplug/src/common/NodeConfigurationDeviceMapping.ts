interface TransformExpression {
    read?: string;
    write?: string;
}

type Permission = "read-only" | "write-only" | "read-write";

export interface NodeConfigurationDeviceMapping {
    metric_id: string;
    register_address: number;
    register_width: number;
    register_type: string;
    transform_expression: TransformExpression;
    permission: Permission;
}