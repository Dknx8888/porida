# PoRiDa (Portfolio Risk Dashboard)

PoRiDa is a web application for tracking stock portfolios and understanding their value and risk. It is useful when users want to try out hypothetical stock portfolios using live market data to understand the performance without risking real cash.

**Status:** PoRiDa is still in development. The updates may feel slow because I started this project to learn portfolio analytics by building the calculations and the dashboard along with learning about development progress tracking, as well as learning more about the tech stack. Right now, portfolio tracking and valuation work locally, and risk metrics and a hosted demo are planned. At the moment the sector data is taken from the [DataHub S&P 500 Companies dataset](https://github.com/datasets/s-and-p-500-companies) until I find another API or a better solution to get all sector classifications live.

Portfolio Details:

![PoRiDa portfolio details showing portfolio value, price coverage, and holdings](assets/Portfolio_Details.png)

Portfolio Homepage:

![PoRiDa homepage showing three demo portfolios](assets/Portfolio_Dashboard.png)

*The amounts and 30-day changes on the homepage cards are placeholders.*

## How to run locally

Follow the [development setup guide](docs/setup.md).
Also check out the [architecture docs](docs/architecture)! I had fun and learned a lot making them.

## Progress & Roadmap
See [PoRiDa Roadmap](https://github.com/users/Dknx8888/projects/2). Progress is tracked there.

**Stack:** Next.js, React, TypeScript, HeroUI, ASP.NET Core, Entity Framework Core, and PostgreSQL.
