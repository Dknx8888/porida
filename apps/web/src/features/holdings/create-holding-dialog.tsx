"use client";

import { Plus } from "@gravity-ui/icons";
import { Button, Form, Input, Label, Modal, TextField } from "@heroui/react";
import { useState } from "react";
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
    const [ticker, setTicker] = useState("");
    const [sharesText, setSharesText] = useState("");
    const shares = Number(sharesText);
    const canSubmit =
        ticker.trim() !== "" && Number.isFinite(shares) && shares > 0 && !mutation.isPending;

    return (
        <Form
            className="flex flex-col gap-4"
            onSubmit={(event) => {
                event.preventDefault();
                if (!canSubmit) return;

                mutation.mutate(
                    { portfolioId, ticker: ticker.trim(), shares },
                    { onSuccess: onCreated },
                );
            }}
        >
            <TextField isRequired name="ticker" value={ticker} onChange={setTicker}>
                <Label>Ticker</Label>
                <Input placeholder="VOO" />
            </TextField>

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