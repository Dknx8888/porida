# Run PoRiDa locally

Run the commands from the repository root in Bash.

## 1. Install tools and initialize PostgreSQL

- **Ubuntu 22.04/24.04/26.04 or Ultramarine 43–45** — Use a regular account with sudo and systemd.
- **Windows x64** — Run Git Bash as Administrator for installation. Use PowerShell 5.1+, WinGet and PostgreSQL port 5432.

```bash
bash porida-setup.sh
```

The script installs .NET SDK 10, Node.js 24, Bun 1.4.2 and PostgreSQL 18.
Save the password you choose for `portfolio_app`.

Already have the tools and PostgreSQL running? Use `bash porida-setup.sh --db-only`
instead. Both modes apply [schema.sql](../database/schema.sql) only to an **empty** database.

## 2. Configure the app

Open a fresh terminal as your regular user.

```bash
bash porida-setup.sh --configure-api
bun install --frozen-lockfile
```

Enter the `portfolio_app` password and your Alpaca paper API keys. Instructions for getting the keys are at the "Generate API Keys" section [here](https://docs.alpaca.markets/us/docs/getting-started-with-alpaca-market-data), you do need to sign up for an account though.
Press Enter at the key ID prompt to keep existing keys or skip market data setup.
Adding holdings requires keys for the trading calendar and price history.

The script saves credentials in .NET User Secrets and creates
`apps/web/.env.local` if missing. The API defaults to `http://127.0.0.1:5100`.

## 3. Add sample data (optional)

```bash
bash porida-setup.sh --seed
```

This adds AAPL if missing and updates sector classifications for existing
tickers in the [S&P 500 dataset](../database/seeds/README.md).

## 4. Start PoRiDa

Run each command in a separate terminal.

```bash
bun run dev:api
```

```bash
bun run dev:web
```

Open the URL printed by Next.js. If you seeded AAPL, create a portfolio
and add AAPL as a holding to fetch its price history.

## Development commands

| Task | Command |
| --- | --- |
| Preview installation | `bash porida-setup.sh --plan` |
| Check tools and PostgreSQL | `bash porida-setup.sh --check` |
| Regenerate TypeScript types with the API running | `bun run --cwd apps/web generate:api` |
| Check formatting and lint | `bun run lint:api && bun run lint:web` |
| Build both apps | `bun run build:api && bun run build:web` |
