using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiCafeSaaS.Migrations
{
    /// <inheritdoc />
    public partial class RenameCustomerIDToUserID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblBusiness",
                columns: table => new
                {
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBusiness", x => x.BusinessID);
                });

            migrationBuilder.CreateTable(
                name: "tblAdmin",
                columns: table => new
                {
                    AdminID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Adminname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAdmin", x => x.AdminID);
                    table.ForeignKey(
                        name: "FK_tblAdmin_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCategory",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCategory", x => x.CategoryID);
                    table.ForeignKey(
                        name: "FK_tblCategory_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCustomer",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Points = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCustomer", x => x.CustomerID);
                    table.ForeignKey(
                        name: "FK_tblCustomer_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblRole",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRole", x => x.RoleID);
                    table.ForeignKey(
                        name: "FK_tblRole_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblSupplier",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSupplier", x => x.SupplierID);
                    table.ForeignKey(
                        name: "FK_tblSupplier_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblProduct",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentStock = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblProduct", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_tblProduct_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblProduct_tblCategory_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "tblCategory",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    AdminID = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_tblUser_tblAdmin_AdminID",
                        column: x => x.AdminID,
                        principalTable: "tblAdmin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblUser_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblUser_tblRole_RoleID",
                        column: x => x.RoleID,
                        principalTable: "tblRole",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblInventoryAdjustment",
                columns: table => new
                {
                    AdjustmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdjustmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuantityChange = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblInventoryAdjustment", x => x.AdjustmentID);
                    table.ForeignKey(
                        name: "FK_tblInventoryAdjustment_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblInventoryAdjustment_tblProduct_ProductID",
                        column: x => x.ProductID,
                        principalTable: "tblProduct",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblInventoryAdjustment_tblUser_UserID",
                        column: x => x.UserID,
                        principalTable: "tblUser",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblOrder",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false),
                    CustomerID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOrder", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_tblOrder_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblOrder_tblCustomer_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "tblCustomer",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_tblOrder_tblUser_UserID",
                        column: x => x.UserID,
                        principalTable: "tblUser",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblStockEntry",
                columns: table => new
                {
                    StockEntryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblStockEntry", x => x.StockEntryID);
                    table.ForeignKey(
                        name: "FK_tblStockEntry_tblBusiness_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "tblBusiness",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblStockEntry_tblSupplier_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "tblSupplier",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblStockEntry_tblUser_UserID",
                        column: x => x.UserID,
                        principalTable: "tblUser",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblOrderDetail",
                columns: table => new
                {
                    OrderDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOrderDetail", x => x.OrderDetailID);
                    table.ForeignKey(
                        name: "FK_tblOrderDetail_tblOrder_OrderID",
                        column: x => x.OrderID,
                        principalTable: "tblOrder",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblOrderDetail_tblProduct_ProductID",
                        column: x => x.ProductID,
                        principalTable: "tblProduct",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblStockEntryDetail",
                columns: table => new
                {
                    StockEntryDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StockEntryID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblStockEntryDetail", x => x.StockEntryDetailID);
                    table.ForeignKey(
                        name: "FK_tblStockEntryDetail_tblProduct_ProductID",
                        column: x => x.ProductID,
                        principalTable: "tblProduct",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblStockEntryDetail_tblStockEntry_StockEntryID",
                        column: x => x.StockEntryID,
                        principalTable: "tblStockEntry",
                        principalColumn: "StockEntryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblAdmin_BusinessID",
                table: "tblAdmin",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblCategory_BusinessID",
                table: "tblCategory",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblCustomer_BusinessID",
                table: "tblCustomer",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblInventoryAdjustment_BusinessID",
                table: "tblInventoryAdjustment",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblInventoryAdjustment_ProductID",
                table: "tblInventoryAdjustment",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_tblInventoryAdjustment_UserID",
                table: "tblInventoryAdjustment",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrder_BusinessID",
                table: "tblOrder",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrder_CustomerID",
                table: "tblOrder",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrder_UserID",
                table: "tblOrder",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrderDetail_OrderID",
                table: "tblOrderDetail",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrderDetail_ProductID",
                table: "tblOrderDetail",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_tblProduct_BusinessID",
                table: "tblProduct",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblProduct_CategoryID",
                table: "tblProduct",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_tblRole_BusinessID",
                table: "tblRole",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblStockEntry_BusinessID",
                table: "tblStockEntry",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblStockEntry_SupplierID",
                table: "tblStockEntry",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_tblStockEntry_UserID",
                table: "tblStockEntry",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_tblStockEntryDetail_ProductID",
                table: "tblStockEntryDetail",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_tblStockEntryDetail_StockEntryID",
                table: "tblStockEntryDetail",
                column: "StockEntryID");

            migrationBuilder.CreateIndex(
                name: "IX_tblSupplier_BusinessID",
                table: "tblSupplier",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblUser_AdminID",
                table: "tblUser",
                column: "AdminID");

            migrationBuilder.CreateIndex(
                name: "IX_tblUser_BusinessID",
                table: "tblUser",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_tblUser_RoleID",
                table: "tblUser",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblInventoryAdjustment");

            migrationBuilder.DropTable(
                name: "tblOrderDetail");

            migrationBuilder.DropTable(
                name: "tblStockEntryDetail");

            migrationBuilder.DropTable(
                name: "tblOrder");

            migrationBuilder.DropTable(
                name: "tblProduct");

            migrationBuilder.DropTable(
                name: "tblStockEntry");

            migrationBuilder.DropTable(
                name: "tblCustomer");

            migrationBuilder.DropTable(
                name: "tblCategory");

            migrationBuilder.DropTable(
                name: "tblSupplier");

            migrationBuilder.DropTable(
                name: "tblUser");

            migrationBuilder.DropTable(
                name: "tblAdmin");

            migrationBuilder.DropTable(
                name: "tblRole");

            migrationBuilder.DropTable(
                name: "tblBusiness");
        }
    }
}
