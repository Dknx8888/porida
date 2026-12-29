"use client";

import { LineChartCard } from "@/components/ui/line-chart-card";
import { SectorAllocationChart } from "./sector-allocation-chart";
import { usePortfolioSummary } from "../api/portfolio-queries";

const usd = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" });
const axisUsd = new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    notation: "compact",
    maximumSignificantDigits: 5,
});

// TIL the exchange's trading session is UTC and irrelevant to users of different timezones
const shortDate = new Intl.DateTimeFormat("en-US", {
    month: "short", day: "numeric", timeZone: "UTC",
});
const fullDate = new Intl.DateTimeFormat("en-US", {
    dateStyle: "medium", timeZone: "UTC",
});

export function PortfolioCharts({ id }: { id: string }) {
    const { data, isPending, error } = usePortfolioSummary(id);

    if (isPending) return <p>Loading charts…</p>;
    if (error || !data) return <p>Could not load charts.</p>;

    const valueHistory = data.valueHistory.map(({ date, value }) => ({
        label: date,
        value: Number(value),
    }));
    const latest = valueHistory.at(-1);

    return (
        <div className="@container min-w-0">
            <div className="grid gap-4 @4xl:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
                <LineChartCard
                    title="Value History"
                    data={valueHistory}
                    seriesLabel="Portfolio"
                    summary={latest && {
                        value: usd.format(latest.value),
                        note: <time dateTime={latest.label}>{fullDate.format(new Date(latest.label))}</time>,
                    }}
                    formatXAxisTick={(label) => shortDate.format(new Date(label))}
                    formatTooltipLabel={(label) => fullDate.format(new Date(label))}
                    formatValue={usd.format}
                    formatYAxisTick={axisUsd.format}
                    yAxisDecimalPlaces={2}
                    emptyMessage="Not enough price history for all holdings."
                    ariaLabel="Portfolio value by trading session in US dollars"
                />
                <SectorAllocationChart
                    sectorAllocation={data.sectorAllocation}
                    pricedHoldingsCount={data.pricedHoldingsCount}
                    holdingsCount={data.holdingsCount}
                />
            </div>
        </div>
    );
}
