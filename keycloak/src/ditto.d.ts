declare const Ditto: {
  buildExternalMsg(
    headers: DittoHeaders,
    textPayload: string,
    bytePayload: ArrayBuffer | null,
    contentType: string
  ): DittoExternalMessage | null;

  buildDittoProtocolMsg(
    namespace: string,
    name: string,
    group: DittoGroupType,
    channel: DittoChannelType,
    criterion: DittoCriterionType,
    action: string,
    path: string,
    dittoHeaders: DittoHeaders,
    value: DittoThing | boolean | any): any | null;
};

type DittoChannelType = "twin" | "live" | "none";

type DittoCriterionType =
  | "commands"
  | "events"
  | "search"
  | "messages"
  | "announcements"
  | "errors";

type DittoExternalMessage = {
  headers: object;
  textPayload: string;
  bytePayload: ArrayBuffer | null;
  contentType: string;
};

type DittoGroupType = "things" | "policies" | "connections";

type DittoHeaders = { [key: string]: string };

type DittoThing = {
  thingId: string;
  policyId: string;
  definition: string?;
  attributes: { [key: string]: Object };
  features: { [key: string]: Object };
};

type Extra = { [key: string]: Object };

type Features = { [key: string]: Object };
