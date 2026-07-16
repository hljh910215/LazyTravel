using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LazyTravel.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MemberID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    IsPhonePublic = table.Column<bool>(type: "bit", nullable: false),
                    InstagramUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LineId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SocialLinksPrivacy = table.Column<byte>(type: "tinyint", nullable: false),
                    IsEmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<byte>(type: "tinyint", nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MBTI = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    AuthProvider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Local"),
                    ProviderKey = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Members__0CF04B386BB05866", x => x.MemberID);
                });

            migrationBuilder.CreateTable(
                name: "TravelGroups",
                columns: table => new
                {
                    GroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerMemberID = table.Column<int>(type: "int", nullable: false),
                    GroupTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MinPeople = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    MaxPeople = table.Column<int>(type: "int", nullable: false, defaultValue: 10),
                    CurrentPeople = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    JoinRule = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "需團主審核"),
                    GroupStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "等待中"),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    ReviewStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TravelGr__149AF30A9EC21FB3", x => x.GroupID);
                    table.ForeignKey(
                        name: "FK_TravelGroups_Members_OwnerMemberID",
                        column: x => x.OwnerMemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                });

            migrationBuilder.CreateTable(
                name: "GroupMembers",
                columns: table => new
                {
                    GroupMemberID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupID = table.Column<int>(type: "int", nullable: false),
                    MemberID = table.Column<int>(type: "int", nullable: false),
                    MemberRole = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "成員"),
                    JoinedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    LeftAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsRemoved = table.Column<bool>(type: "bit", nullable: false),
                    RemovedByMemberID = table.Column<int>(type: "int", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    RemoveReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupMem__344812B27A4F4AA7", x => x.GroupMemberID);
                    table.ForeignKey(
                        name: "FK_GroupMembers_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_GroupMembers_Members_RemovedByMemberID",
                        column: x => x.RemovedByMemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_GroupMembers_TravelGroups_GroupID",
                        column: x => x.GroupID,
                        principalTable: "TravelGroups",
                        principalColumn: "GroupID");
                });

            migrationBuilder.CreateTable(
                name: "JoinRequests",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupID = table.Column<int>(type: "int", nullable: false),
                    MemberID = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "待審核"),
                    ReviewedByMemberID = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__JoinRequ__33A8519AE6BDCA5C", x => x.RequestID);
                    table.ForeignKey(
                        name: "FK_JoinRequests_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_JoinRequests_Members_ReviewedByMemberID",
                        column: x => x.ReviewedByMemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_JoinRequests_TravelGroups_GroupID",
                        column: x => x.GroupID,
                        principalTable: "TravelGroups",
                        principalColumn: "GroupID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupMembers_MemberID",
                table: "GroupMembers",
                column: "MemberID");

            migrationBuilder.CreateIndex(
                name: "IX_GroupMembers_RemovedByMemberID",
                table: "GroupMembers",
                column: "RemovedByMemberID");

            migrationBuilder.CreateIndex(
                name: "UX_GroupMembers_GroupID_MemberID",
                table: "GroupMembers",
                columns: new[] { "GroupID", "MemberID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JoinRequests_MemberID",
                table: "JoinRequests",
                column: "MemberID");

            migrationBuilder.CreateIndex(
                name: "IX_JoinRequests_ReviewedByMemberID",
                table: "JoinRequests",
                column: "ReviewedByMemberID");

            migrationBuilder.CreateIndex(
                name: "UX_JoinRequests_GroupID_MemberID",
                table: "JoinRequests",
                columns: new[] { "GroupID", "MemberID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Members_Email",
                table: "Members",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TravelGroups_OwnerMemberID",
                table: "TravelGroups",
                column: "OwnerMemberID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupMembers");

            migrationBuilder.DropTable(
                name: "JoinRequests");

            migrationBuilder.DropTable(
                name: "TravelGroups");

            migrationBuilder.DropTable(
                name: "Members");
        }
    }
}
