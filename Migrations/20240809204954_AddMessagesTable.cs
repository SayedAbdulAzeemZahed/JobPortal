using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddMessagesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: true ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Location" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: true ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: true ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: true ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)");

            // Removed the redundant addition of JobDescriptionPDF
            // migrationBuilder.AddColumn<string>(
            //     name: "JobDescriptionPDF",
            //     table: "Jobs",
            //     type: "nvarchar(max)",
            //     nullable: true);

            migrationBuilder.CreateTable(
                name: "Applications" ,
                columns: table => new
                {
                    Id = table.Column<int>(type: "int" , nullable: false)
                        .Annotation("SqlServer:Identity" , "1, 1") ,
                    JobTitle = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    FirstName = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    Surname = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    DateOfBirth = table.Column<DateTime>(type: "datetime2" , nullable: false) ,
                    Gender = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    EmailAddress = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    ReTypeEmailAddress = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentAddress_Street = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentAddress_HouseNumber = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentAddress_TownOrCity = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentAddress_Country = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentAddress_PostalCode = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    Nationality = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentlyEmployed = table.Column<bool>(type: "bit" , nullable: false) ,
                    StudyStation = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CurrentlyIntern = table.Column<bool>(type: "bit" , nullable: false) ,
                    InternDutyStation = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    PreviouslyEmployed = table.Column<bool>(type: "bit" , nullable: false) ,
                    RelativesEmployed = table.Column<bool>(type: "bit" , nullable: false) ,
                    RelationshipWithRelative = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    DrivingLicense = table.Column<bool>(type: "bit" , nullable: false) ,
                    EarliestStartDate = table.Column<DateTime>(type: "datetime2" , nullable: false) ,
                    NoticePeriod = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    ShiftWork = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    YearsOfExperience = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    SpecificExperience = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    HighestDegree = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    Languages = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CVPath = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    CoverLetterPath = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    PassportOrIDPath = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    DegreeCertificatesPath = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    AdditionalFilesPath = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    HowDidYouHearAboutThisPosition = table.Column<string>(type: "nvarchar(max)" , nullable: true) ,
                    AppliedToOtherPositions = table.Column<bool>(type: "bit" , nullable: false) ,
                    ConsiderForOtherPositions = table.Column<bool>(type: "bit" , nullable: false) ,
                    ConfirmAccuracy = table.Column<bool>(type: "bit" , nullable: false) ,
                    Captcha = table.Column<string>(type: "nvarchar(max)" , nullable: true)
                } ,
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications" , x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Messages" ,
                columns: table => new
                {
                    Id = table.Column<int>(type: "int" , nullable: false)
                        .Annotation("SqlServer:Identity" , "1, 1") ,
                    Name = table.Column<string>(type: "nvarchar(100)" , maxLength: 100 , nullable: false) ,
                    Email = table.Column<string>(type: "nvarchar(100)" , maxLength: 100 , nullable: false) ,
                    Subject = table.Column<string>(type: "nvarchar(200)" , maxLength: 200 , nullable: false) ,
                    MessageContent = table.Column<string>(type: "nvarchar(max)" , nullable: false) ,
                    DateSent = table.Column<DateTime>(type: "datetime2" , nullable: false)
                } ,
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages" , x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "Messages");

            // The JobDescriptionPDF column should not be dropped here if it wasn't added by this migration.
            // migrationBuilder.DropColumn(
            //     name: "JobDescriptionPDF",
            //     table: "Jobs");

            migrationBuilder.AlterColumn<string>(
                name: "Title" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: false ,
                defaultValue: "" ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)" ,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Location" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: false ,
                defaultValue: "" ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)" ,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: false ,
                defaultValue: "" ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)" ,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName" ,
                table: "Jobs" ,
                type: "nvarchar(max)" ,
                nullable: false ,
                defaultValue: "" ,
                oldClrType: typeof(string) ,
                oldType: "nvarchar(max)" ,
                oldNullable: true);
        }
    }
}
