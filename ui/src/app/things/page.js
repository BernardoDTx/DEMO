import {dittoClient} from "../api";
import Container from "../../components/ui/layout/Container";
import Grid from "../../components/ui/lists/Grid";
import ThingCard from "../../components/things/ThingCard";
import {getServerSession} from "next-auth";
import {authOptions} from "../auth";
import {DefaultSearchOptions} from "@eclipse-ditto/ditto-javascript-client-node";
import Link from "next/link";

export default async function Things({searchParams }) {
    const session = await getServerSession(authOptions);
    const offset = searchParams.offset !== undefined ? searchParams.offset : '0';
    const limit = searchParams.limit || '6';
    const options = DefaultSearchOptions.getInstance().withLimit(offset,limit);
    const things = await dittoClient(session).getSearchHandle().search(options);

    return (
        <Container>
            <h1 className="text-2xl">Things</h1>
            <Grid>
                {things.items.map((thing) => (<ThingCard key={thing.thingId} thing={thing}/>))}
            </Grid>
            {offset !== '0' &&
                <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline mr-2" href={{
                    query: {...searchParams, offset: offset - limit,}
                }}>Back</Link>}

            {things._nextPageOffset !== -1 &&
                <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline" href={{
                    query: {...searchParams, offset: things._nextPageOffset}
                }}>Next</Link>}
        </Container>
    );
}
