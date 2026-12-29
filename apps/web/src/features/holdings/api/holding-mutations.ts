import { api } from "@/lib/api/client";
import { useMutation, useQueryClient } from '@tanstack/react-query'

async function createHolding(
    { portfolioId, ticker, shares }: { portfolioId: string, ticker: string, shares: number })
{
    const result = await api.POST("/api/portfolios/{id}/holdings", {
        params: { path: { id: portfolioId } },
        body: { ticker, shares }
    });

    if (!result.response.ok || !result.data) {
        const error = result.error;
    
        if (typeof error === "string") {
            throw new Error(error);
        }
    
        if (error && typeof error === "object" && "title" in error && typeof error.title === "string") {
            throw new Error(error.title);
        }
    
        throw new Error("Cannot create a holding.");
    }

    return result.data;
}

export function useCreateHolding() {
    const queryClient = useQueryClient();
    return useMutation({
        mutationFn: createHolding,

        // mutate: { portfolioId, ticker, shares }
        // So use object `variables` instead of `id`
        onSuccess: async (_data, variables) => {
            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "holdings"],
                exact: true
            })

            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "summary"],
                exact: true,
            });
        }
    })
}

async function updateHoldingShares(
    { portfolioId, holdingId, updatedShares }: { portfolioId: string, holdingId: string, updatedShares: number })
{
    const result = await api.PATCH("/api/portfolios/{id}/holdings/{holdingId}", {
        params: { path: { id: portfolioId, holdingId } },
        body: {shares: updatedShares}
    })

    if (!result.response.ok) {
        throw new Error(result.error || "Cannot update the shares.")
    }
}

export function useUpdateHoldingShares() {
    const queryClient = useQueryClient();
    return useMutation({
        mutationFn: updateHoldingShares,

        // `onSuccess` refreshes the list the table is showing, cached under ["portfolios", variables.portfolioId, "holdings"]
        // Do not add holdingId to the key else `exact: true` would prevent it from matching the table’s query.
        onSuccess: async (_data, variables) => {
            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "holdings"],
                exact: true
            });

            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "summary"],
                exact: true,
            });
        }
    })
}

async function deleteHolding(
    { portfolioId, holdingId }: { portfolioId: string; holdingId: string }
) {
    const result = await api.DELETE("/api/portfolios/{id}/holdings/{holdingId}", {
        params: { path: { id: portfolioId, holdingId } },
    });

    if (!result.response.ok) {
        throw new Error("Cannot delete the holding.");
    }
}

export function useDeleteHolding() {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: deleteHolding,
        onSuccess: async (_data, variables) => {
            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "holdings"],
                exact: true,
            });

            await queryClient.invalidateQueries({
                queryKey: ["portfolios", variables.portfolioId, "summary"],
                exact: true,
            });
        },
    });
}
