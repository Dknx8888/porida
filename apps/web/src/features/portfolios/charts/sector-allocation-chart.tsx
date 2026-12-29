import { PieChartCard } from "@/components/ui/pie-chart-card";
import type { components } from "@/lib/api/schema";

type SectorAllocationChartProps = Pick<
    components["schemas"]["PortfolioSummaryDto"],
    "sectorAllocation" | "pricedHoldingsCount" | "holdingsCount"
>;

const usd = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" });
const percent = new Intl.NumberFormat("en-US", { style: "percent", maximumFractionDigits: 1 });

function formatWeight(weight: number) {
    return weight > 0 && weight < 0.001 ? "<0.1%" : percent.format(weight);
}

export function SectorAllocationChart({
    sectorAllocation,
    pricedHoldingsCount,
    holdingsCount,
}: SectorAllocationChartProps) {
    const slices = sectorAllocation.map(({ category, weight, value }) => ({
        label: category,
        value: Number(weight),
        detail: usd.format(Number(value)),
        color: category === "Unclassified" ? "#8999ad" : undefined,
    }));
    const partial = Number(pricedHoldingsCount) < Number(holdingsCount);

    return (
        <PieChartCard
            title="Sector Allocation"
            data={slices}
            formatValue={formatWeight}
            note={partial ? `${pricedHoldingsCount} of ${holdingsCount} holdings priced` : undefined}
            emptyMessage={Number(holdingsCount) === 0
                ? "Add a holding to see its allocation."
                : "No priced holdings available for allocation."}
            ariaLabel="Share of priced holdings by sector or fund category"
        />
    );
}
