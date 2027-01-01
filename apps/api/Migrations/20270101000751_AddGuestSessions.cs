using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Porida.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "guest_session_id",
                schema: "public",
                table: "portfolio",
                type: "uuid",
                nullable: false);

            migrationBuilder.CreateTable(
                name: "guest_session",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_guest_session", x => x.id);
                    table.CheckConstraint("ck_guest_session_expiration_after_creation", "expires_at > created_at");
                });

            migrationBuilder.CreateIndex(
                name: "ix_portfolio_guest_session_id",
                schema: "public",
                table: "portfolio",
                column: "guest_session_id");

            migrationBuilder.CreateIndex(
                name: "ix_guest_session_expires_at",
                schema: "public",
                table: "guest_session",
                column: "expires_at");

            migrationBuilder.AddForeignKey(
                name: "fk_portfolio_guest_session",
                schema: "public",
                table: "portfolio",
                column: "guest_session_id",
                principalSchema: "public",
                principalTable: "guest_session",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_portfolio_guest_session",
                schema: "public",
                table: "portfolio");

            migrationBuilder.DropTable(
                name: "guest_session",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "ix_portfolio_guest_session_id",
                schema: "public",
                table: "portfolio");

            migrationBuilder.DropColumn(
                name: "guest_session_id",
                schema: "public",
                table: "portfolio");
        }
    }
}
