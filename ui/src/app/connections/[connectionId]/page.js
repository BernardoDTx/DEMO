import Container from "@/components/ui/layout/Container";
import {getServerSession} from "next-auth";
import {authOptions} from "../../auth";
import {devopsDittoClient} from "../../api";

import ConnectionEditor from "../../../components/things/ConnectionEditor";
import Link from "next/link";
import JavascriptMappingEditor from "../../../components/things/JavascriptMappingEditor";

export default async function Connection({params: {connectionId}}) {
    const session = await getServerSession(authOptions);
    const devopsClient = devopsDittoClient(session);
    const connection = await devopsClient.getConnection(connectionId);
    
    const onSave = async (connection) => {
        'use server';
        
        await devopsClient.updateConnection(connection.id, connection);
    }

    return (
        <Container>
            <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline" href={`/connections`}>« go to
                list</Link>
            <h1 className="text-2xl">{connection.name}</h1>
            <hr className="my-4"/>
            <ConnectionEditor onSubmit={onSave} connection={connection}/>
            <hr className="my-4"/>
            <h3 className="text-xl">Javascript Mappings</h3>
            <hr className="my-4"/>
            {Object.keys(connection.mappingDefinitions).map(mappingId => (
                    (connection.mappingDefinitions[mappingId].mappingEngine) === "JavaScript" && <div key={mappingId}>
                        <hr className="my-4"/>
                        <h3 className="text-lg">{mappingId}</h3>
                        <hr className="my-4"/>
                        <div className="flex">
                            <div className="w-full">
                                <h2>Incoming Script</h2>
                                <JavascriptMappingEditor
                                    onSubmit={async newValue => {
                                        "use server";
                                        connection.mappingDefinitions[mappingId].options.incomingScript = newValue;
                                        onSave(connection);
                                    }}
                                    id={`${mappingId}/incomingScript`}
                                    javascript={connection.mappingDefinitions[mappingId].options.incomingScript}/>
                            </div>
                            <div className="w-full">
                                <h2>Outgoing Script</h2>
                                <JavascriptMappingEditor
                                    onSubmit={async newValue => {
                                        "use server";
                                        connection.mappingDefinitions[mappingId].options.outgoingScript = newValue;
                                        onSave(connection);
                                    }}
                                    id={`${mappingId}/outgoingScript`}
                                    javascript={connection.mappingDefinitions[mappingId].options.outgoingScript}/>
                            </div>
                        </div>
                    </div>)
            )}
        </Container>
    );
}
