# PoRiDa (Portfolio Risk Dashboard)

PoRiDa is a web application for tracking stock portfolios and understanding their value and risk. It is useful when users want to try out hypothetical stock portfolios using live market data to understand the performance without risking real cash.

**Status:** PoRiDa is still in development. The updates may feel slow because I started this project to learn portfolio analytics by building the calculations and the dashboard myself, as well as learning more about the tech stack. Right now, portfolio tracking and valuation work locally, and risk metrics and a hosted demo are planned.

Portfolio Details:

![PoRiDa portfolio details showing portfolio value, price coverage, and holdings](assets/Portfolio_Details.png)

Portfolio Homepage:

![PoRiDa homepage showing three demo portfolios](assets/Portfolio_Dashboard.png)

*The amounts and 30-day changes on the homepage cards are placeholders.*

## How to run locally

Follow the [development setup guide](docs/setup.md).
Also check out the [architecture docs](docs/architecture)! I had fun and learned a lot making them.

## What's working

- Create, rename, and delete portfolios.
- Add and remove holdings, and edit share counts.
- View each holding’s latest stored closing price and market value.
- See the total value of priced holdings and how many holdings have price data.
- Calculate 30-day return and annualized volatility.
- Show how much of a portfolio’s value is concentrated in its largest holding.

## What’s next

- A line graph for historical portfolio value along with S&P 500 performance for comparison.
- A pie chart for the proportions of the shares, maybe in terms of sectors?
- Support real stock and ETF tickers with imported daily price history.
- Sidebar with icons.
- Notification center with alerts when a portfolio has problems.
- Profile settings.
- **Publish a live demo with sample portfolios.**
- Then have account sign-ins.

**Stack:** Next.js, React, TypeScript, HeroUI, ASP.NET Core, Entity Framework Core, and PostgreSQL.
