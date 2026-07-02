using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Customers.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VatNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "BusinessName", "CreatedAt", "Email", "VatNumber" },
                values: new object[,]
                {
                    { "1", "Azienda Cliente 1 S.p.A.", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda1.it", "IT10000000001" },
                    { "10", "Azienda Cliente 10 S.n.c.", new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda10.it", "IT10000000010" },
                    { "11", "Azienda Cliente 11 Group", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda11.it", "IT10000000011" },
                    { "12", "Azienda Cliente 12 S.r.l.", new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda12.it", "IT10000000012" },
                    { "13", "Azienda Cliente 13 S.p.A.", new DateTime(2024, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda13.it", "IT10000000013" },
                    { "14", "Azienda Cliente 14 S.n.c.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda14.it", "IT10000000014" },
                    { "15", "Azienda Cliente 15 Group", new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda15.it", "IT10000000015" },
                    { "16", "Azienda Cliente 16 S.r.l.", new DateTime(2024, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda16.it", "IT10000000016" },
                    { "17", "Azienda Cliente 17 S.p.A.", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda17.it", "IT10000000017" },
                    { "18", "Azienda Cliente 18 S.n.c.", new DateTime(2024, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda18.it", "IT10000000018" },
                    { "19", "Azienda Cliente 19 Group", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda19.it", "IT10000000019" },
                    { "2", "Azienda Cliente 2 S.n.c.", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda2.it", "IT10000000002" },
                    { "20", "Azienda Cliente 20 S.r.l.", new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda20.it", "IT10000000020" },
                    { "3", "Azienda Cliente 3 Group", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda3.it", "IT10000000003" },
                    { "4", "Azienda Cliente 4 S.r.l.", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda4.it", "IT10000000004" },
                    { "5", "Azienda Cliente 5 S.p.A.", new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda5.it", "IT10000000005" },
                    { "6", "Azienda Cliente 6 S.n.c.", new DateTime(2024, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda6.it", "IT10000000006" },
                    { "7", "Azienda Cliente 7 Group", new DateTime(2024, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda7.it", "IT10000000007" },
                    { "8", "Azienda Cliente 8 S.r.l.", new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda8.it", "IT10000000008" },
                    { "9", "Azienda Cliente 9 S.p.A.", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@azienda9.it", "IT10000000009" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
