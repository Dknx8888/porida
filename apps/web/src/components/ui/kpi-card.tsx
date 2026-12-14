"use client";

import { ArrowDown, ArrowUp } from "@gravity-ui/icons";
import { Card, Chip } from "@heroui/react";

const changeFormatter = Intl.NumberFormat("en-US", {
    style: "percent",
    signDisplay: "exceptZero",
    maximumFractionDigits: 1,
});

type KpiCardProps = {
    label: string;
    value: string;
    note?: string;
    changePercent?: number | null;
};

export function KpiCard({ label, value, note, changePercent }: KpiCardProps) {
    const change = changePercent ?? 0;
    const color = change > 0 ? "success" : change < 0 ? "danger" : "default";
    const ChangeArrow = change < 0 ? ArrowDown : ArrowUp;

    return (
        <Card>
            <Card.Header>
                <Card.Title className="text-sm font-medium">
                    {label}
                </Card.Title>
                {note && (
                    <Card.Description className="text-xs">{note}</Card.Description>
                )}
            </Card.Header>

            <Card.Content className="mt-auto flex-none flex-row flex-wrap items-center gap-2">
                <p className="text-3xl font-semibold tracking-tight tabular-nums">
                    {value}
                </p>

                {changePercent != null && (
                    <Chip className="ml-auto px-1.5" color={color} variant="soft" size="sm">
                        <Chip.Label className="flex items-center gap-1 tabular-nums">
                            {change !== 0 && (
                                <ChangeArrow className="size-3" aria-hidden="true" />
                            )}
                            {changeFormatter.format(change / 100)}
                        </Chip.Label>
                    </Chip>
                )}
            </Card.Content>
        </Card>
    );
}