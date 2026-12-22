"use client";

import { KpiCard } from "@/components/ui/kpi-card";
import { usePortfolioSummary } from "./api/portfolio-queries";

const modeledValueFormatter = Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    minimumFractionDigits: 0,
    maximumFractionDigits: 2,
});

const percentFormatter = Intl.NumberFormat("en-US", {
    style: "percent",
    maximumFractionDigits: 1,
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

    const thirtyDayReturn = data.thirtyDayReturn;
    const formattedThirtyDayReturn = thirtyDayReturn == null
        ? "-"
        : Intl.NumberFormat("en-US", {
            style: "percent",
            signDisplay: "exceptZero",
            maximumFractionDigits: 1,
        }).format(Number(thirtyDayReturn.rate));
    const thirtyDayReturnNote = thirtyDayReturn == null
        ? "Not enough price history"
        : `${modeledValueFormatter.format(Number(thirtyDayReturn.startValue))} → ${modeledValueFormatter.format(Number(thirtyDayReturn.endValue))}`;

    const annualizedVolatility = data.annualizedVolatility;
    const formattedVolatility = annualizedVolatility == null
        ? "-"
        : percentFormatter.format(Number(annualizedVolatility));

    const largestPosWeight = data.largestPosition?.weight;
    const formattedWeight = largestPosWeight == null
        ? "-"
        : percentFormatter.format(Number(largestPosWeight));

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
                <KpiCard
                    label="Annualized Volatility"
                    value={formattedVolatility}
                    note="Based on 30 daily returns"
                />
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