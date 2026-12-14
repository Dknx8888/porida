"use client"

import { Modal, Button, Form, Input, Label, TextField } from "@heroui/react"
import { Plus } from "@gravity-ui/icons"
import { useCreatePortfolio } from "./api/portfolio-mutations"
import { useState } from "react"

type CreatePortfolioFormProps = {
    onCreated: () => void
}

export function CreatePortfolioDialog() {
    return (
        <Modal>
            <Button><Plus /> Add</Button>
            <Modal.Backdrop>
                <Modal.Container>
                    <Modal.Dialog>
                        {({ close }) => (
                            <>
                                <Modal.CloseTrigger />
                    
                                <Modal.Header>
                                    <Modal.Heading>Create Portfolio</Modal.Heading>
                                </Modal.Header>
                    
                                <Modal.Body>
                                    <CreatePortfolioForm onCreated={close} />
                                </Modal.Body>
                            </>
                        )}
                    </Modal.Dialog>
                </Modal.Container>
            </Modal.Backdrop>
        </Modal>
    )
}

function CreatePortfolioForm({ onCreated }: CreatePortfolioFormProps) {
    const mutation = useCreatePortfolio();
    
    const [name, setName] = useState("");
    
    return (
        <Form
            className="flex flex-col gap-6"
            onSubmit={(e) => {
                e.preventDefault(); // Stops the browser's normal form nav
                const trimmedName = name.trim();
                if (!trimmedName || mutation.isPending) return;
                mutation.mutate(trimmedName, {
                    onSuccess: onCreated,
                });
            }}
        >
            <div className="w-full">
                <TextField
                    isRequired
                    name="portfolioName"
                    value={name}
                    onChange={(newName) => setName(newName)}
                >
                    <Label>Name</Label>
                    <Input placeholder="Long Term Investments" />
                </TextField>
            </div>
            <Button
                type="submit"
                isDisabled={!name.trim() || mutation.isPending}
                className="self-center"
            >
                Create Portfolio</Button>
        </Form>
    );
}