import { getNodeId } from "./Helpers";
import { SparkplugMessage } from "./SparkplugMessage";
import type { Reader } from 'protobufjs';

export class SparkplugNodeMessage extends SparkplugMessage {
    id: string;
    name: string;

    constructor(topic: string, encodedPayload: Uint8Array | Reader) {
        super(topic, encodedPayload);
        const topicParts = topic.split('/');
        this.id = getNodeId(topicParts[3], topicParts[1]);
        this.name = topicParts[3];
    }
}
