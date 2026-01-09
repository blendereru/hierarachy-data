using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HierarchyData.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HierarchyItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HierarchyItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HierarchyItems_HierarchyItems_ParentId",
                        column: x => x.ParentId,
                        principalTable: "HierarchyItems",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HierarchyItems_ParentId",
                table: "HierarchyItems",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HierarchyItems");
        }
    }
}
