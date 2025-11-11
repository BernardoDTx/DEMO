import { Project, setup } from "./roles";

setup(Project.R2U);

export { 
    mapFromDittoProtocolMsgUpsert as upsertInKeycloak, 
    mapFromDittoProtocolMsgDelete as deleteInKeycloak,
    mapFromDittoProtocolMsgConsistencyUpsert as consistencyUpsert
 } from "./mapping";
