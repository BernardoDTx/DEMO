import {metricClient} from "../../app/api";
import {flux, fluxDuration} from "@influxdata/influxdb-client";
import LineChart from "./LineChart";

export default async function FeatureChart({ thingId, featureId, feature }) {
    const start = fluxDuration('-5m')
    const measurement = 'mqtt_consumer'
    const fluxQuery = flux`from(bucket:"influxdb") 
  |> range(start: ${start}) 
  |> filter(fn: (r) => r._measurement == ${measurement} and r.key == ${featureId} and r.thingId == ${thingId})`

    let data = [];
    for await (const {values, tableMeta} of metricClient.iterateRows(fluxQuery)) {
        const o = tableMeta.toObject(values)
        
        data.push({
            x: o._time,
            y: o._value,
        })
    }

    if(data.length === 0) {
        return <div>
            No Graph Data
        </div>
    }
    
    return <LineChart data={[{ id: featureId, data}]} />;
}
