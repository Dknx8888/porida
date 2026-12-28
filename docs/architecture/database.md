# Database Architecture

```mermaid
erDiagram
    portfolio ||..o{ holding : contains
    security ||..o{ holding : "appears in"
    security ||--o{ daily_price : has

    portfolio {
        uuid id PK
        text name
        timestamptz created_at
        timestamptz updated_at
    }

    holding {
        uuid id PK
        uuid portfolio_id FK
        uuid security_id FK
        numeric shares "numeric(20,8)"
    }

    security {
        uuid id PK
        text ticker UK
        text name
        text sector "nullable"
        text currency "USD only"
        boolean is_etf "nullable"
    }

    daily_price {
        uuid security_id PK, FK
        date date PK
        numeric close "numeric(20,8)"
        numeric adjusted_close "numeric(20,8)"
    }

    trading_session {
        date session_date PK
        timestamptz closes_at_utc
    }
```

- The `holding` table has the unique key pair of `portfolio_id` and `security_id`.
- `trading_session` matches dates to `daily_price` in app logic to check if a day is missing from the price history, using Alpaca's exchange calendar.

*Note the syntax here as I might sometimes forget*
| Syntax            | Meaning                      |
| ----------------- | ---------------------------- |
| `PK`              | Primary key                  |
| `FK`              | Foreign key                  |
| `UK`              | Unique key                   |
| \|\|              | Exactly one                  |
| `o{`              | Zero or many                 |
| `--` (solid line) | Identifying relationship     |
| `..` (dash line)  | Non-identifying relationship |