import Link from "next/link";
import Container from "@/components/ui/layout/Container";

export default function Home() {
  return (
      <Container>
          <h1 className="text-2xl">IoT Manager</h1>
          <hr className="my-4"/>
          <h2 className="text-xl">Pages</h2>
          <hr className="my-4"/>
          <ul>
              <li><Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
                        href={`/things`}>Things</Link></li>
              <li><Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
                        href={`/types`}>Types</Link></li>
              <li><Link className="font-medium text-blue-600 dark:text-blue-500 hover:underline"
                        href={`/connections`}>Connections</Link></li>
          </ul>
      </Container>
  );
}
