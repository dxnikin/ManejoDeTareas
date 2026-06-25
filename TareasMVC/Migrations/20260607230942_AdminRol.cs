using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasMVC.Migrations
{
    /// <inheritdoc />
    public partial class AdminRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"IF NOT EXISTS(Select Id from AspNetRoles where Id = '372a551e-ed81-44c7-b1cf-29c9f8f000ca')
                BEGIN
	                INSERT AspNetRoles (Id, [Name], [NormalizedName])
	                VALUES('372a551e-ed81-44c7-b1cf-29c9f8f000ca', 'admin', 'ADMIN')
                END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE AspNetRoles Where Id = '372a551e-ed81-44c7-b1cf-29c9f8f000ca'");
        }
    }
}
