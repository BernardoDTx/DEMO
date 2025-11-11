import Link from "next/link";
import Card from "../ui/cards/Card";

export default function ConnectionCard({name , id, type}) {
    return (<Card>
        <h3 className="text-2xl my-2">{name}</h3>
        <hr className="my-4"/>
        <div className="my-2">
            <p className="text-gray-500">Type: {type}</p>
        </div>
            <Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
                  href={`/connections/${id}`}>View Details</Link>
    </Card>
)
}
