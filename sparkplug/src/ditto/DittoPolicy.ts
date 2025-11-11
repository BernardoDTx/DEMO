import { DittoPolicyEntry } from "./DittoPolicyEntry";

export class DittoPolicy {
    policyId: string;
    entries: Record<string, DittoPolicyEntry>;
    
    constructor(policyId: string, entries: Record<string, DittoPolicyEntry>) {
        this.policyId = policyId;
        this.entries = entries;
    }
}