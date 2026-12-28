import { api } from "@/lib/api/client";
import { useQuery } from "@tanstack/react-query";

async function searchSecurities(q: string, signal: AbortSignal) {
    const result = await api.GET("/api/securities/search", {
        params: { query: { q } },
        signal,
    });

    if (!result.response.ok || !result.data) {
        throw new Error("Cannot get securities.");
    }

    return result.data;
}

export function useSearchSecurities(q: string) {
    const term = q.trim().toUpperCase();

    return useQuery({
        queryKey: ["securities", "search", term],
        queryFn: ({ signal }) => searchSecurities(term, signal),
        enabled: term.length > 0,
    });
}
