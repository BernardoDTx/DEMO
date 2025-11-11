import { dittoClient } from "../../api";
import Link from "next/link";
import { DefaultSearchOptions } from "@eclipse-ditto/ditto-javascript-client-node";

import Container from "../../../components/ui/layout/Container";
import Grid from "../../../components/ui/lists/Grid";
import ThingDetail from "../../../components/things/ThingSummary";
import ThingCard from "../../../components/things/ThingCard";
import FeatureCard from "../../../components/things/FeatureCard";
import { getServerSession } from "next-auth";
import { authOptions } from "../../auth";

export default async function Thing({ params: { thingId } }) {
    const session = await getServerSession(authOptions);
    const thing = await dittoClient(session).getThingsHandle().getThing(thingId);
    let referencedThings = {};
    let referencedInThings = { items: []};

    if (!thing) {
        return (
            <div className="container mx-auto">
                <h1 className="text-2xl">Thing not found</h1>
            </div>
        );
    }

    if (thing.attributes?.references !== undefined) {
        const referenceIds = Object.values(thing.attributes.references)
            .filter(ref => ref !== null && ref.indexOf(':') !== -1);

        try {
            const things = await dittoClient().getThingsHandle().getThings(referenceIds);
            referencedThings = Object.fromEntries(things.map(thing => [thing.thingId, thing]));
        } catch (e) {
        }
    }

    if(thing.attributes?.referenceKeys !== undefined) {
        const options = DefaultSearchOptions.getInstance();

        const filter = `or(${thing.attributes.referenceKeys.map(key => `eq(attributes/references/${key},"${thing.thingId}")`).join(',')})`;
        options
            .withFilter(filter);

        referencedInThings = await dittoClient().getSearchHandle().search(options);
    }

    return (
        <Container>
            <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline" href={`/things`}>« go to list</Link>
            <h1 className="text-2xl">Thing Detail</h1>
            <div className="md:flex justify-between">
                <div className="flex-1">
                    <ThingDetail thing={thing} />
                    <hr className="my-4" />
                    <Grid>
                        {Object.keys(thing.features ?? {}).map(featureId => (<FeatureCard key={featureId} thingId={thing.thingId} propertyPath="" featureId={featureId} feature={thing.features[featureId].properties} />))}
                    </Grid>
                </div>
                <div className="rounded-2xl bg-gray-100 py-3 w-[400px] overflow-auto md:ml-4">
                    <h3 className="text-2xl mx-3 mb-2">References:</h3>
                    <hr />
                    {thing.attributes?.references && Object.keys(thing.attributes?.references).map(reference => <div key={reference} className="my-4">
                        <h4 className="text-xl my-2 mx-3">{reference}</h4>
                        {thing.attributes.references[reference] in referencedThings ?
                            <ThingCard thing={referencedThings[thing.attributes.references[reference]]} /> :
                            <p className="mx-3">{thing.attributes.references[reference]}</p>}
                    </div>)}
                    <hr />
                    <div>
                        <h4 className="text-xl my-2 mx-3">Referenced In:</h4>
                        <div className="mx-3">
                            <ul>
                                {referencedInThings.items.length > 0 ? referencedInThings.items.map(child => <li key={child.thingId}>
                                    <Link
                                        className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
                                        href={`/things/${child.thingId}`}>{child.attributes.name ?? child.thingId}</Link>
                                </li>) : <p>Is not referenced</p>}
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </Container>
    );
}
