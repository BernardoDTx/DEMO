// ditto.mock.ts

const mockDitto = {
    buildExternalMsg: jest.fn(
      (
        headers: { [key: string]: string },
        textPayload: string,
        bytePayload: ArrayBuffer | null,
        contentType: string
      ) => ({
        headers,
        textPayload,
        bytePayload,
        contentType,
      })
    ),
    buildDittoProtocolMsg: jest.fn(
      (
        namespace: string,
        name: string,
        group: "things" | "policies" | "connections",
        channel: "twin" | "live" | "none",
        criterion:
          | "commands"
          | "events"
          | "search"
          | "messages"
          | "announcements"
          | "errors",
        action: string,
        path: string,
        dittoHeaders: { [key: string]: string },
        value: any
      ) => ({
        namespace,
        name,
        group,
        channel,
        criterion,
        action,
        path,
        dittoHeaders,
        value,
      })
    ),
  };
  
  export default mockDitto;
  