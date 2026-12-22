import { Card } from "@heroui/react";
import type { ReactNode } from "react";
import {
    CartesianGrid,
    getNiceTickValues,
    Line,
    LineChart,
    ResponsiveContainer,
    Tooltip,
    XAxis,
    YAxis,
    type TooltipContentProps,
} from "recharts";

type LineChartPoint = {
    label: string;
    value: number;
};

type LineChartCardProps = {
    title: string;
    data: readonly LineChartPoint[];
    seriesLabel?: string;
    color?: string;
    summary?: { value: string; note?: ReactNode };
    formatXAxisTick?: (label: string) => string;
    formatTooltipLabel?: (label: string) => string;
    formatValue?: (value: number) => string;
    formatYAxisTick?: (value: number) => string;
    yAxisDecimalPlaces?: number;
    emptyMessage?: string;
    ariaLabel?: string;
};

const defaultNumberFormat = new Intl.NumberFormat("en-US", { maximumSignificantDigits: 10 });

const axisStyle = {
    axisLine: false,
    tickLine: false,
    tick: { fill: "var(--muted)" },
    fontSize: 10,
    tickMargin: 8,
};

function getYAxisTicks(data: readonly LineChartPoint[], decimalPlaces?: number) {
    if (data.length === 0) return [];

    const scale = 10 ** (decimalPlaces ?? 0);
    const values = data.map(({ value }) => value * scale);

    return getNiceTickValues(
        [Math.min(...values), Math.max(...values)],
        5,
        decimalPlaces === undefined,
    ).map(tick => tick / scale);
}

export function LineChartCard({
    title,
    data,
    seriesLabel = title,
    color = "var(--accent)",
    summary,
    formatXAxisTick = label => label,
    formatTooltipLabel = formatXAxisTick,
    formatValue = defaultNumberFormat.format,
    formatYAxisTick = formatValue,
    yAxisDecimalPlaces,
    emptyMessage = "No data to display.",
    ariaLabel = title,
}: LineChartCardProps) {
    const hasData = data.length > 0;
    const ticks = getYAxisTicks(data, yAxisDecimalPlaces);
    const axisLabels = new Set(ticks.map(formatYAxisTick));
    const yTickFormatter = axisLabels.size === ticks.length ? formatYAxisTick : formatValue;

    function renderTooltip({ active, label, payload }: TooltipContentProps) {
        const value = payload[0]?.value;
        if (!active || typeof label !== "string" || typeof value !== "number") return null;

        return (
            <div role="status" className="rounded-xl border border-separator bg-overlay px-3 py-2 text-xs shadow-overlay">
                <p className="font-medium text-muted">{formatTooltipLabel(label)}</p>
                <div className="mt-1 flex items-center gap-2">
                    <span aria-hidden="true" className="size-2 rounded-full" style={{ backgroundColor: color }} />
                    <span className="text-muted">{seriesLabel}</span>
                    <span className="font-semibold tabular-nums">{formatValue(value)}</span>
                </div>
            </div>
        );
    }

    return (
        <Card className="@container min-w-0 gap-4 rounded-2xl border border-separator">
            <Card.Header className="flex-row flex-wrap items-center justify-between gap-x-3 gap-y-1">
                <Card.Title className="text-base">{title}</Card.Title>
                {hasData && (
                    <span className="inline-flex items-center gap-1.5 text-xs text-muted">
                        <span aria-hidden="true" className="size-3 rounded-full" style={{ backgroundColor: color }} />
                        {seriesLabel}
                    </span>
                )}
            </Card.Header>

            {hasData ? (
                <Card.Content className="min-w-0 gap-4">
                    {summary && (
                        <div>
                            <p className="text-lg leading-6 font-semibold tabular-nums">{summary.value}</p>
                            {summary.note && (
                                <Card.Description className="text-xs">{summary.note}</Card.Description>
                            )}
                        </div>
                    )}

                    <div className="h-44 @2xl:h-56 @4xl:h-64 [&_svg]:outline-offset-2 [&_svg]:outline-accent [&_svg:not(:focus-visible)]:outline-none">
                        <ResponsiveContainer width="100%" height="100%">
                            <LineChart
                                data={data}
                                margin={{ top: 8, right: 8, bottom: 0, left: 4 }}
                                aria-label={ariaLabel}
                            >
                                <CartesianGrid vertical={false} stroke="var(--muted)" strokeOpacity={0.15} />
                                <XAxis
                                    {...axisStyle}
                                    dataKey="label"
                                    interval="preserveStartEnd"
                                    minTickGap={12}
                                    tickFormatter={formatXAxisTick}
                                />
                                <YAxis
                                    {...axisStyle}
                                    width="auto"
                                    domain={[ticks[0], ticks[ticks.length - 1]]}
                                    ticks={ticks}
                                    tickFormatter={yTickFormatter}
                                />
                                <Tooltip
                                    content={renderTooltip}
                                    cursor={{ stroke: "var(--muted)", strokeDasharray: "4 4" }}
                                    isAnimationActive={false}
                                />
                                <Line
                                    name={seriesLabel}
                                    dataKey="value"
                                    type="linear"
                                    stroke={color}
                                    strokeWidth={2}
                                    dot={data.length === 1}
                                    activeDot={{ r: 5, stroke: "var(--surface)", strokeWidth: 2 }}
                                    animationDuration={450}
                                />
                            </LineChart>
                        </ResponsiveContainer>
                    </div>
                </Card.Content>
            ) : (
                <Card.Description className="py-8 text-center">{emptyMessage}</Card.Description>
            )}
        </Card>
    );
}
