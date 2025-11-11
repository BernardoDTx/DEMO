import { DittoProtocolHeaders } from "../../ditto/DittoProtocolHeaders";

export class DittoHeaderHelpers {
    public static getHeaders(
        criterion: string,
        action: string,
        correlationId: string | undefined = undefined,
        skipIfExists: boolean | undefined = undefined,
        skipIfDontExists: boolean | undefined = undefined

      ): DittoProtocolHeaders {
        if (criterion === "messages") {
          return {
            "correlation-id": correlationId,
            "content-type": "application/json",
          };
        }
    
        if (criterion === "commands" && action === "merge") {
          if (skipIfExists) {
            return {
              "content-type": "application/merge-patch+json",
              "If-None-Match": "*",
            };
          }

          if (skipIfDontExists) {
            return {
              "content-type": "application/merge-patch+json",
              "If-Match": "*"
            };
          }

          return {
            "content-type": "application/merge-patch+json",
          };
        }
    
        return {};
      }
}