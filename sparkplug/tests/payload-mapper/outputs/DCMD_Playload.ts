import { UMetric } from "sparkplug-payload/lib/sparkplugbpayload";
import { SparkplugDeviceCommand } from "../../../src/common/SparkplugDeviceCommand";

const metricWithAlias: UMetric = {
  name: 'Temperature',
  type: 'Double',
  value: 22.5
}

const metricWithName: UMetric = {
  name: 'Outputs/Temperature',
  type: 'Double',
  value: 22.5
}

const metricFakeDev: UMetric = {
  name: 'Dev1 - Temperature',
  type: 'Double',
  value: 22.5
}

const spbCommandWithName = new SparkplugDeviceCommand(
    "MyTenant:AssetgroupTest",
    "node1",
    "Dev1",
    {
      metrics: [
        metricWithName
      ],
    }
);

const spbCommandWithAlias = new SparkplugDeviceCommand(
    "MyTenant:AssetgroupTest",
    "node1",
    "Dev1",
    {
      metrics: [
        metricWithAlias
      ],
    }
);

const spbCommandFakeDevice = new SparkplugDeviceCommand(
    "MyTenant:AssetgroupTest",
    "node1",
    "Knx1",
    {
      metrics: [
        metricFakeDev
      ],
    }
);

export {
    spbCommandWithName,
    spbCommandWithAlias,
    spbCommandFakeDevice,
    metricWithName
}