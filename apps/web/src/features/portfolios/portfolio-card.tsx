import { Button, Card, Typography, Dropdown, Label, TextField, Form, Input, AlertDialog } from '@heroui/react';
import { Ellipsis } from '@gravity-ui/icons'
import NextLink from "next/link"
import { useState } from 'react';
import { useRenamePortfolio, useDeletePortfolio } from './api/portfolio-mutations';
import { usePortfolioSummary } from './api/portfolio-queries';

type PortfolioCardProps = {
    id: string;
    name: string;
};

const currencyFormatter = new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
});

const percentFormatter = new Intl.NumberFormat("en-US", {
    style: "percent",
    signDisplay: "exceptZero",
    maximumFractionDigits: 1,
});

export function PortfolioCard({ id, name }: PortfolioCardProps) {

    const [draftName, setDraftName] = useState<string | null>(null);
    const [isDeleteOpen, setIsDeleteOpen] = useState(false);
    
    const isRenaming = draftName !== null;
    const renameMutation = useRenamePortfolio();
    const deleteMutation = useDeletePortfolio();

    const {
        data: summary,
        isPending: isSummaryPending,
        isError: isSummaryError
    } = usePortfolioSummary(id);

    const amount = summary?.portfolioValue;
    const rate = summary?.thirtyDayReturn?.rate;
    const holdingsCount = Number(summary?.holdingsCount ?? 0);
    const pricedHoldingsCount = Number(summary?.pricedHoldingsCount ?? 0);

    const formattedPortfolioValue = amount == null
        ? "-"
        : currencyFormatter.format(Number(amount));

    const formattedReturn = rate == null
        ? "-"
        : percentFormatter.format(Number(rate));

    const returnColor = rate == null
        ? "text-muted"
        : formattedReturn.startsWith("+")
            ? "text-success"
            : formattedReturn.startsWith("-")
                ? "text-danger"
                : "text-muted";

    return (
        <Card className='isolate'>
            {!isRenaming && <NextLink
                href={`/portfolios/${id}`}
                aria-label={`Open ${name}`}
                // rounded-[inherit] etc. for the keyboard tab outline
                className="absolute inset-0 z-10
                rounded-[inherit] outline-none
                focus-visible:ring-2 focus-visible:ring-accent"
            />}
            <Card.Header className='flex-row justify-between items-center gap-2'>

                {isRenaming ? (
                    <Form
                        className="min-w-0 flex-1"
                        onSubmit={(e) => {
                            e.preventDefault();

                            const newName = draftName?.trim();
                            if (!newName || renameMutation.isPending) return;

                            if (newName === name) {
                                setDraftName(null);
                                return;
                            }

                            renameMutation.mutate(
                                { id, newName },
                                { onSuccess: () => setDraftName(null) }
                            );
                        }}
                    >
                        <TextField
                            aria-label="Portfolio name"
                            name="portfolioName"
                            value={draftName ?? ""}
                            onChange={setDraftName}
                        >
                            <Input
                                autoFocus
                                onKeyDown={(e) => {
                                    if (e.key === "Escape") {
                                        setDraftName(null);
                                    }
                                }}
                                className="text-xl font-semibold p-0 rounded-none focus-field-ring"
                            />
                        </TextField>
                    </Form>
                ) : (
                    <Card.Title className="text-xl font-semibold">{name}</Card.Title>
                )}

                <Dropdown>
                    <Button isIconOnly variant='ghost' aria-label='Portfolio Options' className="z-20 shrink-0">
                        <Ellipsis />
                    </Button>
                    <Dropdown.Popover>
                        <Dropdown.Menu onAction={
                            (key) => {
                                if (key === "rename") {
                                    setDraftName(name)
                                } else if (key === "delete") {
                                    setIsDeleteOpen(true)
                                }
                            }
                        }>
                            <Dropdown.Item id="rename" textValue='Rename'>
                                <Label>Rename</Label>
                            </Dropdown.Item>
                            <Dropdown.Item id="delete" textValue='Delete' variant='danger'>
                                <Label>Delete</Label>
                            </Dropdown.Item>
                        </Dropdown.Menu>
                    </Dropdown.Popover>
                </Dropdown>

            </Card.Header>

            <Card.Content>
                <div>
                    <Typography.Paragraph className="text-3xl" weight="semibold">
                        {isSummaryPending ? "…" : formattedPortfolioValue}
                    </Typography.Paragraph>

                    {isSummaryPending ? (
                        <p className="text-xs text-muted pt-2">Loading metrics…</p>
                    ) : summary ? (
                        <>
                            <div className="flex flex-wrap items-baseline gap-1 text-xs pt-2">
                                <p className={returnColor}>{formattedReturn}</p>
                                <p className="text-muted">· Past 30 days</p>

                                {holdingsCount === 0 ? (
                                    <p className="text-muted">· No holdings yet</p>
                                ) : pricedHoldingsCount < holdingsCount ? (
                                    <p className="text-muted">
                                        · {pricedHoldingsCount} of {holdingsCount} holdings priced
                                    </p>
                                ) : null}
                            </div>

                            {isSummaryError && (
                                <p className="text-xs text-danger pt-1" role="status">
                                    Could not refresh metrics.
                                </p>
                            )}
                        </>
                    ) : (
                        <p className="text-xs text-danger pt-2" role="status">
                            Could not load metrics.
                        </p>
                    )}
                </div>
            </Card.Content>

            <AlertDialog.Backdrop
                isOpen={isDeleteOpen} onOpenChange={setIsDeleteOpen}
            >
                <AlertDialog.Container>
                    <AlertDialog.Dialog>
                        <AlertDialog.Header>
                            <AlertDialog.Heading>Delete portfolio?</AlertDialog.Heading>
                        </AlertDialog.Header>
            
                        <AlertDialog.Body>
                            “{name}” and its holdings will be permanently deleted.
                        </AlertDialog.Body>
            
                        <AlertDialog.Footer>
                            <Button
                                variant="secondary"
                                isDisabled={deleteMutation.isPending}
                                onPress={() => setIsDeleteOpen(false)}
                            >
                                Cancel
                            </Button>
                            <Button
                                variant="danger"
                                isDisabled={deleteMutation.isPending}
                                onPress={() => deleteMutation.mutate(id, {
                                    onSuccess: () => setIsDeleteOpen(false),
                                })}
                            >
                                {deleteMutation.isPending ? "Deleting…" : "Delete portfolio"}
                            </Button>
                        </AlertDialog.Footer>
                    </AlertDialog.Dialog>
                </AlertDialog.Container>
            </AlertDialog.Backdrop>
        </Card>
    );
}
