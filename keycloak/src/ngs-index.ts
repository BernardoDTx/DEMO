import { Project, setup } from "./roles";

setup(Project.NGS);

export { mapFromDittoProtocolMsgUpsert as upsertInKeycloak, mapFromDittoProtocolMsgDelete as deleteInKeycloak } from "./mapping";
