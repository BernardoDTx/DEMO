import DeleteThing from "./DeleteThing";

export default function ThingDetail({ thing }) {
    return <div>
        <h3 className="text-2xl my-2">{thing.attributes?.name ?? "No Name"}</h3>
        <hr className="my-4" />
        <div className="my-2">
            <p className="text-gray-500">Id: {thing.thingId}</p>
            <p className="text-gray-500">Protocol: {thing.attributes?.protocol?.type}</p>
            <p className="text-gray-500">Device
                Type: {thing.attributes?.deviceType}</p>
        </div>
        <div className="my-2">
            <DeleteThing thing={thing} />
        </div>
    </div>
}