using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AppASPNETCoreMVCEntity.Migrations
{
    /// <inheritdoc />
    public partial class adicionandoFiltrosEDemaisCoisas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Produtos",
                newName: "nome_produto");

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Bebidas em geral", "Bebidas" },
                    { 2, "Materiais de limpeza", "Limpeza" },
                    { 3, "Pães e bolos", "Padaria" }
                });

            migrationBuilder.InsertData(
                table: "Produtos",
                columns: new[] { "Id", "CategoriaId", "DataCadastro", "DataExclusao", "Descricao", "nome_produto", "Preco" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Suco de uva 1L", 12.90m },
                    { 2, 1, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Água mineral 500ml", 2.50m },
                    { 3, 2, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Detergente", 3.20m },
                    { 4, 3, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Pão francês (kg)", 18.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "nome_produto",
                table: "Produtos",
                newName: "Nome");
        }
    }
}
