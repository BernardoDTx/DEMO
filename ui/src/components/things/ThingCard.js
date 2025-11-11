import ThingSummary from "./ThingSummary";
import Link from "next/link";
import Card from "../ui/cards/Card";
import DeleteThing from "./DeleteThing";

export default function ThingCard({ thing }) {
    return (<Card>
        <ThingSummary thing={thing}/>
        <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
              href={`/things/${encodeURIComponent(thing.thingId)}`}>View Details</Link>
    </Card>)
}
