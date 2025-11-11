import { UMetric, UPayload } from "sparkplug-payload/lib/sparkplugbpayload";
import { DittoFeatureProperty } from "../../ditto/DittoFeatureProperty";
import { convertValue, deepMerge } from "../../common/Helpers";
import { DEVICE_PROPERTIES } from "../../common/Constants";
import {
  commandMetricsPrefix,
  DEVICE_CONTROL_METRIC,
  METRIC_DATA_TYPE,
  METRIC_PERMISSION_TYPE,
} from "../../common/Constants";
import { DittoCommand } from "../../ditto/DittoCommand";
import { SparkplugMessage } from "../../common/SparkplugMessage";
import { MetricFeatureNames } from "../Constants";
import { deleteProperty } from "../utils";

export abstract class SparkplugToDittoBaseConverter {
  protected getFeatures(
    payload: UPayload,
    isDevice: boolean = false
  ): [Record<string, DittoFeatureProperty>, Record<string, any>, string[]] {
    const metrics = payload.metrics ?? [];
    const features: Record<string, DittoFeatureProperty> = {};
    let metricNames: string[] = [];
    let extraProps: Record<string, any> = {};

    metrics.forEach((metric: UMetric): void => {
      if (metric.name?.startsWith(DEVICE_PROPERTIES)) {
        extraProps[metric.name.replace(DEVICE_PROPERTIES, "")] = metric.value;
        return;
      }

      this.addFeatureValue(metric, payload, features, metricNames);
    });

    if (isDevice && !metricNames.includes(DEVICE_CONTROL_METRIC)) {
      var metric: UMetric = {
        name: DEVICE_CONTROL_METRIC,
        type: "Boolean",
        value: false,
      };

      this.addFeatureValue(metric, payload, features, metricNames);
    }

    metricNames = metricNames.filter((name) => name !== DEVICE_CONTROL_METRIC);

    return [features, extraProps, metricNames];
  }

  protected getConnectionStatus(
    sparkplugMessage: SparkplugMessage,
    connectionStatusProperties: string[]
  ): DittoFeatureProperty {
    const connectionStatus: Record<string, DittoFeatureProperty> = {};

    connectionStatusProperties.map((property) => {
      connectionStatus[property] = {
        name: property,
        timestamp: parseInt(
          sparkplugMessage.payload?.timestamp?.toString() ?? `${Date.now()}`
        ),
      };
    });

    return {
      name: MetricFeatureNames.CONNECTION_STATUS,
      value: connectionStatus,
    };
  }

  private addFeatureValue(
    metric: UMetric,
    payload: UPayload,
    features: Record<string, DittoFeatureProperty>,
    metricNames: string[]
  ): void {
    if (metric.isHistorical || metric.isTransient) {
      return;
    }

    if (metric.name != null && metric.name != undefined) {
      metricNames.push(metric.name);
    }

    if (
      metric.alias != null &&
      metric.alias != undefined &&
      (metric.name == null || metric.name != DEVICE_CONTROL_METRIC)
    ) {
      this.addAliasValue(metric, payload, features);
    } else {
      const folderParts: string[] = metric.name?.split("/") ?? [];

      if (folderParts.length === 0) {
        return;
      }

      this.addFeatureStructure(metric, folderParts, payload, features);
    }
  }

  private addAliasValue(
    metric: UMetric,
    payload: UPayload,
    features: Record<string, DittoFeatureProperty>
  ) {
    var extendedProps = deleteProperty(metric.properties, "permission");
    const isCommand = this.isCommandMetric(metric);
    const aliasStr = metric.alias?.toString() ?? "-1";
    if (features[aliasStr] == null) {
      features[aliasStr] = {
        name: metric?.name ?? undefined,
        value: convertValue(metric),
        valuetype: metric.type,
        alias: parseInt(metric.alias?.toString() ?? "-1"),
        timestamp: parseInt(
          metric.timestamp?.toString() ??
            payload.timestamp?.toString() ??
            `${Date.now()}`
        ),
        isCommand: isCommand,
        extendedProps: extendedProps,
      };

      if (isCommand) {
        features[aliasStr].commands = this.getCommands(metric);
      }
    }
  }

  private addFeatureStructure(
    metric: UMetric,
    folderParts: string[],
    payload: UPayload,
    features: Record<string, DittoFeatureProperty>
  ) {
    if (features[folderParts[0]] == null) {
      features[folderParts[0]] = this.addFeaturePropertyStructure(
        metric,
        payload,
        folderParts
      );
    } else {
      deepMerge(
        features[folderParts[0]],
        this.addFeaturePropertyStructure(metric, payload, folderParts)
      );
    }

    return;
  }

  private addFeaturePropertyStructure(
    metric: UMetric,
    payload: UPayload,
    folderParts: string[]
  ): DittoFeatureProperty {
    let featureProperty: DittoFeatureProperty;

    if (folderParts.length === 1) {
      featureProperty = new DittoFeatureProperty(
        folderParts[0],
        metric.isNull ? null : convertValue(metric)
      );

      featureProperty.valuetype = metric.type;

      featureProperty.timestamp = parseInt(
        metric.timestamp?.toString() ??
          payload.timestamp?.toString() ??
          `${Date.now()}`
      );

      if (this.isCommandMetric(metric)) {
        featureProperty.commands = this.getCommands(metric);
      }

      if (metric.properties !== null) {
        featureProperty.extendedProps = metric.properties;
      }
      return featureProperty;
    } else {
      const folderPart = folderParts.shift() as string;

      featureProperty = new DittoFeatureProperty(folderPart, {});
      (featureProperty.value as Record<string, DittoFeatureProperty>)[
        folderParts[0]
      ] = this.addFeaturePropertyStructure(metric, payload, folderParts);
    }

    return featureProperty;
  }

  private isCommandMetric(metric: UMetric): boolean | undefined {
    const permission = metric.properties?.permission?.value;

    if (
      permission === METRIC_PERMISSION_TYPE.READ_WRITE ||
      permission === METRIC_PERMISSION_TYPE.WRITE
    ) {
      return true;
    }

    if (permission === METRIC_PERMISSION_TYPE.READ) {
      return false;
    }

    return (
      commandMetricsPrefix.some((prefix) => metric.name?.startsWith(prefix)) ||
      undefined
    );
  }

  private getCommands(metric: UMetric): Record<string, DittoCommand> {
    return {
      set: {
        protocol: {
          path: metric?.name ?? "",
          datatype: metric.type,
        },
        name: "Set",
        argumentSchema: {
          type: "object",
          properties: {
            value: {
              title: "Value",
              type: METRIC_DATA_TYPE[metric.type],
            },
          },
        },
      },
    };
  }
}
