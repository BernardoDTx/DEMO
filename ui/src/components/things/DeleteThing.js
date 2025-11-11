import { getServerSession } from "next-auth";
import { authOptions } from "@/app/auth";
import { dittoClient } from "@/app/api";

export default async function DeleteThing({ thing }) {
    const session = await getServerSession(authOptions);

    const onClick = async () => {
        'use server'
        return await dittoClient(session).getThingsHandle().deleteThing(encodeURIComponent(thing.thingId));
    };

    return (<form action={onClick}>
        <button type="submit" className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">Delete</button>
    </form>)
}