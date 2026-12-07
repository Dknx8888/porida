import { useHoldings } from "./api/portfolio-queries";

export function PortfolioHoldings({ id }: { id: string }) {
    const { data, isPending, error } = useHoldings(id)

    if (isPending) {
        return <p>Loading holdings...</p>
    }

    if (error || !data) {
        return <p>Could not load holdings.</p>
    }

    if (data.length === 0) {
        return <p>This portfolio has no holdings at the moment.</p>
    }

    return (
        <ul>
            {data.map((h) => (
                <li key={h.id}>
                    {h.security.ticker} · 
                    {h.security.name} · 
                    {h.shares}
                </li>
            ))}
        </ul>
    )
}