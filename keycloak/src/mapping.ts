import "core-js/actual/array/flat-map";

enum MESSAGE_TYPE {
  UNKNOWN,
  DBIRTH,
  DDATA,
  DDEATH
}

enum ACTIONS
{
    REBIRTH,
    BIRTH
}

export function mapFromDittoProtocolMsgUpsert(
  namespace: string,
  name: string,
  _group: DittoGroupType,
  _channel: DittoChannelType,
  _criterion: DittoCriterionType,
  action: string,
  _path: string,
  _dittoHeaders: DittoHeaders,
  value: DittoThing,
  _status: number,
  _extra: Object
): DittoExternalMessage | DittoExternalMessage[] | null {
  const thingId = `${namespace}:${name}`;

  let bytePayload = null;
  let contentType = "application/json";

  switch (action) {
    case "modified":
    case "merged":
      if (value.attributes === undefined || value.attributes.references === undefined) {
        return null;
      }
    case "created":
      const body = getBody(thingId, namespace, value);
      let textPayload = JSON.stringify(body);
      return Ditto.buildExternalMsg({}, textPayload, bytePayload, contentType);
    default:
      return null;
  }
}

export function mapFromDittoProtocolMsgDelete(
  namespace: string,
  name: string,
  _group: DittoGroupType,
  _channel: DittoChannelType,
  _criterion: DittoCriterionType,
  action: string,
  _path: string,
  _dittoHeaders: DittoHeaders,
  value: DittoThing,
  _status: number,
  _extra: Object
): DittoExternalMessage | DittoExternalMessage[] | null {

  let bytePayload = null;
  let contentType = "application/json";

  switch (action) {
    case "deleted":
      return Ditto.buildExternalMsg({}, "{}", bytePayload, contentType);
    default:
      return null;
  }
}

export function mapFromDittoProtocolMsgConsistencyUpsert(
  namespace: string,
  name: string,
  _group: DittoGroupType,
  _channel: DittoChannelType,
  _criterion: DittoCriterionType,
  action: string,
  _path: string,
  _dittoHeaders: DittoHeaders,
  value: Features,
  _status: number,
  _extra: Extra
): DittoExternalMessage | DittoExternalMessage[] | null {
  let bytePayload = null;
  let contentType = "application/json";

  if (_path != "/features/metrics") {
    return null;
  }

  const messageType = getMessageType(value);

  switch (action) {
    case "modified":
      if (messageType === MESSAGE_TYPE.DBIRTH) {
        const body = getCommandBirthBody();
        let textPayload = JSON.stringify(body);
        return Ditto.buildExternalMsg({}, textPayload, bytePayload, contentType);
      }
      else {
        return null;
      }
    case "merged":
      if (!checkConsistency(_extra, messageType)) {
        const body = getCommandRebirthBody();
        let textPayload = JSON.stringify(body);
        return Ditto.buildExternalMsg({}, textPayload, bytePayload, contentType);
      }
    case "created":
    default:
      return null;
  }
}

function getBody(
  thingId: string,
  namespace: string,
  value: DittoThing
): any {
  return {
    id: (value.attributes?.resource as any)?.id,
    name: thingId,
    displayName: thingId,
    type: (value.attributes?.resource as any)?.type,
    uris: generateUris(namespace, thingId, value.attributes?.references),
    scopes: generateScopes(),
    parentId: null,
    parentName: (value.attributes?.references as any)?.parentId ?? undefined,
  };
}

function generateScopes(): string[] {
  const scopes = ["read", "update", "delete", "command"];
  return scopes.map((scope) => `devices.${scope}`);
}

function generateUris(
  namespace: string,
  thingId: string,
  references: any
): string[] {
  const selfUris = [`${namespace}`, `${namespace}/${thingId}`];

  const referenceUris =
    references === undefined
      ? []
      : Object.keys(references).flatMap((referenceKey) => [
          `${referenceKey}/${references[referenceKey]}/${namespace}`,
          `${referenceKey}/${references[referenceKey]}/${namespace}/${thingId}`,
        ]);

  return [...selfUris, ...referenceUris];
}

function checkConsistency(
  value: Extra,
  messageType: MESSAGE_TYPE
): boolean {
  const connectionStatus = (value.features as any).metrics?.properties?.connectionStatus?.value;
  const lastBirthAt = connectionStatus.lastBirthAt;
  const lastMetricAt = connectionStatus.lastMetricAt;
  const lastDeathAt = connectionStatus.lastDeathAt;

  switch (messageType) {
    case MESSAGE_TYPE.DBIRTH:
      return checkBirthConsistency(lastBirthAt, lastMetricAt);
    case MESSAGE_TYPE.DDATA:
      return checkDataConsistency(lastBirthAt, lastMetricAt, lastDeathAt);
    case MESSAGE_TYPE.DDEATH:
      return checkDeathConsistency(lastBirthAt, lastMetricAt, lastDeathAt);
    default:
      return false;
  }
}

function checkBirthConsistency(
  lastBirthAt: any,
  lastMetricAt: any
): boolean {  
  if (
    lastBirthAt !== undefined &&
    lastMetricAt !== undefined &&
    lastBirthAt?.timestamp === lastMetricAt?.timestamp
  ) {
    return true;
  }

  return false;
}

function checkDataConsistency(
  lastBirthAt: any,
  lastMetricAt: any,
  lastDeathAt: any
): boolean {
  if (
    lastBirthAt !== undefined &&
    lastMetricAt !== undefined &&
    lastMetricAt?.timestamp > lastBirthAt?.timestamp &&
    (lastDeathAt === undefined || lastDeathAt?.timestamp < lastBirthAt?.timestamp)
  ) {
    return true;
  }

  return false;
}

function checkDeathConsistency(
  lastBirthAt: any,
  lastMetricAt: any,
  lastDeathAt: any
): boolean {
  if (
    lastBirthAt !== undefined &&
    lastMetricAt !== undefined &&
    lastDeathAt !== undefined &&
    lastDeathAt?.timestamp > lastBirthAt?.timestamp &&
    lastDeathAt?.timestamp > lastMetricAt?.timestamp &&
    lastMetricAt?.timestamp >= lastBirthAt?.timestamp
  ) {
    return true;
  }

  return false;
}

function getMessageType(
  value: Features
): MESSAGE_TYPE {
  const connectionStatus = (value.properties as any)?.connectionStatus?.value;

  var messageType = MESSAGE_TYPE.UNKNOWN;

  if (connectionStatus.lastBirthAt != undefined) {
    messageType = MESSAGE_TYPE.DBIRTH;
  } else if (connectionStatus.lastMetricAt != undefined) {
    messageType = MESSAGE_TYPE.DDATA;
  } else if (connectionStatus.lastDeathAt != undefined) {
    messageType = MESSAGE_TYPE.DDEATH;
  }

  return messageType;
}

function getCommandRebirthBody(
): any {
  return {
    Action: ACTIONS.REBIRTH,
    JsonData: {
      name: "Device Control/Rebirth",
      value: true
    }
  };
}

function getCommandBirthBody(
): any {
  return {
    Action: ACTIONS.BIRTH,
    JsonData: null
  };
}