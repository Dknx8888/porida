import { Check, EllipsisVertical, Pencil, TrashBin, Xmark } from "@gravity-ui/icons";
import { AlertDialog, Button, Dropdown, Form, Input, Label, Table } from "@heroui/react";
import { useState } from "react";
import type { components } from "@/lib/api/schema";
import { useDeleteHolding, useUpdateHoldingShares } from "./api/holding-mutations";

type HoldingRowProps = {
    portfolioId: string;
    holding: components["schemas"]["HoldingDto"];
};

export function HoldingRow({ portfolioId, holding }: HoldingRowProps) {
    const { id: holdingId, shares, security: { ticker, name }, latestPrice } = holding;
    const close = latestPrice?.close;
    const priceDate = latestPrice
        ? new Date(latestPrice.date).toLocaleDateString("en-US", {
            month: "short",
            day: "numeric",
            timeZone: "UTC",
        })
        : null;
    const marketValue = close === undefined? null : Number(close) * Number(shares)
    const [draftShares, setDraftShares] = useState<string | null>(null);
    const [isDeleteOpen, setIsDeleteOpen] = useState(false);
    const updateMutation = useUpdateHoldingShares();
    const deleteMutation = useDeleteHolding();
    const updatedShares = Number(draftShares);
    const canSave = Number.isFinite(updatedShares) && updatedShares > 0 && !updateMutation.isPending;

    return (
        <Table.Row id={holdingId}>
            <Table.Cell>{ticker}</Table.Cell>
            <Table.Cell>{name}</Table.Cell>
            <Table.Cell className="text-right tabular-nums">
                {draftShares === null ? shares : (
                    <Form
                        className="grid justify-items-end gap-1"
                        onSubmit={(event) => {
                            event.preventDefault();
                            if (!canSave) return;
                            if (updatedShares === Number(shares)) {
                                setDraftShares(null);
                                return;
                            }
                            updateMutation.mutate({ portfolioId, holdingId, updatedShares }, {
                                onSuccess: () => setDraftShares(null),
                            });
                        }}
                    >
                        <div className="flex items-center gap-1">
                            <Input
                                aria-label={`${ticker} shares`}
                                type="number"
                                inputMode="decimal"
                                step="any"
                                min={0}
                                autoFocus
                                className="w-28 text-right"
                                value={draftShares}
                                disabled={updateMutation.isPending}
                                onChange={(event) => setDraftShares(event.currentTarget.value)}
                                onKeyDown={(event) => {
                                    if (event.key === "Escape") {
                                        event.preventDefault();
                                        event.stopPropagation();
                                        if (!updateMutation.isPending) setDraftShares(null);
                                    }
                                }}
                            />
                            <Button type="submit" isIconOnly size="sm" variant="ghost" aria-label="Save shares" isDisabled={!canSave}>
                                <Check aria-hidden="true" />
                            </Button>
                            <Button type="button" isIconOnly size="sm" variant="ghost" aria-label="Cancel edit"
                                isDisabled={updateMutation.isPending} onPress={() => setDraftShares(null)}>
                                <Xmark aria-hidden="true" />
                            </Button>
                        </div>
                        {updateMutation.error && <p role="alert" className="text-xs text-danger">{updateMutation.error.message}</p>}
                    </Form>
                )}
            </Table.Cell>
            <Table.Cell className="text-right">
                {close ?? "-"}
                {priceDate && (
                    <span className="block text-xs text-muted">
                        {priceDate}
                    </span>
                )}
            </Table.Cell>
            <Table.Cell className="text-right">{marketValue ?? '-'}</Table.Cell>
            <Table.Cell className="text-right">
                <Dropdown>
                    <Button
                        isIconOnly
                        size="sm"
                        variant="ghost"
                        aria-label={`${ticker} holding options`}
                        isDisabled={updateMutation.isPending || deleteMutation.isPending}
                    >
                        <EllipsisVertical aria-hidden="true" />
                    </Button>
                    <Dropdown.Popover>
                        <Dropdown.Menu onAction={(action) => {
                            if (action === "edit") {
                                updateMutation.reset();
                                setDraftShares(String(shares));
                            } else if (action === "delete") {
                                deleteMutation.reset();
                                setIsDeleteOpen(true);
                            }
                        }}>
                            <Dropdown.Item id="edit" textValue="Edit shares">
                                <Pencil aria-hidden="true" />
                                <Label>Edit shares</Label>
                            </Dropdown.Item>
                            <Dropdown.Item id="delete" textValue="Delete holding" variant="danger">
                                <TrashBin aria-hidden="true" />
                                <Label>Delete holding</Label>
                            </Dropdown.Item>
                        </Dropdown.Menu>
                    </Dropdown.Popover>
                </Dropdown>

                <AlertDialog.Backdrop
                    isOpen={isDeleteOpen}
                    onOpenChange={(open) => {
                        if (!deleteMutation.isPending) setIsDeleteOpen(open);
                    }}
                >
                    <AlertDialog.Container>
                        <AlertDialog.Dialog>
                            <AlertDialog.Header>
                                <AlertDialog.Heading>Delete holding?</AlertDialog.Heading>
                            </AlertDialog.Header>
                            <AlertDialog.Body>
                                <p>Remove {ticker} from this portfolio?</p>
                                {deleteMutation.error && <p role="alert" className="mt-2 text-sm text-danger">{deleteMutation.error.message}</p>}
                            </AlertDialog.Body>
                            <AlertDialog.Footer>
                                <Button variant="secondary" isDisabled={deleteMutation.isPending} onPress={() => setIsDeleteOpen(false)}>
                                    Cancel
                                </Button>
                                <Button
                                    variant="danger"
                                    isDisabled={deleteMutation.isPending}
                                    onPress={() => deleteMutation.mutate({ portfolioId, holdingId }, {
                                        onSuccess: () => setIsDeleteOpen(false),
                                    })}
                                >
                                    {deleteMutation.isPending ? "Deleting…" : "Delete holding"}
                                </Button>
                            </AlertDialog.Footer>
                        </AlertDialog.Dialog>
                    </AlertDialog.Container>
                </AlertDialog.Backdrop>
            </Table.Cell>
        </Table.Row>
    );
}
