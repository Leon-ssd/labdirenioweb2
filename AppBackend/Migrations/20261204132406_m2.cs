using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppBackend.Migrations;

/// <inheritdoc />
public partial class _20261204132406_m2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_input_details_article_entitys_ArticleEntityId",
            table: "input_details");

        migrationBuilder.DropForeignKey(
            name: "FK_input_details_inputs_InputId",
            table: "input_details");

        migrationBuilder.AlterColumn<int>(
            name: "depends_of",
            table: "budget_lines",
            type: "integer",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AddForeignKey(
            name: "FK_input_details_article_entitys_ArticleEntityId",
            table: "input_details",
            column: "ArticleEntityId",
            principalTable: "article_entitys",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_input_details_inputs_InputId",
            table: "input_details",
            column: "InputId",
            principalTable: "inputs",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_input_details_article_entitys_ArticleEntityId",
            table: "input_details");

        migrationBuilder.DropForeignKey(
            name: "FK_input_details_inputs_InputId",
            table: "input_details");

        migrationBuilder.AlterColumn<int>(
            name: "depends_of",
            table: "budget_lines",
            type: "integer",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_input_details_article_entitys_ArticleEntityId",
            table: "input_details",
            column: "ArticleEntityId",
            principalTable: "article_entitys",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_input_details_inputs_InputId",
            table: "input_details",
            column: "InputId",
            principalTable: "inputs",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
