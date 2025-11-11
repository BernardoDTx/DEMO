export class DittoAttributeProperties {
    name: string;
    deviceType: string;
    description: string;
    tags: string[];
    groups: string[];
    metricNames: string[] | undefined;
    metricsCount: number | undefined;
    extraProps?: Record<string, any>;

    constructor(name: string, metricNames: string[], deviceType: string, extraProps?: Record<string, any>, isBirth?: boolean) {
        this.name = capitalizeFirstLetter(name);
        this.deviceType = deviceType;
        this.description = "Description";
        this.tags = [];
        this.groups = [];
        if (!isBirth) {
            this.metricNames = metricNames ?? [];
            this.metricsCount = metricNames.length ?? 0;
        }
        this.extraProps = extraProps;
    }
}

function capitalizeFirstLetter(str: string): string {
    if (str.length === 0) return str;
    return str.charAt(0).toUpperCase() + str.slice(1);
}