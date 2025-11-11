import { SparkplugCommand } from "./SparkplugCommand";

export class SparkplugDeviceCommand extends SparkplugCommand {
  name: string;

  constructor(group: string, node: string, name: string, payload: Object) {
    super(group, node, payload);
    this.name = name;
  }

  getTopic(): string {
    return `spBv1.0/${this.group}/DCMD/${this.node}/${this.name}`;
  }
}
