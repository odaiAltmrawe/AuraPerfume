using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuraPerfume.Migrations
{
    /// <inheritdoc />
    public partial class FixSchemaMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DriverProfiles_driverProfileId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_VendorProfiles_vendorProfileId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_VendorProfiles_vendorProfileId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_vendorProfileId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Orders_driverProfileId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "vendorProfileId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "VendoreId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "driverProfileId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "IsVerifide",
                table: "VendorProfiles",
                newName: "IsVerified");

            migrationBuilder.RenameColumn(
                name: "vendorProfileId",
                table: "Orders",
                newName: "VendorId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_vendorProfileId",
                table: "Orders",
                newName: "IX_Orders_VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_VendorId",
                table: "Products",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DriverId",
                table: "Orders",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DriverProfiles_DriverId",
                table: "Orders",
                column: "DriverId",
                principalTable: "DriverProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_VendorProfiles_VendorId",
                table: "Orders",
                column: "VendorId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_VendorProfiles_VendorId",
                table: "Products",
                column: "VendorId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DriverProfiles_DriverId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_VendorProfiles_VendorId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_VendorProfiles_VendorId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_VendorId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DriverId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "IsVerified",
                table: "VendorProfiles",
                newName: "IsVerifide");

            migrationBuilder.RenameColumn(
                name: "VendorId",
                table: "Orders",
                newName: "vendorProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_VendorId",
                table: "Orders",
                newName: "IX_Orders_vendorProfileId");

            migrationBuilder.AddColumn<Guid>(
                name: "vendorProfileId",
                table: "Products",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "VendoreId",
                table: "Orders",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "driverProfileId",
                table: "Orders",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Products_vendorProfileId",
                table: "Products",
                column: "vendorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_driverProfileId",
                table: "Orders",
                column: "driverProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DriverProfiles_driverProfileId",
                table: "Orders",
                column: "driverProfileId",
                principalTable: "DriverProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_VendorProfiles_vendorProfileId",
                table: "Orders",
                column: "vendorProfileId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_VendorProfiles_vendorProfileId",
                table: "Products",
                column: "vendorProfileId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
