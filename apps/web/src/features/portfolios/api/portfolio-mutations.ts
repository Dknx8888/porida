import { api } from "@/lib/api/client";
import { useMutation, useQueryClient } from '@tanstack/react-query'

async function createPortfolio(newName: string) {
    const result = await api.POST("/api/portfolios", {
        body: {
            name: newName
        }
    });

    if (!result.response.ok || !result.data) {
        throw new Error("Cannot create a portfolio.")
    }
    
    return result.data;
}

export function useCreatePortfolio() {
    // This retrieves the existing cache used by the homepage and sidebar
    const queryClient = useQueryClient();
    return useMutation({
        mutationFn: createPortfolio,
        // invalidateQueries tells TanStack Query: “The data you saved for these queries may be out of date.”, marking the cached list as stale
        // If a view is using one of those queries, TanStack runs its GET request again in the background. When that request returns a new portfolio, the view updates without a page reload.
        // Queries that aren’t in use stay cached and marked stale, so they can refresh when you visit those views again.
        onSuccess: async () => {
            await queryClient.invalidateQueries({
                queryKey: ["portfolios"],
                exact: true
            })
        }
    });
}

async function renamePortfolio({ id, newName }: { id: string; newName: string }) {
    const result = await api.PATCH("/api/portfolios/{id}", {
        params: { path: {id} },
        body: { name: newName }
    })

    if (!result.response.ok || !result.data) {
        throw new Error("Cannot rename the portfolio.")
    }
    
    return result.data;
}

export function useRenamePortfolio() {
    const queryClient = useQueryClient();
    return useMutation({
        mutationFn: renamePortfolio,
        onSuccess: async (updatedPortfolio) => {
            await queryClient.invalidateQueries({
                queryKey: ["portfolios", updatedPortfolio.id], // portfolios/{id}
                exact: true
            })

            // Update the list
            await queryClient.invalidateQueries({
                queryKey: ["portfolios"],
                exact: true
            })
        }
    })
}

async function deletePortfolio(id: string) {
    const result = await api.DELETE("/api/portfolios/{id}", {
        params: { path: {id} }
    })

    if (!result.response.ok) {
        throw new Error("Cannot delete the portfolio.")
    }
}

export function useDeletePortfolio() {
    const queryClient = useQueryClient();
    return useMutation({
        mutationFn: deletePortfolio,

        // Remove portfolio in the details page from cache also
        // _data is what deletePortfolio returned - nothing.
        // id is what passsed into mutate(id)
        onSuccess: async (_data, id) => {
            queryClient.removeQueries({
                queryKey: ["portfolios", id],
                exact: true,
            });
            
            await queryClient.invalidateQueries({
                queryKey: ["portfolios"],
                exact: true
            })
        }
    });
}





