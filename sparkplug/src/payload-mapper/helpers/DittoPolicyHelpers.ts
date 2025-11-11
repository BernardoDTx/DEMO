import { getThingId } from "../../common/Helpers";
import { DittoPolicy } from "../../ditto/DittoPolicy";
import { DittoPolicyEntry } from "../../ditto/DittoPolicyEntry";
import { DittoPolicyResource } from "../../ditto/DittoPolicyResource";
import { DittoPolicySubject } from "../../ditto/DittoPolicySubject";
import { DittoProtocolMessage } from "../../ditto/DittoProtocolMessage";
import { DittoHeaderHelpers } from "./DittoHeaderHelpers";
import { DittoTopicHelpers } from "./DittoTopicHelpers";

export class DittoPolicyHelpers {
  private static readonly superadminSubject = "keycloak:superadmin";
  private static readonly readEntry = new DittoPolicyResource(["READ"], []);
  private static readonly writeEntry = new DittoPolicyResource(["WRITE"], []);
  private static readonly readWriteEntry = new DittoPolicyResource(
    ["READ", "WRITE"],
    []
  );

  private static getSubject(): string {
    return `keycloak:iot-manager-user`;
  }

  public static buildDittoProtocolPolicyMessage(thingName: string) {
    const dittoTopic = DittoTopicHelpers.getPolicyTopic(
      "mynamespace",
      thingName,
      "commands",
      "modify"
    );
    const dittoHeaders = DittoHeaderHelpers.getHeaders("commands", "modify");
    const policyId = getThingId("mynamespace",thingName);

    return new DittoProtocolMessage(
      dittoTopic,
      dittoHeaders,
      "/",
      DittoPolicyHelpers.getPolicy(policyId)
    );
  }

  public static getPolicy(thingId: string): DittoPolicy {
    const readSubject = this.getSubject();
    const writeSubject = this.getSubject();
    const commandSubject = this.getSubject();
    const dittoSubjectPlaceholder = new DittoPolicySubject("type");

    const readEntry = new DittoPolicyEntry(
      {
        [readSubject]: dittoSubjectPlaceholder,
        [this.superadminSubject]: dittoSubjectPlaceholder,
      },
      { "thing:/": this.readEntry }
    );

    const superadminWriteEntry = new DittoPolicyEntry(
      { [this.superadminSubject]: dittoSubjectPlaceholder },
      { "thing:/": this.writeEntry }
    );

    const userWriteEntry = new DittoPolicyEntry(
      {
        [writeSubject]: dittoSubjectPlaceholder,
        [this.superadminSubject]: dittoSubjectPlaceholder,
      },
      {
        "thing:/attributes/name": this.writeEntry,
        "thing:/attributes/references": this.writeEntry,
        "thing:/attributes/tags": this.writeEntry,
      }
    );

    const commandEntry = new DittoPolicyEntry(
      {
        [commandSubject]: dittoSubjectPlaceholder,
        [this.superadminSubject]: dittoSubjectPlaceholder,
      },
      {
        "message:/": this.readWriteEntry,
      }
    );

    const policyEntry = new DittoPolicyEntry(
      {
        [this.superadminSubject]: dittoSubjectPlaceholder,
      },
      {
        "policy:/": this.readWriteEntry,
      }
    );

    return new DittoPolicy(thingId, {
      read: readEntry,
      superadminWrite: superadminWriteEntry,
      write: userWriteEntry,
      command: commandEntry,
      policy: policyEntry,
    });
  }
}
