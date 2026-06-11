using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Branch = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table => { table.PrimaryKey("PK_Users", x => x.Id); });

        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Expires = table.Column<DateTime>(type: "datetime2", nullable: false),
                Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedByIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RevokedByIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Revoked = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table => { table.PrimaryKey("PK_RefreshTokens", x => x.Id); });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "RefreshTokens");
        migrationBuilder.DropTable(name: "Users");
    }
}
