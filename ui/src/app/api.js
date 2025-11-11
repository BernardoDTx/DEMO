import {DittoNodeClient, NodeHttpBearerAuth} from "@eclipse-ditto/ditto-javascript-client-node";
import {InfluxDB} from "@influxdata/influxdb-client";

const {
    DITTO_GATEWAY_URL='localhost:8081',
    INFLUX_URL='http://localhost:8081',
    INFLUX_Token='token',
    DITTO_VERSION_PREFIX = 'api/2'
} = process.env;

let client = null
let devopsClient = null

const dittoClient = (session) => {
    if(client != null) return client;

    client = DittoNodeClient.newHttpClient()
        .withoutTls()
        .withDomain(DITTO_GATEWAY_URL)
        .withAuthProvider(NodeHttpBearerAuth.newInstance({
            getToken: () => session.accessToken 
        }))
        .build();
    
    return client;
}

const devopsDittoClient = (session) => {
    if(devopsClient != null) return devopsClient;
    
    return {
        getConnections: async () => {
            const response = await fetch(`${DITTO_GATEWAY_URL}/${DITTO_VERSION_PREFIX}/connections`, {
                headers: {
                    Authorization: `Bearer ${session.accessToken}`
                }
            })

            return await response.json();
        },
        getConnection: async id => {
            const response = await fetch(`${DITTO_GATEWAY_URL}/${DITTO_VERSION_PREFIX}/connections/${id}`, {
                headers: {
                    Authorization: `Bearer ${session.accessToken}`
                }
            })

            return await response.json();
        },
        updateConnection: async (id, body) => {
            "use server";
            const response = await fetch(`${DITTO_GATEWAY_URL}/${DITTO_VERSION_PREFIX}/connections/${id}`, {
                method: 'PUT',
                headers: {
                    Authorization: `Bearer ${session.accessToken}`,
                    "Content-Type": 'application/json'
                },
                body: JSON.stringify(body)
            })

            return await response.json();
        }
    };
}



const metricClient = new InfluxDB({
    url: INFLUX_URL, 
    token: INFLUX_Token
}).getQueryApi("influxdb")

export { dittoClient, devopsDittoClient, metricClient }