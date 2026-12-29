BEGIN;

CREATE TEMP TABLE sp500_constituents (
    symbol text PRIMARY KEY,
    security_name text,
    gics_sector text NOT NULL,
    gics_sub_industry text,
    headquarters_location text,
    date_added text,
    cik text,
    founded text,
    exchange text
) ON COMMIT DROP;

\copy sp500_constituents FROM 'database/seeds/sp500-constituents.csv' WITH (FORMAT CSV, HEADER TRUE)

UPDATE public.security AS s
SET sector = c.gics_sector,
    is_etf = FALSE
FROM sp500_constituents AS c
WHERE s.ticker = upper(btrim(c.symbol));

COMMIT;