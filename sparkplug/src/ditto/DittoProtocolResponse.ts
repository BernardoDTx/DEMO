import { DittoProtocolHeaders } from "./DittoProtocolHeaders";
import { DittoProtocolMessage } from "./DittoProtocolMessage";

export class DittoResponse extends DittoProtocolMessage {
    status: number;

    constructor(topic: string, headers: DittoProtocolHeaders, path: string, value: object, status: number) {
        super(topic, headers, path, value);
        this.status = status;
    }
    
}