import { UDataSet, UMetric, UTemplate } from "sparkplug-payload/lib/sparkplugbpayload";

export const getThingId = (namespace: string, id: string): string => {
    return `${namespace}:${id}`;
}

export const getNodeId = (node: string, group: string): string => {
    return `${group}:${node}`;
}

export const getDeviceId = (device: string, nodeId: string): string => {
    return `${nodeId}:${device}`;
}

export const getSparkplugId = (namespace: string, thingId: string): string => {
    return thingId.replace(`${namespace}:`, "");
}

export const getMetricIdentifier = (metric: UMetric): string => {
    return `${metric.alias ?? metric.name}`;
}

const isObject = (item: any): boolean =>  {
    return item !== null && typeof item === 'object' && !Array.isArray(item);
}

export const deepMerge = <T extends object>(target: T, ...sources: Array<Partial<T>>): T  => {
    if (!sources.length) return target;
    const source = sources.shift();

    if (isObject(target) && isObject(source)) {
        for (const key in source) {
            if (Object.prototype.hasOwnProperty.call(source, key)) {
                const sourceValue = source[key];
                if (isObject(sourceValue) && isObject(target[key])) {
                    target[key] = deepMerge(target[key] as any, sourceValue as any);
                } else {
                    (target as any)[key] = sourceValue;
                }
            }
        }
    }
    return deepMerge(target, ...sources);
}

export const convertValue = (metric: UMetric): number | string | boolean | Long | Uint8Array | UDataSet | UTemplate | null => { 
    if(metric.isNull || metric.value === null) {
        return null;
    }

    switch (metric.type) {
        case "Int64":
        case "UInt64":
            return parseInt(metric.value!.toString());
        case "Float":
        case "Double":
            return parseFloat(`${metric.value!.toString()}`);
    }

    return metric.value!;
}