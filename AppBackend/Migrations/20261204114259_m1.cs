using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AppBackend.Migrations;

/// <inheritdoc />
public partial class _20261204114259_m1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "budget_lines",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                depends_of = table.Column<int>(type: "integer", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_budget_lines", x => x.Id);
                table.ForeignKey(
                    name: "FK_budget_lines_budget_lines_depends_of",
                    column: x => x.depends_of,
                    principalTable: "budget_lines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "entitys",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                ContactNumber = table.Column<int>(type: "integer", nullable: false),
                Address = table.Column<string>(type: "text", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_entitys", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "people",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FirstName = table.Column<string>(type: "text", nullable: true),
                LastName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<int>(type: "integer", nullable: false),
                Phone = table.Column<int>(type: "integer", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_people", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "suppliers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nit = table.Column<int>(type: "integer", nullable: false),
                CompanyName = table.Column<string>(type: "text", nullable: true),
                Phone = table.Column<int>(type: "integer", nullable: false),
                Email = table.Column<string>(type: "text", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_suppliers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "articles",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                budget_line_id = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_articles", x => x.Id);
                table.ForeignKey(
                    name: "FK_articles_budget_lines_budget_line_id",
                    column: x => x.budget_line_id,
                    principalTable: "budget_lines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "customers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PersonId = table.Column<int>(type: "integer", nullable: false),
                LastName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<int>(type: "integer", nullable: false),
                Phone = table.Column<int>(type: "integer", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customers", x => x.Id);
                table.ForeignKey(
                    name: "FK_customers_people_PersonId",
                    column: x => x.PersonId,
                    principalTable: "people",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                entity_id = table.Column<int>(type: "integer", nullable: false),
                PersonId = table.Column<int>(type: "integer", nullable: false),
                Username = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                Password = table.Column<string>(type: "text", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
                table.ForeignKey(
                    name: "FK_users_entitys_entity_id",
                    column: x => x.entity_id,
                    principalTable: "entitys",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_users_people_PersonId",
                    column: x => x.PersonId,
                    principalTable: "people",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "inputs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SupplierId = table.Column<int>(type: "integer", nullable: false),
                EntityId = table.Column<int>(type: "integer", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                TotalPrice = table.Column<decimal>(type: "numeric", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inputs", x => x.Id);
                table.ForeignKey(
                    name: "FK_inputs_entitys_EntityId",
                    column: x => x.EntityId,
                    principalTable: "entitys",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_inputs_suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "article_entitys",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                article_id = table.Column<int>(type: "integer", nullable: false),
                entity_id = table.Column<int>(type: "integer", nullable: false),
                Stock = table.Column<int>(type: "integer", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_article_entitys", x => x.Id);
                table.ForeignKey(
                    name: "FK_article_entitys_articles_article_id",
                    column: x => x.article_id,
                    principalTable: "articles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_article_entitys_entitys_entity_id",
                    column: x => x.entity_id,
                    principalTable: "entitys",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "outputs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CustomerId = table.Column<int>(type: "integer", nullable: false),
                EntityId = table.Column<int>(type: "integer", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                TotalPrice = table.Column<decimal>(type: "numeric", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_outputs", x => x.Id);
                table.ForeignKey(
                    name: "FK_outputs_customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_outputs_entitys_EntityId",
                    column: x => x.EntityId,
                    principalTable: "entitys",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "input_details",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                InputId = table.Column<int>(type: "integer", nullable: false),
                ArticleEntityId = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                UnitPrice = table.Column<decimal>(type: "numeric", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_input_details", x => x.Id);
                table.ForeignKey(
                    name: "FK_input_details_article_entitys_ArticleEntityId",
                    column: x => x.ArticleEntityId,
                    principalTable: "article_entitys",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_input_details_inputs_InputId",
                    column: x => x.InputId,
                    principalTable: "inputs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "balances",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                InputDetailId = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_balances", x => x.Id);
                table.ForeignKey(
                    name: "FK_balances_input_details_InputDetailId",
                    column: x => x.InputDetailId,
                    principalTable: "input_details",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "output_details",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OutputId = table.Column<int>(type: "integer", nullable: false),
                BalanceId = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                State = table.Column<int>(type: "integer", nullable: false),
                Slug = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_output_details", x => x.Id);
                table.ForeignKey(
                    name: "FK_output_details_balances_BalanceId",
                    column: x => x.BalanceId,
                    principalTable: "balances",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_output_details_outputs_OutputId",
                    column: x => x.OutputId,
                    principalTable: "outputs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_article_entitys_article_id_entity_id",
            table: "article_entitys",
            columns: new[] { "article_id", "entity_id" });

        migrationBuilder.CreateIndex(
            name: "IX_article_entitys_entity_id",
            table: "article_entitys",
            column: "entity_id");

        migrationBuilder.CreateIndex(
            name: "IX_articles_budget_line_id",
            table: "articles",
            column: "budget_line_id");

        migrationBuilder.CreateIndex(
            name: "IX_balances_InputDetailId",
            table: "balances",
            column: "InputDetailId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_budget_lines_depends_of",
            table: "budget_lines",
            column: "depends_of");

        migrationBuilder.CreateIndex(
            name: "IX_customers_PersonId",
            table: "customers",
            column: "PersonId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_input_details_ArticleEntityId",
            table: "input_details",
            column: "ArticleEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_input_details_InputId",
            table: "input_details",
            column: "InputId");

        migrationBuilder.CreateIndex(
            name: "IX_inputs_EntityId",
            table: "inputs",
            column: "EntityId");

        migrationBuilder.CreateIndex(
            name: "IX_inputs_SupplierId",
            table: "inputs",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_output_details_BalanceId",
            table: "output_details",
            column: "BalanceId");

        migrationBuilder.CreateIndex(
            name: "IX_output_details_OutputId",
            table: "output_details",
            column: "OutputId");

        migrationBuilder.CreateIndex(
            name: "IX_outputs_CustomerId",
            table: "outputs",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_outputs_EntityId",
            table: "outputs",
            column: "EntityId");

        migrationBuilder.CreateIndex(
            name: "IX_users_entity_id",
            table: "users",
            column: "entity_id");

        migrationBuilder.CreateIndex(
            name: "IX_users_PersonId",
            table: "users",
            column: "PersonId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "output_details");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "balances");

        migrationBuilder.DropTable(
            name: "outputs");

        migrationBuilder.DropTable(
            name: "input_details");

        migrationBuilder.DropTable(
            name: "customers");

        migrationBuilder.DropTable(
            name: "article_entitys");

        migrationBuilder.DropTable(
            name: "inputs");

        migrationBuilder.DropTable(
            name: "people");

        migrationBuilder.DropTable(
            name: "articles");

        migrationBuilder.DropTable(
            name: "entitys");

        migrationBuilder.DropTable(
            name: "suppliers");

        migrationBuilder.DropTable(
            name: "budget_lines");
    }
}
