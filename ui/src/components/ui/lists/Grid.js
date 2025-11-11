export default function Grid({ children }) {
    return <div className="grid-cols-1 sm:grid md:grid-cols-2 lg:grid-cols-3">
        {children}
    </div>
}