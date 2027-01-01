-- Local development only. Pass an existing guest ID with psql -v guest_session_id=...
-- Run from the repository root after migrating portfolio ownership.
\set ON_ERROR_STOP on
BEGIN;

-- Lock the session before checking for portfolios so concurrent runs serialize.
CREATE TEMP TABLE sample_guest (id uuid) ON COMMIT DROP;
INSERT INTO sample_guest VALUES ((
    SELECT id FROM public.guest_session
    WHERE id = :'guest_session_id'::uuid AND expires_at > clock_timestamp()
    FOR UPDATE
));

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM sample_guest WHERE id IS NULL) THEN
        RAISE EXCEPTION 'Guest session missing or expired.';
    END IF;
    IF EXISTS (SELECT 1 FROM public.portfolio p JOIN sample_guest g ON p.guest_session_id = g.id) THEN
        RAISE EXCEPTION 'This guest already has portfolios. Use a new guest session.';
    END IF;
END;
$$;

CREATE TEMP TABLE sample_holdings (
    portfolio_name text NOT NULL,
    ticker text NOT NULL,
    security_name text NOT NULL,
    sector text,
    is_etf boolean NOT NULL,
    shares numeric(20,8) NOT NULL,
    PRIMARY KEY (portfolio_name, ticker)
) ON COMMIT DROP;

INSERT INTO sample_holdings VALUES
    ('Technology', 'AAPL', 'Apple Inc.', 'Information Technology', false, 8),
    ('Technology', 'MSFT', 'Microsoft', 'Information Technology', false, 4),
    ('Technology', 'NVDA', 'Nvidia', 'Information Technology', false, 12),
    ('Across Sectors', 'JPM', 'JPMorgan Chase', 'Financials', false, 5),
    ('Across Sectors', 'JNJ', 'Johnson & Johnson', 'Health Care', false, 7),
    ('Across Sectors', 'KO', 'Coca-Cola', 'Consumer Staples', false, 15),
    ('Across Sectors', 'XOM', 'ExxonMobil', 'Energy', false, 9),
    ('Across Sectors', 'HD', 'Home Depot', 'Consumer Discretionary', false, 3),
    ('Funds and Stocks', 'VOO', 'Vanguard S&P 500 ETF', NULL, true, 3.5),
    ('Funds and Stocks', 'QQQ', 'Invesco QQQ Trust', NULL, true, 1.25),
    ('Funds and Stocks', 'AAPL', 'Apple Inc.', 'Information Technology', false, 2.5),
    ('Funds and Stocks', 'KO', 'Coca-Cola', 'Consumer Staples', false, 6);

INSERT INTO public.security AS s (ticker, name, sector, is_etf, currency)
SELECT DISTINCT ticker, security_name, sector, is_etf, 'USD'
FROM sample_holdings
ORDER BY ticker
ON CONFLICT (ticker) DO UPDATE SET
    sector = COALESCE(s.sector, EXCLUDED.sector),
    is_etf = COALESCE(s.is_etf, EXCLUDED.is_etf)
WHERE (s.sector IS NULL AND EXCLUDED.sector IS NOT NULL) OR s.is_etf IS NULL;

WITH created AS (
    INSERT INTO public.portfolio (guest_session_id, name)
    SELECT DISTINCT g.id, h.portfolio_name
    FROM sample_guest g CROSS JOIN sample_holdings h
    RETURNING id, name
)
INSERT INTO public.holding (portfolio_id, security_id, shares)
SELECT p.id, s.id, h.shares
FROM created p
JOIN sample_holdings h ON h.portfolio_name = p.name
JOIN public.security s ON s.ticker = h.ticker;

COMMIT;
