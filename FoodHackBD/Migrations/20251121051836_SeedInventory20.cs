using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodHackBD.Migrations
{
    /// <inheritdoc />
    public partial class SeedInventory20 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Inventories",
                columns: new[] { "Id", "AddedDate", "ExpiryDate", "FoodItem", "Quantity", "UploadId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(393), new DateTime(2026, 5, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(394), "Rice", 50, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 2, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(412), new DateTime(2026, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(412), "Oil", 20, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 3, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(415), new DateTime(2026, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(415), "Sugar", 30, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 4, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(418), new DateTime(2027, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(418), "Salt", 15, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 5, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(420), new DateTime(2026, 8, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(420), "Flour", 25, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 6, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(422), new DateTime(2025, 12, 1, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(423), "Milk", 40, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 7, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(429), new DateTime(2025, 12, 5, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(430), "Eggs", 300, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 8, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(432), new DateTime(2025, 11, 28, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(432), "Chicken", 50, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 9, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(434), new DateTime(2025, 11, 28, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(434), "Beef", 40, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 10, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(436), new DateTime(2025, 11, 26, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(437), "Fish", 60, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 11, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(439), new DateTime(2025, 11, 28, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(439), "Tomato", 80, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 12, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(441), new DateTime(2025, 12, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(441), "Potato", 100, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 13, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(443), new DateTime(2025, 12, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(444), "Onion", 70, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 14, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(446), new DateTime(2026, 5, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(446), "Garlic", 10, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 15, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(448), new DateTime(2026, 5, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(448), "Ginger", 12, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 16, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(450), new DateTime(2026, 1, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(451), "Carrot", 25, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 17, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(452), new DateTime(2026, 1, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(453), "Cabbage", 30, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 18, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(455), new DateTime(2025, 12, 1, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(455), "Spinach", 20, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 19, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(457), new DateTime(2026, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(457), "Lentils", 50, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") },
                    { 20, new DateTime(2025, 11, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(459), new DateTime(2026, 5, 21, 5, 18, 36, 152, DateTimeKind.Utc).AddTicks(460), "Chili", 5, null, new Guid("53dc6e8a-24b6-41a9-e08e-08de28b6b058") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
