import { JSONSchema4 } from "json-schema";
import { DittoFeatureProtocol } from "./DittoFeatureProtocol";

export class DittoCommand {
    protocol?: DittoFeatureProtocol;
    name: string;
    argumentSchema: JSONSchema4;

    constructor(protocol: DittoFeatureProtocol, name: string, argumentSchema: JSONSchema4) {
        this.protocol = protocol;
        this.name = name;
        this.argumentSchema = argumentSchema;
    }
}