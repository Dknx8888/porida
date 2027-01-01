using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Porida.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "portfolio",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_portfolio", x => x.id);
                    table.CheckConstraint("ck_portfolio_name_not_blank", "btrim(name) <> ''");
                });

            migrationBuilder.CreateTable(
                name: "security",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    ticker = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    sector = table.Column<string>(type: "text", nullable: true),
                    currency = table.Column<string>(type: "text", nullable: false),
                    is_etf = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_security", x => x.id);
                    table.CheckConstraint("ck_security_currency_usd", "currency = 'USD'");
                    table.CheckConstraint("ck_security_name_not_blank", "btrim(name) <> ''");
                    table.CheckConstraint("ck_security_sector_not_blank", "btrim(sector) <> ''");
                    table.CheckConstraint("ck_security_ticker_normalized", "ticker <> '' AND ticker = upper(btrim(ticker))");
                });

            migrationBuilder.CreateTable(
                name: "trading_session",
                schema: "public",
                columns: table => new
                {
                    session_date = table.Column<DateOnly>(type: "date", nullable: false),
                    closes_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trading_session", x => x.session_date);
                });

            migrationBuilder.CreateTable(
                name: "daily_price",
                schema: "public",
                columns: table => new
                {
                    security_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    close = table.Column<decimal>(type: "numeric(20,8)", nullable: false),
                    adjusted_close = table.Column<decimal>(type: "numeric(20,8)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_daily_price", x => new { x.security_id, x.date });
                    table.CheckConstraint("ck_daily_price_adjusted_close_positive", "adjusted_close > 0");
                    table.CheckConstraint("ck_daily_price_close_positive", "close > 0");
                    table.ForeignKey(
                        name: "fk_daily_price_security",
                        column: x => x.security_id,
                        principalSchema: "public",
                        principalTable: "security",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "holding",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    portfolio_id = table.Column<Guid>(type: "uuid", nullable: false),
                    security_id = table.Column<Guid>(type: "uuid", nullable: false),
                    shares = table.Column<decimal>(type: "numeric(20,8)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_holding", x => x.id);
                    table.CheckConstraint("ck_holding_shares_positive", "shares > 0");
                    table.ForeignKey(
                        name: "fk_holding_portfolio",
                        column: x => x.portfolio_id,
                        principalSchema: "public",
                        principalTable: "portfolio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_holding_security",
                        column: x => x.security_id,
                        principalSchema: "public",
                        principalTable: "security",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_holding_security_id",
                schema: "public",
                table: "holding",
                column: "security_id");

            migrationBuilder.CreateIndex(
                name: "uq_holding_portfolio_security",
                schema: "public",
                table: "holding",
                columns: new[] { "portfolio_id", "security_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_security_ticker",
                schema: "public",
                table: "security",
                column: "ticker",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "daily_price",
                schema: "public");

            migrationBuilder.DropTable(
                name: "holding",
                schema: "public");

            migrationBuilder.DropTable(
                name: "trading_session",
                schema: "public");

            migrationBuilder.DropTable(
                name: "portfolio",
                schema: "public");

            migrationBuilder.DropTable(
                name: "security",
                schema: "public");
        }
    }
}
