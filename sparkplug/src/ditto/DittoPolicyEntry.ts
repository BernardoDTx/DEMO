import { DittoPolicyResource } from "./DittoPolicyResource";
import { DittoPolicySubject } from "./DittoPolicySubject";

export class DittoPolicyEntry {
    subjects: Record<string, DittoPolicySubject>;
    resources: Record<string, DittoPolicyResource>;
    
    constructor(subjects: Record<string, DittoPolicySubject>, resources: Record<string, DittoPolicyResource>) {
        this.subjects = subjects;
        this.resources = resources
    }
}