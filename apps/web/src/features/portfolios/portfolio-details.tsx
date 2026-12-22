"use client";

import { Button } from "@heroui/react";
import { usePortfolio } from "./api/portfolio-queries";
import { TitleBar } from "@/components/layout/titlebar";
import { PencilToSquare } from "@gravity-ui/icons";
import { HoldingsTable } from "../holdings/holdings-table";
import { PortfolioKpis } from "./portfolio-kpis";
import { PortfolioCharts } from "./charts/portfolio-charts";

// React supplies { id: "aaa" } when <PortfolioDetails id="aaa" />
// So PortfolioDetails(id: string) does not work
export function PortfolioDetails({ id }: { id: string }) {
    const { data, isPending, error } = usePortfolio(id)

    if (isPending) return <p>Loading portfolio...</p>
    if (error) return <p>Could not load portfolio.</p>
    if (data === null) return <p>Portfolio not found.</p>

    return (
        <div className="flex flex-col gap-6">
            <TitleBar
                title={data.name}
                action={<Button><PencilToSquare /> Edit</Button>}
            />

            <div className="flex flex-col gap-4">
                <PortfolioKpis id={id} />
                <PortfolioCharts id={id} />
                <HoldingsTable id={id} />
            </div>
        </div>
    );
}