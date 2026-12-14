"use client";

import { KpiCard } from "@/components/ui/kpi-card";
import { usePortfolioSummary } from "./api/portfolio-queries";

export function PortfolioKpis({ id }: { id: string }) {
    const { data, isPending, error } = usePortfolioSummary(id);

    if (isPending) return <p>Loading summary.</p>;
    if (error || !data) return <p>Could not load summary.</p>;

    const amount = data?.portfolioValue;
    const value = amount == null
        ? "-"
        : Intl.NumberFormat("en-US", {
            style: "currency",
            currency: "USD",
        }).format(Number(amount));
    
    return (
        <section aria-label="Portfolio metrics" className="@container">
            <div className="grid grid-cols-1 gap-4 @lg:grid-cols-2 @5xl:grid-cols-4">
                <KpiCard
                    label="Priced Holdings Value"
                    value={value}
                    note={`${data.pricedHoldingsCount} of ${data.holdingsCount} priced`}
                    // TODO: changePercent prop
                />
                <KpiCard label="30-Day Return" value="-" />
                <KpiCard label="Annualized Volatility" value="-" />
                <KpiCard label="Largest Position" value="-" />
            </div>
        </section>
    );
}