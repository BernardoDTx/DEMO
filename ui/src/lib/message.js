import {dittoClient} from "@/app/api";
import {DefaultMessagesOptions} from "@eclipse-ditto/ditto-javascript-client-node";

const message = async (thingId, subject, messageData) => {
    const commandOptions = DefaultMessagesOptions.getInstance()

    commandOptions
        .withTimeout(10)
        .addHeader("correlation-id", "command-control");
    const messageClient = dittoClient().getMessagesHandle();
    try {
        return await messageClient.messageToThing(thingId, subject, messageData, "application/json", commandOptions);
    } catch (e) {
        throw new Error(e._value.message);
    }
}

export default message;