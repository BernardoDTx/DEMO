import FeatureCommands from "./FeatureCommands";

export default function FeatureValueSummary({ thingId, featureId, feature }) {
    
    const valueRender = () => {
        feature.type = feature.type ?? typeof feature.value

        if (feature.type === "object" || feature.type === "array" || !feature.type) {
            return <></>
        }
        if (feature.type === "boolean") {
            return <p className="text-gray-500">Value: {feature.value ? 'True' : 'False'}</p>
        }
        
        return <p className="text-gray-500">Value: {feature.value}</p>
    }
    
    return <div>
        <h3 className="text-2xl my-2">{feature.name ?? "No Name"}</h3>
        <hr className="my-4"/>
        <div className="my-2">
            <p className="text-gray-500">Id: {featureId}</p>
           <div>
               {valueRender()}
               <FeatureCommands thingId={thingId} featureId={featureId} feature={feature}/>
            </div>
        </div>
    </div>
}