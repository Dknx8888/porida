/*
 * PoRiDa Database Schema
 *
 * Naming Conventions
 * ------------------
 * Tables and columns: singular snake_case
 *
 * Primary key : pk_<table>
 * Foreign key : fk_<table>_<referenced_table>
 * Unique      : uq_<table>_<columns>
 * Check       : ck_<table>_<rule>
 * Index       : ix_<table>_<columns>
 */

-- Guest sessions

CREATE TABLE public.guest_session (
    id uuid DEFAULT gen_random_uuid(),
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP, 
    expires_at timestamptz NOT NULL,
    
    CONSTRAINT pk_guest_session 
        PRIMARY KEY (id),
    
    CONSTRAINT ck_guest_session_expiration_after_creation
        CHECK (expires_at > created_at)
);

CREATE INDEX ix_guest_session_expires_at
    ON public.guest_session (expires_at);

-- Market data

CREATE TABLE public.security (
    id uuid DEFAULT gen_random_uuid(),
    ticker text NOT NULL,
    name text NOT NULL,
    sector text,
    currency text NOT NULL,
    is_etf boolean,
    
    CONSTRAINT pk_security 
        PRIMARY KEY (id),
    
    CONSTRAINT uq_security_ticker
        UNIQUE (ticker),
    
    CONSTRAINT ck_security_currency_usd 
        CHECK (currency = 'USD'),
    
    CONSTRAINT ck_security_name_not_blank 
        CHECK (btrim(name) <> ''),
    
    CONSTRAINT ck_security_sector_not_blank
        CHECK (btrim(sector) <> ''),
    
    CONSTRAINT ck_security_ticker_normalized
        CHECK (ticker <> '' AND ticker = upper(btrim(ticker)))
);
COMMENT ON COLUMN public.security.currency IS 'Currently only USD';

CREATE TABLE public.daily_price (
    security_id uuid NOT NULL,
    date date NOT NULL,
    close numeric(20,8) NOT NULL,
    adjusted_close numeric(20,8) NOT NULL,

    CONSTRAINT pk_daily_price 
        PRIMARY KEY (security_id, date),

    CONSTRAINT fk_daily_price_security
        FOREIGN KEY (security_id) REFERENCES public.security(id)
        ON DELETE CASCADE,
    
    CONSTRAINT ck_daily_price_adjusted_close_positive 
        CHECK (adjusted_close > 0),
    
    CONSTRAINT ck_daily_price_close_positive 
        CHECK (close > 0)
);

CREATE TABLE public.trading_session (
    session_date date,
    closes_at_utc timestamptz NOT NULL,
                                    
    CONSTRAINT pk_trading_session
        PRIMARY KEY (session_date)
);

-- Portfolio management

CREATE TABLE public.portfolio (
    id uuid DEFAULT gen_random_uuid(),
    guest_session_id uuid NOT NULL,
    name text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT pk_portfolio 
        PRIMARY KEY (id),
    
    CONSTRAINT fk_portfolio_guest_session
        FOREIGN KEY (guest_session_id) REFERENCES public.guest_session(id)
        ON DELETE CASCADE,
    
    CONSTRAINT ck_portfolio_name_not_blank 
        CHECK (btrim(name) <> '')
);

CREATE INDEX ix_portfolio_guest_session_id
    ON public.portfolio (guest_session_id);

CREATE TABLE public.holding (
    id uuid DEFAULT gen_random_uuid(),
    portfolio_id uuid NOT NULL,
    security_id uuid NOT NULL,
    shares numeric(20,8) NOT NULL,

    CONSTRAINT pk_holding 
        PRIMARY KEY (id),

    CONSTRAINT uq_holding_portfolio_security 
        UNIQUE (portfolio_id, security_id),
    
    CONSTRAINT ck_holding_shares_positive 
        CHECK (shares > 0),

    CONSTRAINT fk_holding_portfolio 
        FOREIGN KEY (portfolio_id) REFERENCES public.portfolio(id) 
        ON DELETE CASCADE,

    CONSTRAINT fk_holding_security 
        FOREIGN KEY (security_id) REFERENCES public.security(id)
);
