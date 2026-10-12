using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStoreApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "30a24107-d279-4e37-96fd-01af5b38cb27",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7f53e2d6-6ec3-4c8e-8326-04745c3e787c", "AQAAAAIAAYagAAAAELcOX9VYqg1ZhvO6AbJZtigbpEQJPAq7SRKaMWy379FbXfAvGjZ0/jSCjFB+y7epSQ==", "9b5b453f-b9cc-4de7-9d58-9e019840ae16" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8e448afa-f008-446e-a52f-13c449803c2e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "28a0fdda-fe49-4655-a5bd-0331a429bf68", "AQAAAAIAAYagAAAAEA4ZiUAh+elm5eKpHVSKWjZapPxTT64uIp0sM8yVc0U1m5aFF/0US2bT9K0OewAOfQ==", "e54f3084-947b-4d66-8003-645df7f42e49" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "30a24107-d279-4e37-96fd-01af5b38cb27",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "046f2948-82dd-412d-a06f-9d5d93f9cd70", "AQAAAAIAAYagAAAAEKwpHPWNfbD+azWc/M/dGO15HiXQuIHn/PkhHVJS8YoziB/nPcJ/lP4Rayh9Nl8FUg==", "2f897a38-8ce2-4c31-83c8-623172a8a403" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8e448afa-f008-446e-a52f-13c449803c2e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f6394476-b99c-4c26-9148-86a82b37a764", "AQAAAAIAAYagAAAAELY656eX1NQvyoK3d2NLr2SshnDNSAQB5QprVpdJ4I4vABn67vmw2C/PGdz82mfE0w==", "c6999910-ce8c-4d09-9bfc-9fff47400bcd" });
        }
    }
}
