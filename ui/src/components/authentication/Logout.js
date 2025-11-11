"use client"

import { signOut } from "next-auth/react";

export default function Logout() {
    return <button className="rounded text-white py-2 w-fit bg-blue-700 transition-colors duration-200 mx-auto px-4"
                   onClick={() => signOut()}>
        Sign Out
    </button>
}