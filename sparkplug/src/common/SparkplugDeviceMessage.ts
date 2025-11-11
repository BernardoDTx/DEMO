import { Reader } from 'protobufjs';
import { SparkplugMessage } from './SparkplugMessage';
import { getDeviceId, getNodeId } from './Helpers';

export class SparkplugDeviceMessage extends SparkplugMessage {
    id: string;
    name: string;
    nodeName: string;
    node: string;

    constructor(topic: string, encodedPayload: Uint8Array | Reader) {
        super(topic, encodedPayload);
        const topicParts = topic.split('/').map(part => part.trim());
        this.node = getNodeId(topicParts[3], topicParts[1]);
        this.id = getDeviceId(topicParts[4], this.node);
        this.name = topicParts[4];
        this.nodeName = topicParts[3];
    }
}
