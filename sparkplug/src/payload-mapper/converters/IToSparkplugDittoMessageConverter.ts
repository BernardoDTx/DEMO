import { SparkplugMessage } from "../../common/SparkplugMessage"
import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage"

export interface IToSparkplugDittoMessageConverter {
    getMessages(message: SparkplugMessage): DittoProtocolMessage[];
}