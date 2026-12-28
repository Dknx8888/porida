# PoRiDa

This documentation ~~follows~~ plans to follow a shortened [arc42](https://docs.arc42.org/home/) structure.

The C4 model is used to visualize the software architecture of PoRiDa. 

## System Context

```mermaid
C4Context
    title System Context Diagram for PoRiDa
    
    Person(investor, "Investor", "Students and new or experienced investors who want to develop portfolio analysis skills")
    System(porida, "PoRiDa", "A web application for tracking stock portfolios and analyzing their performance and risk")
    System_Ext(alpaca, "Alpaca", "Provides stock market data and trading calendar information.")

    Rel(investor, porida, "Manages and analyzes portfolio through")
    Rel(porida, alpaca, "Requests market data from")

    UpdateLayoutConfig($c4ShapeInRow="1")
```
