"use client";

import { Card } from "@heroui/react";
import { Pie, PieChart, ResponsiveContainer, Tooltip, type TooltipContentProps } from "recharts";

export type PieChartSlice = {
    label: string;
    value: number;
    color?: string;
    detail?: string;
};

type PieChartCardProps = {
    title: string;
    data: readonly PieChartSlice[];
    formatValue?: (value: number) => string;
    note?: string;
    emptyMessage?: string;
    ariaLabel?: string;
};

const defaultColors = [
    "#49adff", "#0786ee", "#0762c4", "#1442a0",
    "#21c1ce", "#0d9488", "#8b88fc", "#7654ce",
    "#f3b644", "#ea7a45", "#d45b91", "#619b49", "#a656be",
];
const numberFormat = new Intl.NumberFormat("en-US", { maximumSignificantDigits: 6 });

export function PieChartCard({
    title,
    data,
    formatValue = numberFormat.format,
    note,
    emptyMessage = "No data to display.",
    ariaLabel = title,
}: PieChartCardProps) {
    const slices = data
        .filter(({ value }) => Number.isFinite(value) && value > 0)
        .map(({ label, value, color, detail }, index) => ({
            label,
            value,
            detail,
            fill: color ?? defaultColors[index % defaultColors.length],
        }));

    function renderTooltip({ active, payload }: TooltipContentProps) {
        if (!active) return null;
        const slice = slices.find(item => item.label === payload[0]?.name);
        if (!slice) return null;

        return (
            <div role="status" className="rounded-xl border border-separator bg-overlay px-3 py-2 text-xs shadow-overlay">
                <p className="flex items-center gap-1.5 font-medium">
                    <span aria-hidden="true" className="size-2 rounded-full" style={{ backgroundColor: slice.fill }} />
                    {slice.label}
                </p>
                <p className="mt-1 flex justify-between gap-3 tabular-nums">
                    {slice.detail && <span className="text-muted">{slice.detail}</span>}
                    <span className="font-semibold">{formatValue(slice.value)}</span>
                </p>
            </div>
        );
    }

    return (
        <Card className="@container min-w-0 gap-4 rounded-2xl border border-separator">
            <Card.Header className="flex-row flex-wrap items-center justify-between gap-x-3 gap-y-1">
                <Card.Title className="text-base">{title}</Card.Title>
                {note && <Card.Description className="text-xs">{note}</Card.Description>}
            </Card.Header>

            {slices.length === 0 ? (
                <Card.Description className="my-auto py-8 text-center">{emptyMessage}</Card.Description>
            ) : (
                <Card.Content className="min-w-0 justify-center gap-4">
                    <div className="h-48 min-w-0 @md:h-56 [&_svg]:outline-offset-2 [&_svg]:outline-accent [&_svg:not(:focus-visible)]:outline-none">
                        <ResponsiveContainer width="100%" height="100%">
                            <PieChart aria-label={ariaLabel} margin={{ top: 0, right: 0, bottom: 0, left: 0 }}>
                                <Pie
                                    data={slices}
                                    nameKey="label"
                                    dataKey="value"
                                    outerRadius="96%"
                                    stroke="var(--surface)"
                                    strokeWidth={slices.length === 1 ? 0 : 1}
                                    animationBegin={0}
                                    animationDuration={450}
                                />
                                <Tooltip content={renderTooltip} isAnimationActive="auto" animationDuration={180} animationEasing="ease-out" />
                            </PieChart>
                        </ResponsiveContainer>
                    </div>

                    <ul aria-label={ariaLabel} className="flex max-h-24 flex-wrap justify-center gap-x-4 gap-y-1.5 overflow-y-auto text-xs">
                        {slices.map(({ label, fill, detail }) => (
                            <li key={label} className="flex min-w-0 items-center gap-1.5">
                                <span aria-hidden="true" className="size-2.5 shrink-0 rounded-full" style={{ backgroundColor: fill }} />
                                <span className="wrap-anywhere text-muted">{label}</span>
                                {detail && <span className="sr-only">{detail}</span>}
                            </li>
                        ))}
                    </ul>
                </Card.Content>
            )}
        </Card>
    );
}
