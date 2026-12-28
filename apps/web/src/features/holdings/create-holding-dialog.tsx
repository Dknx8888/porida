"use client";

import { Plus } from "@gravity-ui/icons";
import { Button, ComboBox, Description, Form, Input, Label, ListBox, Modal, TextField } from "@heroui/react";
import { useState } from "react";
import { useSearchSecurities } from "@/features/securities/api/security-queries";
import { useCreateHolding } from "./api/holding-mutations";

export function CreateHoldingDialog({ portfolioId }: { portfolioId: string }) {
    return (
        <Modal>
            <Button size="sm"><Plus /> Add Holding</Button>

            <Modal.Backdrop>
                <Modal.Container>
                    <Modal.Dialog>
                        {({ close }) => (
                            <>
                                <Modal.CloseTrigger />
                                <Modal.Header>
                                    <Modal.Heading>Add Holding</Modal.Heading>
                                </Modal.Header>
                                <Modal.Body>
                                    <CreateHoldingForm portfolioId={portfolioId} onCreated={close} />
                                </Modal.Body>
                            </>
                        )}
                    </Modal.Dialog>
                </Modal.Container>
            </Modal.Backdrop>
        </Modal>
    );
}

function CreateHoldingForm({ portfolioId, onCreated }: { portfolioId: string; onCreated: () => void; })
{
    const mutation = useCreateHolding();
    const [tickerQuery, setTickerQuery] = useState("");
    const [selectedTicker, setSelectedTicker] = useState<string | null>(null);
    const { data: matches = [], isFetching, isError } = useSearchSecurities(tickerQuery);
    const [sharesText, setSharesText] = useState("");
    const shares = Number(sharesText);
    const canSubmit =
        selectedTicker !== null && Number.isFinite(shares) && shares > 0 && !mutation.isPending;

    return (
        <Form
            className="flex flex-col gap-4"
            onSubmit={(event) => {
                event.preventDefault();
                if (!canSubmit) return;

                mutation.mutate(
                    { portfolioId, ticker: selectedTicker, shares },
                    { onSuccess: onCreated },
                );
            }}
        >
            <ComboBox
                fullWidth
                isRequired
                name="ticker"
                menuTrigger="input"
                allowsEmptyCollection
                items={matches}
                inputValue={tickerQuery}
                onInputChange={(text) => {
                    setTickerQuery(text);
                    setSelectedTicker(null);
                }}
                value={selectedTicker}
                onChange={(key) => {
                    const ticker = key === null ? null : String(key);
                    setSelectedTicker(ticker);
                    if (ticker !== null) setTickerQuery(ticker);
                }}
            >
                <Label>Ticker</Label>
                <ComboBox.InputGroup>
                    <Input placeholder="Search tickers" />
                    <ComboBox.Trigger />
                </ComboBox.InputGroup>
                <ComboBox.Popover className="w-(--trigger-width)">
                    <ListBox
                        renderEmptyState={() => {
                            if (isFetching) return "Searching…";
                            if (isError) return "Could not load tickers.";
                            return tickerQuery.trim() ? "No matching tickers." : "Type a ticker to search.";
                        }}
                    >
                        {matches.map(({ ticker, name }) => (
                            <ListBox.Item key={ticker} id={ticker} textValue={ticker}>
                                <div className="flex min-w-0 flex-1 items-baseline gap-2">
                                    <Label className="shrink-0">{ticker}</Label>
                                    <Description className="min-w-0 truncate">{name}</Description>
                                </div>
                                <ListBox.ItemIndicator />
                            </ListBox.Item>
                        ))}
                    </ListBox>
                </ComboBox.Popover>
            </ComboBox>

            <TextField isRequired name="shares" value={sharesText} onChange={setSharesText}>
                <Label>Shares</Label>
                <Input inputMode="decimal" placeholder="12.5" />
            </TextField>

            {mutation.isError && (
                <p role="alert" className="text-sm text-danger">{mutation.error.message}</p>
            )}

            <Button type="submit" isDisabled={!canSubmit} className="self-center">
                {mutation.isPending ? "Adding…" : "Create Holding"}
            </Button>
        </Form>
    );
}
