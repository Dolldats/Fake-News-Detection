using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FND.Infastructure.Migrations;

public partial class AddAnalysisArticleForeignKey : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddForeignKey(
            name: "FK_AnalysisResults_NewsArticles_NewsArticleId",
            table: "AnalysisResults",
            column: "NewsArticleId",
            principalTable: "NewsArticles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AnalysisResults_NewsArticles_NewsArticleId",
            table: "AnalysisResults");
    }
}
