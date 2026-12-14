"use client";

import { Pagination, Table, EmptyState } from "@heroui/react";
import { Tray } from "@gravity-ui/icons";
import { useState } from "react";
import { useHoldings } from "./api/holding-queries";
import { CreateHoldingDialog } from "./create-holding-dialog";
import { HoldingRow } from "./holding-row";

const PAGE_SIZE = 10;

export function HoldingsTable({ id }: { id: string }) {
    const { data, isPending, error } = useHoldings(id);
    const [page, setPage] = useState(1);

    if (isPending) return <p>Loading holdings...</p>;
    if (error || !data) return <p>Could not load holdings.</p>;

    const pageCount = Math.max(1, Math.ceil(data.length / PAGE_SIZE));
    const currentPage = Math.min(page, pageCount);
    const start = (currentPage - 1) * PAGE_SIZE;
    const visibleHoldings = data.slice(start, start + PAGE_SIZE);

    return (
        <Table>
            <header className="flex items-center justify-between gap-4 px-4 py-3">
                <h2 className="text-lg font-semibold">Holdings</h2>
                <CreateHoldingDialog portfolioId={id} />
            </header>

            <Table.ScrollContainer>
                <Table.Content aria-label="Portfolio holdings">
                    <Table.Header>
                        <Table.Column isRowHeader>Ticker</Table.Column>
                        <Table.Column>Name</Table.Column>
                        <Table.Column className="text-right">Shares</Table.Column>
                        <Table.Column className="text-right">Last Close</Table.Column>
                        <Table.Column className="text-right">Market Value</Table.Column>
                        <Table.Column id="actions" className="w-12">
                            <span className="sr-only">Actions</span>
                        </Table.Column>
                    </Table.Header>

                    <Table.Body
                        items={visibleHoldings}
                        renderEmptyState={() => (
                            <EmptyState className="flex min-h-40 w-full flex-col items-center justify-center gap-4 px-4 py-8 text-center">
                                <Tray aria-hidden="true" className="size-6 text-muted" />
                                <span className="text-sm text-muted">No holdings found</span>
                            </EmptyState>
                        )}
                    >
                        {(holding) => (
                            <HoldingRow portfolioId={id} holding={holding} />
                        )}
                    </Table.Body>
                </Table.Content>
            </Table.ScrollContainer>

            {data.length > 0 && (
                <Table.Footer>
                    <Pagination
                        aria-label="Holdings pages"
                        size="sm"
                        className="w-full flex-wrap justify-between gap-2"
                    >
                        <Pagination.Summary aria-live="polite">
                            {start + 1}–{start + visibleHoldings.length} of {data.length} holdings
                        </Pagination.Summary>

                        <Pagination.Content>
                            <Pagination.Item>
                                <Pagination.Previous
                                    isDisabled={currentPage === 1}
                                    onPress={() => setPage(currentPage - 1)}
                                >
                                    <Pagination.PreviousIcon /> Previous
                                </Pagination.Previous>
                            </Pagination.Item>
                            <Pagination.Item>
                                <Pagination.Next
                                    isDisabled={currentPage === pageCount}
                                    onPress={() => setPage(currentPage + 1)}
                                >
                                    Next <Pagination.NextIcon />
                                </Pagination.Next>
                            </Pagination.Item>
                        </Pagination.Content>
                    </Pagination>
                </Table.Footer>
            )}
        </Table>
    );
}
