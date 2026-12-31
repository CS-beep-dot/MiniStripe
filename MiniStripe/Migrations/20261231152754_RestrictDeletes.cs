using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniStripe.Migrations
{
    /// <inheritdoc />
    public partial class RestrictDeletes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entries_Accounts_AccountId",
                table: "Entries");

            migrationBuilder.DropForeignKey(
                name: "FK_Entries_LedgerTransactions_LedgerTransactionId",
                table: "Entries");

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_Accounts_AccountId",
                table: "Entries",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_LedgerTransactions_LedgerTransactionId",
                table: "Entries",
                column: "LedgerTransactionId",
                principalTable: "LedgerTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entries_Accounts_AccountId",
                table: "Entries");

            migrationBuilder.DropForeignKey(
                name: "FK_Entries_LedgerTransactions_LedgerTransactionId",
                table: "Entries");

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_Accounts_AccountId",
                table: "Entries",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_LedgerTransactions_LedgerTransactionId",
                table: "Entries",
                column: "LedgerTransactionId",
                principalTable: "LedgerTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
