import { api } from "@/lib/api/client";
import { useQuery } from '@tanstack/react-query'

async function getHoldings(id: string) {
    const result = await api.GET("/api/portfolios/{id}/holdings", {
        params: {
            path: {id}
        }
    })

    if (result.response.status === 404) { return null; }

    if (!result.response.ok || !result.data) {
        throw new Error("Cannot get holdings.")
    }

    return result.data;
}

export function useHoldings(id: string) {
    return useQuery({
        queryKey: ['portfolios', id, 'holdings'],
        queryFn: () => getHoldings(id)
    })
}