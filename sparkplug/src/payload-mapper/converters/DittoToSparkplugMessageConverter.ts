import { SparkplugCommand } from "../../common/SparkplugCommand";
import { SparkplugDeviceCommand } from "../../common/SparkplugDeviceCommand";
import { SparkplugNodeCommand } from "../../common/SparkplugNodeCommand";
import { DittoCommand } from "../../ditto/DittoCommand";
import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { BaseFeatureNames } from "../Constants";

export class DittoToSparkplugMessageConverter {
  public getMessage(message: DittoProtocolMessage): SparkplugCommand | undefined {
    const timestamp = Date.now();

    let command: SparkplugCommand;
    const jsonFeaturePointer = message.path.replace("/inbox/messages/", "");

    const commandFeaturePathParts = jsonFeaturePointer.split("/");
    const featureName = commandFeaturePathParts.shift() as string;

    if(featureName !== BaseFeatureNames.METRICS){
      return;
    }

    const commandProperties = this.getCommandProperties(message.extra.features[featureName], commandFeaturePathParts);
    const cmdPrefix = message.extra.attributes.protocol?.cmdPrefix;
    let metricName = commandProperties?.protocol?.path;

    if (metricName === undefined || commandProperties?.protocol?.datatype === undefined){
        return;
    }
    else if (cmdPrefix && cmdPrefix !== "") {
      metricName = `${cmdPrefix} - ${metricName}`;
    }


    if (message.isNodeFromExtra()) {
      command = new SparkplugNodeCommand(
        message.extra!.attributes.protocol!.group,
        message.extra!.attributes.protocol!.node,
        {
          timestamp,
          metrics: [
            {
              name: metricName,
              type: commandProperties?.protocol.datatype,
              value: message.value.value,
            },
          ],
        }
      );
    } else {
      command = new SparkplugDeviceCommand(
        message.extra!.attributes.protocol!.group,
        message.extra!.attributes.protocol!.node,
        message.extra!.attributes.protocol!.device,
        {
          timestamp,
          metrics: [
            {
              name: metricName,
              type: commandProperties?.protocol.datatype,
              value: message.value.value,
            },
          ],
        }
      );
    }

    return command;
  }

  private getCommandProperties(jsonObject: any, jsonPointerParts: string[]): DittoCommand | undefined {
    if(jsonPointerParts.length === 0){
        return;
    }

    const currentPointer = jsonPointerParts.shift() as string;

    if(currentPointer === "commands" && jsonObject.commands && jsonPointerParts.length === 1){
        const commandName = jsonPointerParts.shift() as string;
        return jsonObject.commands[commandName];
    }
    
    if(jsonObject && jsonObject[currentPointer]){
        return this.getCommandProperties(jsonObject[currentPointer], jsonPointerParts);
    }
  }
  
}
