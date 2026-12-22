"use client";

import { LineChartCard } from "@/components/ui/line-chart-card";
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

    if (isPending) return <p>Loading value history...</p>;
    if (error || !data) return <p>Could not load value history.</p>;

    const valueHistory = data.valueHistory.map(({ date, value }) => ({
        label: date,
        value: Number(value),
    }));
    const latest = valueHistory.at(-1);

    return (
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
    );
}
