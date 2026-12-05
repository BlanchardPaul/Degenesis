using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations;

/// <inheritdoc />
public partial class _20261205155142_InitialMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Artifacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Artifacts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Attributes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Abbreviation = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsFocusOriented = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attributes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Backgrounds",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Backgrounds", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BaseNPCs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Initiative = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Specialty = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Attack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Defense = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Movement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Armor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Equipment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BaseNPCs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Burns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Chakra = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                EarthChakra = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Effect = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WeakCost = table.Column<int>(type: "int", nullable: false),
                PotentCost = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Burns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cults",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LogoName = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cults", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cultures",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LogoName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cultures", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EquipmentTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Protections",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Armor = table.Column<int>(type: "int", nullable: true),
                Qualities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false),
                Defense = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Attack = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Encumbrance = table.Column<int>(type: "int", nullable: false),
                TechLevel = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Resources = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Protections", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Rooms",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                SelectedMapId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rooms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "VehicleTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VehicleTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WeaponTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WeaponTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Concepts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Order = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LogoName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BonusAttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Concepts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Concepts_Attributes_BonusAttributeId",
                    column: x => x.BonusAttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Skills",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Abbreviation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CAttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsFocusOriented = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Skills", x => x.Id);
                table.ForeignKey(
                    name: "FK_Skills_Attributes_CAttributeId",
                    column: x => x.CAttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BaseNPCAttributes",
            columns: table => new
            {
                BaseNPCId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BaseNPCAttributes", x => new { x.BaseNPCId, x.AttributeId });
                table.ForeignKey(
                    name: "FK_BaseNPCAttributes_Attributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_BaseNPCAttributes_BaseNPCs_BaseNPCId",
                    column: x => x.BaseNPCId,
                    principalTable: "BaseNPCs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Potentials",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                CharacterMustBePrimal = table.Column<bool>(type: "bit", nullable: false),
                CharacterMustBeFocus = table.Column<bool>(type: "bit", nullable: false),
                CultId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Potentials", x => x.Id);
                table.ForeignKey(
                    name: "FK_Potentials_Cults_CultId",
                    column: x => x.CultId,
                    principalTable: "Cults",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Ranks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Equipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ranks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ranks_Cults_CultId",
                    column: x => x.CultId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CAttributeCulture",
            columns: table => new
            {
                BonusAttributesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CultureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CAttributeCulture", x => new { x.BonusAttributesId, x.CultureId });
                table.ForeignKey(
                    name: "FK_CAttributeCulture_Attributes_BonusAttributesId",
                    column: x => x.BonusAttributesId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CAttributeCulture_Cultures_CultureId",
                    column: x => x.CultureId,
                    principalTable: "Cultures",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CultCulture",
            columns: table => new
            {
                AvailableCultsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CultureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultCulture", x => new { x.AvailableCultsId, x.CultureId });
                table.ForeignKey(
                    name: "FK_CultCulture_Cults_AvailableCultsId",
                    column: x => x.AvailableCultsId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultCulture_Cultures_CultureId",
                    column: x => x.CultureId,
                    principalTable: "Cultures",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Equipments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Effect = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Encumbrance = table.Column<int>(type: "int", nullable: false),
                TechLevel = table.Column<int>(type: "int", nullable: false),
                SlotsTaken = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Resources = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EquipmentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                    column: x => x.EquipmentTypeId,
                    principalTable: "EquipmentTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CultProtection",
            columns: table => new
            {
                CultsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProtectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultProtection", x => new { x.CultsId, x.ProtectionId });
                table.ForeignKey(
                    name: "FK_CultProtection_Cults_CultsId",
                    column: x => x.CultsId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultProtection_Protections_ProtectionId",
                    column: x => x.ProtectionId,
                    principalTable: "Protections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "NPCs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AvatarName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Initiative = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Specialty = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Attack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Defense = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Movement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Armor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Equipment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NPCs", x => x.Id);
                table.ForeignKey(
                    name: "FK_NPCs_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoomChatMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Sender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                SentAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                RollResultJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomChatMessages", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoomChatMessages_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoomCultRelationship",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsDiscovered = table.Column<bool>(type: "bit", nullable: false),
                Relationship = table.Column<int>(type: "int", nullable: false),
                IdCult = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomCultRelationship", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoomCultRelationship_Cults_IdCult",
                    column: x => x.IdCult,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RoomCultRelationship_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoomMaps",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Width = table.Column<int>(type: "int", nullable: false),
                Height = table.Column<int>(type: "int", nullable: false),
                GridCellSize = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                IsGridVisible = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                DrawingsJson = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "[]")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomMaps", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoomMaps_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserRooms",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdApplicationUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsGM = table.Column<bool>(type: "bit", nullable: false),
                InvitationAccepted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRooms", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserRooms_AspNetUsers_IdApplicationUser",
                    column: x => x.IdApplicationUser,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserRooms_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Vehicles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                MaxSpeed = table.Column<int>(type: "int", nullable: false),
                Acceleration = table.Column<int>(type: "int", nullable: false),
                Brake = table.Column<int>(type: "int", nullable: false),
                Armor = table.Column<int>(type: "int", nullable: false),
                BodyFlesh = table.Column<int>(type: "int", nullable: false),
                StructureTrauma = table.Column<int>(type: "int", nullable: false),
                TechLevel = table.Column<int>(type: "int", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Resources = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CultId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehicles", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vehicles_Cults_CultId",
                    column: x => x.CultId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Vehicles_VehicleTypes_VehicleTypeId",
                    column: x => x.VehicleTypeId,
                    principalTable: "VehicleTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BaseNPCSkills",
            columns: table => new
            {
                BaseNPCId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BaseNPCSkills", x => new { x.BaseNPCId, x.SkillId });
                table.ForeignKey(
                    name: "FK_BaseNPCSkills_BaseNPCs_BaseNPCId",
                    column: x => x.BaseNPCId,
                    principalTable: "BaseNPCs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BaseNPCSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ConceptSkill",
            columns: table => new
            {
                ConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConceptSkill", x => new { x.ConceptId, x.SkillId });
                table.ForeignKey(
                    name: "FK_ConceptSkill_Concepts_ConceptId",
                    column: x => x.ConceptId,
                    principalTable: "Concepts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_ConceptSkill_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CultSkill",
            columns: table => new
            {
                BonusSkillsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultSkill", x => new { x.BonusSkillsId, x.CultId });
                table.ForeignKey(
                    name: "FK_CultSkill_Cults_CultId",
                    column: x => x.CultId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultSkill_Skills_BonusSkillsId",
                    column: x => x.BonusSkillsId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CultureSkill",
            columns: table => new
            {
                BonusSkillsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CultureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultureSkill", x => new { x.BonusSkillsId, x.CultureId });
                table.ForeignKey(
                    name: "FK_CultureSkill_Cultures_CultureId",
                    column: x => x.CultureId,
                    principalTable: "Cultures",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultureSkill_Skills_BonusSkillsId",
                    column: x => x.BonusSkillsId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RankPrerequisites",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AttributeRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SkillRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SumRequired = table.Column<int>(type: "int", nullable: true),
                BackgroundRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                BackgroundLevelRequired = table.Column<int>(type: "int", nullable: true),
                IsBackgroundPrerequisite = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RankPrerequisites", x => x.Id);
                table.ForeignKey(
                    name: "FK_RankPrerequisites_Attributes_AttributeRequiredId",
                    column: x => x.AttributeRequiredId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RankPrerequisites_Backgrounds_BackgroundRequiredId",
                    column: x => x.BackgroundRequiredId,
                    principalTable: "Backgrounds",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_RankPrerequisites_Skills_SkillRequiredId",
                    column: x => x.SkillRequiredId,
                    principalTable: "Skills",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Weapons",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Caliber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Handling = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Distance = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Damage = table.Column<int>(type: "int", nullable: false),
                AttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CharacterAttributeModifier = table.Column<int>(type: "int", nullable: true),
                Magazine = table.Column<int>(type: "int", nullable: false),
                Encumbrance = table.Column<int>(type: "int", nullable: false),
                TechLevel = table.Column<int>(type: "int", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Qualities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Resources = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WeaponTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Weapons", x => x.Id);
                table.ForeignKey(
                    name: "FK_Weapons_Attributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Weapons_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Weapons_WeaponTypes_WeaponTypeId",
                    column: x => x.WeaponTypeId,
                    principalTable: "WeaponTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Characters",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                AvatarName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Age = table.Column<int>(type: "int", nullable: false),
                Height = table.Column<int>(type: "int", nullable: false),
                Weight = table.Column<int>(type: "int", nullable: false),
                Sex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                DinarMoney = table.Column<int>(type: "int", nullable: false),
                ChroniclerMoney = table.Column<int>(type: "int", nullable: false),
                MaxEgo = table.Column<int>(type: "int", nullable: false),
                Ego = table.Column<int>(type: "int", nullable: false),
                CurrentSporeInfestation = table.Column<int>(type: "int", nullable: false),
                MaxSporeInfestation = table.Column<int>(type: "int", nullable: false),
                PermanentSporeInfestation = table.Column<int>(type: "int", nullable: false),
                MaxFleshWounds = table.Column<int>(type: "int", nullable: false),
                FleshWounds = table.Column<int>(type: "int", nullable: false),
                MaxTrauma = table.Column<int>(type: "int", nullable: false),
                Trauma = table.Column<int>(type: "int", nullable: false),
                PassiveDefense = table.Column<int>(type: "int", nullable: false),
                Experience = table.Column<int>(type: "int", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InventoryNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsFocusOriented = table.Column<bool>(type: "bit", nullable: false),
                CultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CultureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoom = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdApplicationUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Characters", x => x.Id);
                table.ForeignKey(
                    name: "FK_Characters_AspNetUsers_IdApplicationUser",
                    column: x => x.IdApplicationUser,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Characters_Concepts_ConceptId",
                    column: x => x.ConceptId,
                    principalTable: "Concepts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Characters_Cults_CultId",
                    column: x => x.CultId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Characters_Cultures_CultureId",
                    column: x => x.CultureId,
                    principalTable: "Cultures",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Characters_Ranks_RankId",
                    column: x => x.RankId,
                    principalTable: "Ranks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Characters_Rooms_IdRoom",
                    column: x => x.IdRoom,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PotentialPrerequisites",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AttributeRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SkillRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SumRequired = table.Column<int>(type: "int", nullable: true),
                BackgroundRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                BackgroundLevelRequired = table.Column<int>(type: "int", nullable: true),
                IsBackgroundPrerequisite = table.Column<bool>(type: "bit", nullable: false),
                RankRequiredId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsRankPrerequisite = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PotentialPrerequisites", x => x.Id);
                table.ForeignKey(
                    name: "FK_PotentialPrerequisites_Attributes_AttributeRequiredId",
                    column: x => x.AttributeRequiredId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PotentialPrerequisites_Backgrounds_BackgroundRequiredId",
                    column: x => x.BackgroundRequiredId,
                    principalTable: "Backgrounds",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PotentialPrerequisites_Ranks_RankRequiredId",
                    column: x => x.RankRequiredId,
                    principalTable: "Ranks",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_PotentialPrerequisites_Skills_SkillRequiredId",
                    column: x => x.SkillRequiredId,
                    principalTable: "Skills",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "RankParentRanks",
            columns: table => new
            {
                ChildRankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ParentRankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RankParentRanks", x => new { x.ChildRankId, x.ParentRankId });
                table.ForeignKey(
                    name: "FK_RankParentRanks_Ranks_ChildRankId",
                    column: x => x.ChildRankId,
                    principalTable: "Ranks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RankParentRanks_Ranks_ParentRankId",
                    column: x => x.ParentRankId,
                    principalTable: "Ranks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RankPrerequisiteGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                IdGm = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                RankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Order = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RankPrerequisiteGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_RankPrerequisiteGroups_Ranks_RankId",
                    column: x => x.RankId,
                    principalTable: "Ranks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CultEquipment",
            columns: table => new
            {
                CultsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultEquipment", x => new { x.CultsId, x.EquipmentId });
                table.ForeignKey(
                    name: "FK_CultEquipment_Cults_CultsId",
                    column: x => x.CultsId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultEquipment_Equipments_EquipmentId",
                    column: x => x.EquipmentId,
                    principalTable: "Equipments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "NPCAttributes",
            columns: table => new
            {
                NPCId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NPCAttributes", x => new { x.NPCId, x.AttributeId });
                table.ForeignKey(
                    name: "FK_NPCAttributes_Attributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_NPCAttributes_NPCs_NPCId",
                    column: x => x.NPCId,
                    principalTable: "NPCs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "NPCSkills",
            columns: table => new
            {
                NPCId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NPCSkills", x => new { x.NPCId, x.SkillId });
                table.ForeignKey(
                    name: "FK_NPCSkills_NPCs_NPCId",
                    column: x => x.NPCId,
                    principalTable: "NPCs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_NPCSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RoomMapTokens",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IdRoomMap = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsNpc = table.Column<bool>(type: "bit", nullable: false),
                X = table.Column<double>(type: "float", nullable: false),
                Y = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomMapTokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoomMapTokens_RoomMaps_IdRoomMap",
                    column: x => x.IdRoomMap,
                    principalTable: "RoomMaps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CultWeapon",
            columns: table => new
            {
                CultsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WeaponId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CultWeapon", x => new { x.CultsId, x.WeaponId });
                table.ForeignKey(
                    name: "FK_CultWeapon_Cults_CultsId",
                    column: x => x.CultsId,
                    principalTable: "Cults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CultWeapon_Weapons_WeaponId",
                    column: x => x.WeaponId,
                    principalTable: "Weapons",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterArtifacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ArtifactId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ChargeInMagazine = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterArtifacts", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterArtifacts_Artifacts_ArtifactId",
                    column: x => x.ArtifactId,
                    principalTable: "Artifacts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterArtifacts_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterAttributes",
            columns: table => new
            {
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterAttributes", x => new { x.CharacterId, x.AttributeId });
                table.ForeignKey(
                    name: "FK_CharacterAttributes_Attributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterAttributes_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CharacterBackgrounds",
            columns: table => new
            {
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BackgroundId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterBackgrounds", x => new { x.CharacterId, x.BackgroundId });
                table.ForeignKey(
                    name: "FK_CharacterBackgrounds_Backgrounds_BackgroundId",
                    column: x => x.BackgroundId,
                    principalTable: "Backgrounds",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterBackgrounds_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterBurns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BurnId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WeakQuantity = table.Column<int>(type: "int", nullable: false),
                PotentQuantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterBurns", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterBurns_Burns_BurnId",
                    column: x => x.BurnId,
                    principalTable: "Burns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterBurns_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterEquipments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterEquipments", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterEquipments_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterEquipments_Equipments_EquipmentId",
                    column: x => x.EquipmentId,
                    principalTable: "Equipments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterPotentials",
            columns: table => new
            {
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PotentialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterPotentials", x => new { x.CharacterId, x.PotentialId });
                table.ForeignKey(
                    name: "FK_CharacterPotentials_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterPotentials_Potentials_PotentialId",
                    column: x => x.PotentialId,
                    principalTable: "Potentials",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterProtections",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProtectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Qualities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Encumbrance = table.Column<int>(type: "int", nullable: false),
                UsedSlots = table.Column<int>(type: "int", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterProtections", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterProtections_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterProtections_Protections_ProtectionId",
                    column: x => x.ProtectionId,
                    principalTable: "Protections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterSavedDiceRolls",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterSavedDiceRolls", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterSavedDiceRolls_Attributes_AttributeId",
                    column: x => x.AttributeId,
                    principalTable: "Attributes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CharacterSavedDiceRolls_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterSavedDiceRolls_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CharacterSkills",
            columns: table => new
            {
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterSkills", x => new { x.CharacterId, x.SkillId });
                table.ForeignKey(
                    name: "FK_CharacterSkills_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CharacterVehicles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UsedSlots = table.Column<int>(type: "int", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false),
                Qualities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BodyFlesh = table.Column<int>(type: "int", nullable: false),
                StructureTrauma = table.Column<int>(type: "int", nullable: false),
                BodyFleshLost = table.Column<int>(type: "int", nullable: false),
                StructureTraumaLost = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterVehicles", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterVehicles_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterVehicles_Vehicles_VehicleId",
                    column: x => x.VehicleId,
                    principalTable: "Vehicles",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CharacterWeapons",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CharacterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WeaponId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BulletsInMagazine = table.Column<int>(type: "int", nullable: false),
                Encumbrance = table.Column<int>(type: "int", nullable: false),
                UsedSlots = table.Column<int>(type: "int", nullable: false),
                Slots = table.Column<int>(type: "int", nullable: false),
                Qualities = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterWeapons", x => x.Id);
                table.ForeignKey(
                    name: "FK_CharacterWeapons_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterWeapons_Weapons_WeaponId",
                    column: x => x.WeaponId,
                    principalTable: "Weapons",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PotentialPotentialPrerequisite",
            columns: table => new
            {
                PotentialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrerequisitesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PotentialPotentialPrerequisite", x => new { x.PotentialId, x.PrerequisitesId });
                table.ForeignKey(
                    name: "FK_PotentialPotentialPrerequisite_PotentialPrerequisites_PrerequisitesId",
                    column: x => x.PrerequisitesId,
                    principalTable: "PotentialPrerequisites",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PotentialPotentialPrerequisite_Potentials_PotentialId",
                    column: x => x.PotentialId,
                    principalTable: "Potentials",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RankPrerequisiteGroupConditions",
            columns: table => new
            {
                GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrerequisiteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RankPrerequisiteGroupConditions", x => new { x.GroupId, x.PrerequisiteId });
                table.ForeignKey(
                    name: "FK_RankPrerequisiteGroupConditions_RankPrerequisiteGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "RankPrerequisiteGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RankPrerequisiteGroupConditions_RankPrerequisites_PrerequisiteId",
                    column: x => x.PrerequisiteId,
                    principalTable: "RankPrerequisites",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Artifacts_IdGm",
            table: "Artifacts",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_Email",
            table: "AspNetUsers",
            column: "Email",
            unique: true,
            filter: "[Email] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Attributes_IdGm",
            table: "Attributes",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_Backgrounds_IdGm",
            table: "Backgrounds",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_BaseNPCAttributes_AttributeId",
            table: "BaseNPCAttributes",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_BaseNPCs_IdGm",
            table: "BaseNPCs",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_BaseNPCSkills_SkillId",
            table: "BaseNPCSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_Burns_IdGm",
            table: "Burns",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_CAttributeCulture_CultureId",
            table: "CAttributeCulture",
            column: "CultureId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterArtifacts_ArtifactId",
            table: "CharacterArtifacts",
            column: "ArtifactId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterArtifacts_CharacterId",
            table: "CharacterArtifacts",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterAttributes_AttributeId",
            table: "CharacterAttributes",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterBackgrounds_BackgroundId",
            table: "CharacterBackgrounds",
            column: "BackgroundId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterBurns_BurnId",
            table: "CharacterBurns",
            column: "BurnId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterBurns_CharacterId",
            table: "CharacterBurns",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterEquipments_CharacterId",
            table: "CharacterEquipments",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterEquipments_EquipmentId",
            table: "CharacterEquipments",
            column: "EquipmentId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterPotentials_PotentialId",
            table: "CharacterPotentials",
            column: "PotentialId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterProtections_CharacterId",
            table: "CharacterProtections",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterProtections_ProtectionId",
            table: "CharacterProtections",
            column: "ProtectionId");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_ConceptId",
            table: "Characters",
            column: "ConceptId");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_CultId",
            table: "Characters",
            column: "CultId");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_CultureId",
            table: "Characters",
            column: "CultureId");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_IdApplicationUser",
            table: "Characters",
            column: "IdApplicationUser");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_IdRoom",
            table: "Characters",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_RankId",
            table: "Characters",
            column: "RankId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterSavedDiceRolls_AttributeId",
            table: "CharacterSavedDiceRolls",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterSavedDiceRolls_CharacterId",
            table: "CharacterSavedDiceRolls",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterSavedDiceRolls_SkillId",
            table: "CharacterSavedDiceRolls",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterSkills_SkillId",
            table: "CharacterSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterVehicles_CharacterId",
            table: "CharacterVehicles",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterVehicles_VehicleId",
            table: "CharacterVehicles",
            column: "VehicleId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterWeapons_CharacterId",
            table: "CharacterWeapons",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterWeapons_WeaponId",
            table: "CharacterWeapons",
            column: "WeaponId");

        migrationBuilder.CreateIndex(
            name: "IX_Concepts_BonusAttributeId",
            table: "Concepts",
            column: "BonusAttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_Concepts_IdGm",
            table: "Concepts",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_ConceptSkill_SkillId",
            table: "ConceptSkill",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_CultCulture_CultureId",
            table: "CultCulture",
            column: "CultureId");

        migrationBuilder.CreateIndex(
            name: "IX_CultEquipment_EquipmentId",
            table: "CultEquipment",
            column: "EquipmentId");

        migrationBuilder.CreateIndex(
            name: "IX_CultProtection_ProtectionId",
            table: "CultProtection",
            column: "ProtectionId");

        migrationBuilder.CreateIndex(
            name: "IX_Cults_IdGm",
            table: "Cults",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_CultSkill_CultId",
            table: "CultSkill",
            column: "CultId");

        migrationBuilder.CreateIndex(
            name: "IX_Cultures_IdGm",
            table: "Cultures",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_CultureSkill_CultureId",
            table: "CultureSkill",
            column: "CultureId");

        migrationBuilder.CreateIndex(
            name: "IX_CultWeapon_WeaponId",
            table: "CultWeapon",
            column: "WeaponId");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_EquipmentTypeId",
            table: "Equipments",
            column: "EquipmentTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_IdGm",
            table: "Equipments",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentTypes_IdGm",
            table: "EquipmentTypes",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_NPCAttributes_AttributeId",
            table: "NPCAttributes",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_NPCs_IdRoom",
            table: "NPCs",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_NPCSkills_SkillId",
            table: "NPCSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPotentialPrerequisite_PrerequisitesId",
            table: "PotentialPotentialPrerequisite",
            column: "PrerequisitesId");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPrerequisites_AttributeRequiredId",
            table: "PotentialPrerequisites",
            column: "AttributeRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPrerequisites_BackgroundRequiredId",
            table: "PotentialPrerequisites",
            column: "BackgroundRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPrerequisites_IdGm",
            table: "PotentialPrerequisites",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPrerequisites_RankRequiredId",
            table: "PotentialPrerequisites",
            column: "RankRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_PotentialPrerequisites_SkillRequiredId",
            table: "PotentialPrerequisites",
            column: "SkillRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_Potentials_CultId",
            table: "Potentials",
            column: "CultId");

        migrationBuilder.CreateIndex(
            name: "IX_Potentials_IdGm",
            table: "Potentials",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_Protections_IdGm",
            table: "Protections",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_RankParentRanks_ParentRankId",
            table: "RankParentRanks",
            column: "ParentRankId");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisiteGroupConditions_PrerequisiteId",
            table: "RankPrerequisiteGroupConditions",
            column: "PrerequisiteId");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisiteGroups_IdGm",
            table: "RankPrerequisiteGroups",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisiteGroups_RankId",
            table: "RankPrerequisiteGroups",
            column: "RankId");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisites_AttributeRequiredId",
            table: "RankPrerequisites",
            column: "AttributeRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisites_BackgroundRequiredId",
            table: "RankPrerequisites",
            column: "BackgroundRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisites_IdGm",
            table: "RankPrerequisites",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_RankPrerequisites_SkillRequiredId",
            table: "RankPrerequisites",
            column: "SkillRequiredId");

        migrationBuilder.CreateIndex(
            name: "IX_Ranks_CultId",
            table: "Ranks",
            column: "CultId");

        migrationBuilder.CreateIndex(
            name: "IX_Ranks_IdGm",
            table: "Ranks",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_RoomChatMessages_IdRoom",
            table: "RoomChatMessages",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_RoomCultRelationship_IdCult",
            table: "RoomCultRelationship",
            column: "IdCult");

        migrationBuilder.CreateIndex(
            name: "IX_RoomCultRelationship_IdRoom",
            table: "RoomCultRelationship",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_RoomMaps_IdRoom",
            table: "RoomMaps",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_RoomMapTokens_IdRoomMap_MemberId_IsNpc",
            table: "RoomMapTokens",
            columns: new[] { "IdRoomMap", "MemberId", "IsNpc" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Skills_CAttributeId",
            table: "Skills",
            column: "CAttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_Skills_IdGm",
            table: "Skills",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_UserRooms_IdApplicationUser",
            table: "UserRooms",
            column: "IdApplicationUser");

        migrationBuilder.CreateIndex(
            name: "IX_UserRooms_IdRoom",
            table: "UserRooms",
            column: "IdRoom");

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_CultId",
            table: "Vehicles",
            column: "CultId");

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_IdGm",
            table: "Vehicles",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_VehicleTypeId",
            table: "Vehicles",
            column: "VehicleTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_VehicleTypes_IdGm",
            table: "VehicleTypes",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_Weapons_AttributeId",
            table: "Weapons",
            column: "AttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_Weapons_IdGm",
            table: "Weapons",
            column: "IdGm");

        migrationBuilder.CreateIndex(
            name: "IX_Weapons_SkillId",
            table: "Weapons",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_Weapons_WeaponTypeId",
            table: "Weapons",
            column: "WeaponTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_WeaponTypes_IdGm",
            table: "WeaponTypes",
            column: "IdGm");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "BaseNPCAttributes");

        migrationBuilder.DropTable(
            name: "BaseNPCSkills");

        migrationBuilder.DropTable(
            name: "CAttributeCulture");

        migrationBuilder.DropTable(
            name: "CharacterArtifacts");

        migrationBuilder.DropTable(
            name: "CharacterAttributes");

        migrationBuilder.DropTable(
            name: "CharacterBackgrounds");

        migrationBuilder.DropTable(
            name: "CharacterBurns");

        migrationBuilder.DropTable(
            name: "CharacterEquipments");

        migrationBuilder.DropTable(
            name: "CharacterPotentials");

        migrationBuilder.DropTable(
            name: "CharacterProtections");

        migrationBuilder.DropTable(
            name: "CharacterSavedDiceRolls");

        migrationBuilder.DropTable(
            name: "CharacterSkills");

        migrationBuilder.DropTable(
            name: "CharacterVehicles");

        migrationBuilder.DropTable(
            name: "CharacterWeapons");

        migrationBuilder.DropTable(
            name: "ConceptSkill");

        migrationBuilder.DropTable(
            name: "CultCulture");

        migrationBuilder.DropTable(
            name: "CultEquipment");

        migrationBuilder.DropTable(
            name: "CultProtection");

        migrationBuilder.DropTable(
            name: "CultSkill");

        migrationBuilder.DropTable(
            name: "CultureSkill");

        migrationBuilder.DropTable(
            name: "CultWeapon");

        migrationBuilder.DropTable(
            name: "NPCAttributes");

        migrationBuilder.DropTable(
            name: "NPCSkills");

        migrationBuilder.DropTable(
            name: "PotentialPotentialPrerequisite");

        migrationBuilder.DropTable(
            name: "RankParentRanks");

        migrationBuilder.DropTable(
            name: "RankPrerequisiteGroupConditions");

        migrationBuilder.DropTable(
            name: "RoomChatMessages");

        migrationBuilder.DropTable(
            name: "RoomCultRelationship");

        migrationBuilder.DropTable(
            name: "RoomMapTokens");

        migrationBuilder.DropTable(
            name: "UserRooms");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "BaseNPCs");

        migrationBuilder.DropTable(
            name: "Artifacts");

        migrationBuilder.DropTable(
            name: "Burns");

        migrationBuilder.DropTable(
            name: "Vehicles");

        migrationBuilder.DropTable(
            name: "Characters");

        migrationBuilder.DropTable(
            name: "Equipments");

        migrationBuilder.DropTable(
            name: "Protections");

        migrationBuilder.DropTable(
            name: "Weapons");

        migrationBuilder.DropTable(
            name: "NPCs");

        migrationBuilder.DropTable(
            name: "PotentialPrerequisites");

        migrationBuilder.DropTable(
            name: "Potentials");

        migrationBuilder.DropTable(
            name: "RankPrerequisiteGroups");

        migrationBuilder.DropTable(
            name: "RankPrerequisites");

        migrationBuilder.DropTable(
            name: "RoomMaps");

        migrationBuilder.DropTable(
            name: "VehicleTypes");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "Concepts");

        migrationBuilder.DropTable(
            name: "Cultures");

        migrationBuilder.DropTable(
            name: "EquipmentTypes");

        migrationBuilder.DropTable(
            name: "WeaponTypes");

        migrationBuilder.DropTable(
            name: "Ranks");

        migrationBuilder.DropTable(
            name: "Backgrounds");

        migrationBuilder.DropTable(
            name: "Skills");

        migrationBuilder.DropTable(
            name: "Rooms");

        migrationBuilder.DropTable(
            name: "Cults");

        migrationBuilder.DropTable(
            name: "Attributes");
    }
}
