import { SparkplugCommand } from "./SparkplugCommand";

export class SparkplugNodeCommand extends SparkplugCommand {
  constructor(group: string, node: string, payload: Object) {
    super(group, node, payload);
  }

  getTopic(): string {
    return `spBv1.0/${this.group}/NCMD/${this.node}`;
  }
}
