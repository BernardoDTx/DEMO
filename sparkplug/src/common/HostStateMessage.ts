export class HostStateMessage {
    timestamp: number;
    online: boolean;
    host: string;

    constructor(
        timestamp: number,
        online: boolean,
        host: string
    ) {
        this.timestamp = timestamp;
        this.online = online;
        this.host = host;
    }

    getTopic(): string{
        return 'spBv1.0/STATE/' + this.host;
    }

    getPayload(): Buffer{
        return Buffer.from(JSON.stringify({ "online": this.online, "timestamp": this.timestamp }));
    }
}