export class DittoTopicHelpers {
    public static getThingTopic(
        namespace: string,
        name: string,
        channel: string,
        criterion: string,
        action: string
      ): string {
        return `${namespace}/${name}/things/${channel}/${criterion}/${action}`;
      }

    public static getPolicyTopic(
        namespace: string,
        name: string,
        criterion: string,
        action: string
      ): string {
        return `${namespace}/${name}/policies/${criterion}/${action}`;
      }
}