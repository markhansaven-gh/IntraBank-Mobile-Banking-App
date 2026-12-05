using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntraBank.Migrations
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
                    CustomerID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TimeCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerID);
                });

            migrationBuilder.CreateTable(
                name: "BankAccounts",
                columns: table => new
                {
                    BankAccountID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerItBelongsToID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bankAccountType = table.Column<int>(type: "int", nullable: false),
                    TimeCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccounts", x => x.BankAccountID);
                    table.CheckConstraint("CK_BankAccount_BankAccountType_Valid", "[bankAccountType] IN (0, 1)");
                    table.ForeignKey(
                        name: "FK_BankAccounts_Customers_CustomerItBelongsToID",
                        column: x => x.CustomerItBelongsToID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserAccounts",
                columns: table => new
                {
                    UserAccountID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerItBelongsToID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserAccountLoginName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(510)", maxLength: 510, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccounts", x => x.UserAccountID);
                    table.ForeignKey(
                        name: "FK_UserAccounts_Customers_CustomerItBelongsToID",
                        column: x => x.CustomerItBelongsToID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccountTransactions",
                columns: table => new
                {
                    AccountTransactionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankAccountItBelongsToID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TimeItHappened = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1020)", maxLength: 1020, nullable: false),
                    TrackingNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTransactions", x => x.AccountTransactionID);
                    table.CheckConstraint("CK_AccountTransaction_Amount_NotZero", "[Amount] <> 0");
                    table.ForeignKey(
                        name: "FK_AccountTransactions_BankAccounts_BankAccountItBelongsToID",
                        column: x => x.BankAccountItBelongsToID,
                        principalTable: "BankAccounts",
                        principalColumn: "BankAccountID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfilePics",
                columns: table => new
                {
                    ProfilePicID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserAccountItBelongsToID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(2040)", maxLength: 2040, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfilePics", x => x.ProfilePicID);
                    table.ForeignKey(
                        name: "FK_ProfilePics_UserAccounts_UserAccountItBelongsToID",
                        column: x => x.UserAccountItBelongsToID,
                        principalTable: "UserAccounts",
                        principalColumn: "UserAccountID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_BankAccountItBelongsToID",
                table: "AccountTransactions",
                column: "BankAccountItBelongsToID");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_TrackingNumber",
                table: "AccountTransactions",
                column: "TrackingNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_CustomerItBelongsToID",
                table: "BankAccounts",
                column: "CustomerItBelongsToID");

            migrationBuilder.CreateIndex(
                name: "IX_ProfilePics_UserAccountItBelongsToID",
                table: "ProfilePics",
                column: "UserAccountItBelongsToID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_CustomerItBelongsToID",
                table: "UserAccounts",
                column: "CustomerItBelongsToID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_UserAccountLoginName",
                table: "UserAccounts",
                column: "UserAccountLoginName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountTransactions");

            migrationBuilder.DropTable(
                name: "ProfilePics");

            migrationBuilder.DropTable(
                name: "BankAccounts");

            migrationBuilder.DropTable(
                name: "UserAccounts");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
