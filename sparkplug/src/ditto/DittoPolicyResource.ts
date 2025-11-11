type PolicyScope = "READ" | "WRITE"; 

export class DittoPolicyResource {
    grant: PolicyScope[];
    revoke: PolicyScope[];
    
    constructor(grant: PolicyScope[], revoke: PolicyScope[]) {
        this.grant = grant;
        this.revoke = revoke;
    }
}