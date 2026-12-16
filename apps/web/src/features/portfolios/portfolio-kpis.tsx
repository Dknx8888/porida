"use client";

import { KpiCard } from "@/components/ui/kpi-card";
import { usePortfolioSummary } from "./api/portfolio-queries";

const modeledValueFormatter = Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    minimumFractionDigits: 0,
    maximumFractionDigits: 2,
});

export function PortfolioKpis({ id }: { id: string }) {
    const { data, isPending, error } = usePortfolioSummary(id);

    if (isPending) return <p>Loading summary.</p>;
    if (error || !data) return <p>Could not load summary.</p>;

    const amount = data?.portfolioValue;
    const pricedHoldingsValue = amount == null
        ? "-"
        : Intl.NumberFormat("en-US", {
            style: "currency",
            currency: "USD",
        }).format(Number(amount));

    const { thirtyDayReturn, thirtyDayStartValue, thirtyDayEndValue } = data;
    const formattedThirtyDayReturn = thirtyDayReturn == null
        ? "-"
        : Intl.NumberFormat("en-US", {
            style: "percent",
            signDisplay: "exceptZero",
            maximumFractionDigits: 1,
        }).format(Number(thirtyDayReturn));
    const thirtyDayReturnNote = thirtyDayStartValue == null || thirtyDayEndValue == null
        ? "Not enough price history"
        : `${modeledValueFormatter.format(Number(thirtyDayStartValue))} → ${modeledValueFormatter.format(Number(thirtyDayEndValue))}`;

    const largestPosWeight = data.largestPosition?.weight;
    const formattedWeight = largestPosWeight == null
        ? "-"
        : Intl.NumberFormat("en-US", {
            style: "percent",
            maximumFractionDigits: 1
        }).format(Number(largestPosWeight))
        
    
    return (
        <section aria-label="Portfolio metrics" className="@container">
            <div className="grid auto-rows-fr grid-cols-1 gap-4 @lg:grid-cols-2 @5xl:grid-cols-4">
                <KpiCard
                    label="Priced Holdings Value"
                    value={pricedHoldingsValue}
                    note={`${data.pricedHoldingsCount} of ${data.holdingsCount} priced`}
                    // TODO: changePercent prop
                />
                <KpiCard
                    label="30-Day Return"
                    value={formattedThirtyDayReturn}
                    note={thirtyDayReturnNote}
                />
                <KpiCard label="Annualized Volatility" value="-" />
                <KpiCard
                    label="Largest Position Weight"
                    value={formattedWeight}
                    note={data.largestPosition?.ticker}
                    // TODO: changePercent prop here also
                />
            </div>
        </section>
    );
}