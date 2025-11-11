import {dittoClient} from "../../../../api";
import Link from "next/link";
import Container from "../../../../../components/ui/layout/Container";
import {getServerSession} from "next-auth";
import {authOptions} from "../../../../auth";
import FeatureValueSummary from "../../../../../components/things/FeatureValueSummary";
import Grid from "../../../../../components/ui/lists/Grid";
import FeatureCard from "../../../../../components/things/FeatureCard";

export default async function Feature({params: {thingId, featurePath}}) {
    const decodedFeatureId = decodeURIComponent(featurePath[0]);
    featurePath.shift();
    const propertyPath = featurePath.join("/");
    
    const session = await getServerSession(authOptions);
    const feature = await dittoClient(session).getFeaturesHandle(thingId).getProperty(decodedFeatureId, propertyPath);

    if (!feature) {
        return (
            <div className="container mx-auto">
                <h1 className="text-2xl">Feature not found</h1>
            </div>
        );
    }
    
    return (
        <Container>
            <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline" href={`/things/${thingId}`}>« go to thing</Link>
            <h1 className="text-2xl">Feature Detail</h1>
            <div className="md:flex justify-between">
                <div className="w-full">
                    <FeatureValueSummary featureId={decodedFeatureId} feature={feature}/>
                    <hr className="my-4" />
                </div>
            </div>
            {/*<div className="h-96">
                <FeatureChart thingId={thing.thingId} featureId={featureId} feature={feature}/>
            </div>*/}
            {typeof feature.value === 'object' && <Grid>
                {Object.keys(feature.value).map(nestedFeatureId => (<FeatureCard thingId={thingId} key={nestedFeatureId} featureId={decodedFeatureId} propertyPath={`${propertyPath}/value/${nestedFeatureId}`} feature={feature.value[nestedFeatureId]}/>))}
            </Grid>}
        </Container>
    );
}
