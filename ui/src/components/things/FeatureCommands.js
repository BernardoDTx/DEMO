import FeatureCommand from "./FeatureCommand";
import sendMessage from "../../lib/message";

export default function FeatureCommands({ thingId, featureId, feature}) {
    if(!feature?.commands) 
        return (<></>);
    
    const sendCommand = async (subject, commandData) => {
        'use server';
        return sendMessage(thingId, subject, commandData);
    }

    return (<div className="flex">
        {Object.keys(feature.commands).map((commandKey, index) => 
            <FeatureCommand key={commandKey} thingId={thingId} feature={JSON.parse(JSON.stringify(feature))} featureId={featureId} commandKey={commandKey} command={feature.commands[commandKey]} onSubmit={sendCommand} /> )
        }
    </div>)
}
