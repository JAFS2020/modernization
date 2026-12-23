using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.Api.Data.Migrations;

/// <summary>
/// The tables as the old system created them. In the real database they already exist and
/// this step changes nothing. In an empty one, it creates them.
/// </summary>
public partial class Baseline : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(Scripts.Read("01-old-schema.sql"));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("The tables belong to the old system. This would delete its data.");
}
