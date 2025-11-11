import Link from "next/link";
import Card from "../ui/cards/Card";
import FeatureValueSummary from "./FeatureValueSummary";

export default function FeatureCard({ thingId, featureId, propertyPath, feature }) {
    return (<Card>
        <FeatureValueSummary thingId={thingId} feature={feature} featureId={featureId}/>
        <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
              href={`/things/${thingId}/features/${featureId}/${propertyPath}`}>View Details</Link>
    </Card>)
}
