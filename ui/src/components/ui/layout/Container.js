export default async function Container({ children }) {
    return (
        <div className="container mx-auto">
            {children}
        </div>
    );
}
