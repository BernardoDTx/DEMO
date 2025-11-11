import Container from "@/components/ui/layout/Container";
import {getServerSession} from "next-auth";
import {authOptions} from "../auth";
import {devopsDittoClient} from "../api";
import Grid from "../../components/ui/lists/Grid";
import ConnectionCard from "../../components/connections/ConnectionCard";

export default async function Connections() {
    const session = await getServerSession(authOptions);
    const devopsClient = devopsDittoClient(session);
    
    const connections = await devopsClient.getConnections();

    return (
        <Container>
            <h1 className="text-2xl">Connections</h1>
            <hr className="my-4" />
            <Grid>
                {connections.map((connection) => (<ConnectionCard key={connection.id} name={connection.name} id={connection.id} type={connection.connectionType}/>))}
            </Grid>
        </Container>
    );
}
