using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoumaPrinter.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20261225041617_QueueInvariants : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_PrinterStatus_TenantId_BootId",
            table: "PrinterStatus");

        migrationBuilder.DropIndex(
            name: "IX_PrinterCommands_TenantId_BootId",
            table: "PrinterCommands");

        migrationBuilder.DropIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey",
            table: "PrinterCommands");

        migrationBuilder.DropIndex(
            name: "IX_PrintAttempts_TenantId_BootId",
            table: "PrintAttempts");

        migrationBuilder.DropIndex(
            name: "IX_ApiTransactions_TenantId_CorrelationId",
            table: "ApiTransactions");

        migrationBuilder.CreateIndex(
            name: "IX_PrinterStatus_TenantId_BootId",
            table: "PrinterStatus",
            columns: new[] { "TenantId", "BootId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_BootId",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "BootId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "GroupKey" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_BootId",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "BootId" });

        migrationBuilder.CreateIndex(
            name: "IX_ApiTransactions_TenantId_CorrelationId",
            table: "ApiTransactions",
            columns: new[] { "TenantId", "CorrelationId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_PrinterStatus_TenantId_BootId",
            table: "PrinterStatus");

        migrationBuilder.DropIndex(
            name: "IX_PrinterCommands_TenantId_BootId",
            table: "PrinterCommands");

        migrationBuilder.DropIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey",
            table: "PrinterCommands");

        migrationBuilder.DropIndex(
            name: "IX_PrintAttempts_TenantId_BootId",
            table: "PrintAttempts");

        migrationBuilder.DropIndex(
            name: "IX_ApiTransactions_TenantId_CorrelationId",
            table: "ApiTransactions");

        migrationBuilder.CreateIndex(
            name: "IX_PrinterStatus_TenantId_BootId",
            table: "PrinterStatus",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_BootId",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "GroupKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_BootId",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApiTransactions_TenantId_CorrelationId",
            table: "ApiTransactions",
            columns: new[] { "TenantId", "CorrelationId" },
            unique: true);
    }
}
