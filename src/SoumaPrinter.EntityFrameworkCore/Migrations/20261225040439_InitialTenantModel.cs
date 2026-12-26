using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoumaPrinter.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20261225040439_InitialTenantModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AbpAuditLogExcelFiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                FileName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogExcelFiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpAuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ApplicationName = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                TenantName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ImpersonatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ImpersonatorUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ImpersonatorTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ImpersonatorTenantName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ExecutionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExecutionDuration = table.Column<int>(type: "int", nullable: false),
                ClientIpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ClientName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                ClientId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                CorrelationId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                BrowserInfo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                HttpMethod = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                Url = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Exceptions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Comments = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                HttpStatusCode = table.Column<int>(type: "int", nullable: true),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpClaimTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Required = table.Column<bool>(type: "bit", nullable: false),
                IsStatic = table.Column<bool>(type: "bit", nullable: false),
                Regex = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                RegexDescription = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ValueType = table.Column<int>(type: "int", nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpClaimTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpLinkUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                TargetUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TargetTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpLinkUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpOrganizationUnits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Code = table.Column<string>(type: "nvarchar(95)", maxLength: 95, nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                EntityVersion = table.Column<int>(type: "int", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpOrganizationUnits", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId",
                    column: x => x.ParentId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AbpPermissionGrants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpPermissionGrants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpPermissionGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpPermissionGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpPermissions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ResourceName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ManagementPermissionName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                ParentName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                DisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                MultiTenancySide = table.Column<byte>(type: "tinyint", nullable: false),
                Providers = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                StateCheckers = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpPermissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpResourcePermissionGrants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ResourceName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ResourceKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpResourcePermissionGrants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpRoles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                IsDefault = table.Column<bool>(type: "bit", nullable: false),
                IsStatic = table.Column<bool>(type: "bit", nullable: false),
                IsPublic = table.Column<bool>(type: "bit", nullable: false),
                EntityVersion = table.Column<int>(type: "int", nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpSecurityLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ApplicationName = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: true),
                Identity = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: true),
                Action = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                TenantName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ClientId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                CorrelationId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ClientIpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                BrowserInfo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpSecurityLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SessionId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Device = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                DeviceInfo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClientId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                IpAddresses = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                SignedIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastAccessed = table.Column<DateTime>(type: "datetime2", nullable: true),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpTenants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                NormalizedName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                EntityVersion = table.Column<int>(type: "int", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpTenants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserDelegations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SourceUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TargetUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserDelegations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Surname = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                IsExternal = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                ShouldChangePasswordOnNextLogin = table.Column<bool>(type: "bit", nullable: false),
                EntityVersion = table.Column<int>(type: "int", nullable: false),
                LastPasswordChangeTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LastSignInTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Leaved = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpAuditLogActions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AuditLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ServiceName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                MethodName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                Parameters = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ExecutionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExecutionDuration = table.Column<int>(type: "int", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogActions", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpAuditLogActions_AbpAuditLogs_AuditLogId",
                    column: x => x.AuditLogId,
                    principalTable: "AbpAuditLogs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpEntityChanges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AuditLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ChangeTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ChangeType = table.Column<byte>(type: "tinyint", nullable: false),
                EntityTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EntityId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                EntityTypeFullName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpEntityChanges", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpEntityChanges_AbpAuditLogs_AuditLogId",
                    column: x => x.AuditLogId,
                    principalTable: "AbpAuditLogs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpOrganizationUnitRoles",
            columns: table => new
            {
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrganizationUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpOrganizationUnitRoles", x => new { x.OrganizationUnitId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnitRoles_AbpOrganizationUnits_OrganizationUnitId",
                    column: x => x.OrganizationUnitId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnitRoles_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpRoleClaims",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ClaimType = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ClaimValue = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpRoleClaims_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpTenantConnectionStrings",
            columns: table => new
            {
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Value = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpTenantConnectionStrings", x => new { x.TenantId, x.Name });
                table.ForeignKey(
                    name: "FK_AbpTenantConnectionStrings_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccessRules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NetworkRange = table.Column<string>(type: "varchar(64)", nullable: true),
                MachineIdentity = table.Column<string>(type: "nvarchar(200)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccessRules", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccessRules_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CardModels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(50)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                PreviewMode = table.Column<byte>(type: "tinyint", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CardModels", x => x.Id);
                table.UniqueConstraint("AK_CardModels_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_CardModels_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CardTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(50)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CardTypes", x => x.Id);
                table.UniqueConstraint("AK_CardTypes_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_CardTypes_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClientGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MachineName = table.Column<string>(type: "nvarchar(150)", nullable: false),
                ServicePrincipal = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
                table.UniqueConstraint("AK_Clients_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Clients_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DataSources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(120)", nullable: false),
                Kind = table.Column<string>(type: "varchar(20)", nullable: false),
                SecretRef = table.Column<string>(type: "nvarchar(180)", nullable: true),
                Active = table.Column<bool>(type: "bit", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataSources", x => x.Id);
                table.UniqueConstraint("AK_DataSources_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_DataSources_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ErrorCatalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(60)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", nullable: false),
                Severity = table.Column<byte>(type: "tinyint", nullable: false),
                Guidance = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RequiresManager = table.Column<bool>(type: "bit", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ErrorCatalog", x => x.Id);
                table.UniqueConstraint("AK_ErrorCatalog_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_ErrorCatalog_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Priorities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(40)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Weight = table.Column<int>(type: "int", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Priorities", x => x.Id);
                table.UniqueConstraint("AK_Priorities_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Priorities_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Regions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(40)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(120)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Regions", x => x.Id);
                table.UniqueConstraint("AK_Regions_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Regions_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ReportDefinitions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", nullable: false),
                LayoutJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ScheduleCode = table.Column<string>(type: "varchar(20)", nullable: true),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReportDefinitions", x => x.Id);
                table.UniqueConstraint("AK_ReportDefinitions_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_ReportDefinitions_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RequestTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(50)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RequestTypes", x => x.Id);
                table.UniqueConstraint("AK_RequestTypes_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_RequestTypes_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SecurityPolicies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MinLength = table.Column<int>(type: "int", nullable: false),
                MaxFailures = table.Column<int>(type: "int", nullable: false),
                LockMinutes = table.Column<int>(type: "int", nullable: false),
                IdleMinutes = table.Column<int>(type: "int", nullable: false),
                MaxSessions = table.Column<int>(type: "int", nullable: false),
                Rules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SecurityPolicies", x => x.Id);
                table.ForeignKey(
                    name: "FK_SecurityPolicies_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Sessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TokenHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                IpAddress = table.Column<string>(type: "varchar(45)", nullable: false),
                Machine = table.Column<string>(type: "nvarchar(128)", nullable: true),
                ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Sessions_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SoftwarePackages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VersionCode = table.Column<string>(type: "varchar(40)", nullable: false),
                Component = table.Column<string>(type: "varchar(60)", nullable: false),
                PackageHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                Signature = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                PackageRef = table.Column<string>(type: "nvarchar(256)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SoftwarePackages", x => x.Id);
                table.UniqueConstraint("AK_SoftwarePackages_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_SoftwarePackages_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StatusLabels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Category = table.Column<string>(type: "varchar(32)", nullable: false),
                Code = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Color = table.Column<string>(type: "char(7)", nullable: false),
                Icon = table.Column<string>(type: "varchar(60)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StatusLabels", x => x.Id);
                table.ForeignKey(
                    name: "FK_StatusLabels_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserClaims",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ClaimType = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ClaimValue = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpUserClaims_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserLogins",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ProviderKey = table.Column<string>(type: "nvarchar(196)", maxLength: 196, nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserLogins", x => new { x.UserId, x.LoginProvider });
                table.ForeignKey(
                    name: "FK_AbpUserLogins_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserOrganizationUnits",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrganizationUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserOrganizationUnits", x => new { x.OrganizationUnitId, x.UserId });
                table.ForeignKey(
                    name: "FK_AbpUserOrganizationUnits_AbpOrganizationUnits_OrganizationUnitId",
                    column: x => x.OrganizationUnitId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserPasskeys",
            columns: table => new
            {
                CredentialId = table.Column<byte[]>(type: "varbinary(1024)", maxLength: 1024, nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserPasskeys", x => x.CredentialId);
                table.ForeignKey(
                    name: "FK_AbpUserPasskeys_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserPasswordHistories",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Password = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserPasswordHistories", x => new { x.UserId, x.Password });
                table.ForeignKey(
                    name: "FK_AbpUserPasswordHistories_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AbpUserRoles_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpUserRoles_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AbpUserTokens_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpEntityPropertyChanges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EntityChangeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NewValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                OriginalValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                PropertyName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                PropertyTypeFullName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpEntityPropertyChanges", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpEntityPropertyChanges_AbpEntityChanges_EntityChangeId",
                    column: x => x.EntityChangeId,
                    principalTable: "AbpEntityChanges",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EzCadJobs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                JobCode = table.Column<string>(type: "varchar(50)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", nullable: false),
                Side = table.Column<string>(type: "char(1)", nullable: false),
                VersionNo = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(240)", nullable: false),
                Ciphertext = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                KeyRef = table.Column<string>(type: "nvarchar(200)", nullable: false),
                FileHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Active = table.Column<bool>(type: "bit", nullable: false),
                IsDefault = table.Column<bool>(type: "bit", nullable: false),
                RequiresSdk = table.Column<string>(type: "nvarchar(120)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EzCadJobs", x => x.Id);
                table.UniqueConstraint("AK_EzCadJobs_TenantId_Id", x => new { x.TenantId, x.Id });
                table.CheckConstraint("CK_Template", "RIGHT(FileName,4)='.ezd' AND Side IN ('F','B')");
                table.ForeignKey(
                    name: "FK_EzCadJobs_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EzCadJobs_CardModels_TenantId_ModelId",
                    columns: x => new { x.TenantId, x.ModelId },
                    principalTable: "CardModels",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FormVersions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VersionNo = table.Column<int>(type: "int", nullable: false),
                LayoutJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Published = table.Column<bool>(type: "bit", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormVersions", x => x.Id);
                table.UniqueConstraint("AK_FormVersions_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_FormVersions_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FormVersions_CardModels_TenantId_ModelId",
                    columns: x => new { x.TenantId, x.ModelId },
                    principalTable: "CardModels",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserModels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserModels", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserModels_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_UserModels_CardModels_TenantId_ModelId",
                    columns: x => new { x.TenantId, x.ModelId },
                    principalTable: "CardModels",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Printers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", nullable: false),
                HardwareModel = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                Duplex = table.Column<bool>(type: "bit", nullable: false),
                SdkVersion = table.Column<string>(type: "varchar(50)", nullable: true),
                SettingsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                DongleSerial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Locked = table.Column<bool>(type: "bit", nullable: false),
                TimeoutSeconds = table.Column<int>(type: "int", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Printers", x => x.Id);
                table.UniqueConstraint("AK_Printers_TenantId_Id", x => new { x.TenantId, x.Id });
                table.CheckConstraint("CK_Timeout", "TimeoutSeconds BETWEEN 1 AND 60");
                table.ForeignKey(
                    name: "FK_Printers_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Printers_Clients_TenantId_ClientId",
                    columns: x => new { x.TenantId, x.ClientId },
                    principalTable: "Clients",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ApiContracts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VersionNo = table.Column<int>(type: "int", nullable: false),
                Protocol = table.Column<string>(type: "varchar(20)", nullable: false),
                DeliveryMode = table.Column<string>(type: "varchar(10)", nullable: true),
                ConfigJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SendResults = table.Column<bool>(type: "bit", nullable: false),
                AllowOffline = table.Column<bool>(type: "bit", nullable: false),
                PollSeconds = table.Column<int>(type: "int", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApiContracts", x => x.Id);
                table.UniqueConstraint("AK_ApiContracts_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_ApiContracts_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ApiContracts_DataSources_TenantId_SourceId",
                    columns: x => new { x.TenantId, x.SourceId },
                    principalTable: "DataSources",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintBatches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupCode = table.Column<string>(type: "nvarchar(100)", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(160)", nullable: false),
                Paused = table.Column<bool>(type: "bit", nullable: false),
                StopOnError = table.Column<bool>(type: "bit", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintBatches", x => x.Id);
                table.UniqueConstraint("AK_PrintBatches_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_PrintBatches_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintBatches_DataSources_TenantId_SourceId",
                    columns: x => new { x.TenantId, x.SourceId },
                    principalTable: "DataSources",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Branches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "varchar(40)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(120)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branches", x => x.Id);
                table.UniqueConstraint("AK_Branches_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Branches_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Branches_Regions_TenantId_RegionId",
                    columns: x => new { x.TenantId, x.RegionId },
                    principalTable: "Regions",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ReportArchive",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FromDate = table.Column<string>(type: "char(8)", nullable: false),
                ToDate = table.Column<string>(type: "char(8)", nullable: false),
                FileType = table.Column<string>(type: "varchar(8)", nullable: false),
                EncryptedFile = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                KeyRef = table.Column<string>(type: "nvarchar(200)", nullable: false),
                FileHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReportArchive", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReportArchive_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ReportArchive_ReportDefinitions_TenantId_ReportId",
                    columns: x => new { x.TenantId, x.ReportId },
                    principalTable: "ReportDefinitions",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Deployments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AppliedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ResultCode = table.Column<string>(type: "varchar(60)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Deployments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Deployments_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deployments_Clients_TenantId_ClientId",
                    columns: x => new { x.TenantId, x.ClientId },
                    principalTable: "Clients",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deployments_SoftwarePackages_TenantId_PackageId",
                    columns: x => new { x.TenantId, x.PackageId },
                    principalTable: "SoftwarePackages",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FormFields",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FieldKey = table.Column<string>(type: "varchar(80)", nullable: false),
                Label = table.Column<string>(type: "nvarchar(150)", nullable: false),
                DataKind = table.Column<string>(type: "varchar(40)", nullable: false),
                Position = table.Column<int>(type: "int", nullable: false),
                Required = table.Column<bool>(type: "bit", nullable: false),
                Sensitive = table.Column<bool>(type: "bit", nullable: false),
                RulesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FrontVariable = table.Column<string>(type: "nvarchar(120)", nullable: true),
                BackVariable = table.Column<string>(type: "nvarchar(120)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormFields", x => x.Id);
                table.ForeignKey(
                    name: "FK_FormFields_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FormFields_FormVersions_TenantId_FormId",
                    columns: x => new { x.TenantId, x.FormId },
                    principalTable: "FormVersions",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Licenses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SignedPayload = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Licenses", x => x.Id);
                table.UniqueConstraint("AK_Licenses_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Licenses_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Licenses_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrinterCommands",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CommandKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BootId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CommandType = table.Column<string>(type: "varchar(25)", nullable: false),
                CommandStatus = table.Column<byte>(type: "tinyint", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ExpiresUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReceivedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ExecutedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ResultCode = table.Column<string>(type: "varchar(60)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrinterCommands", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrinterCommands_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterCommands_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrinterEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EventCode = table.Column<string>(type: "varchar(60)", nullable: false),
                Details = table.Column<string>(type: "nvarchar(512)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrinterEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrinterEvents_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterEvents_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrinterModels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrinterModels", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrinterModels_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterModels_CardModels_TenantId_ModelId",
                    columns: x => new { x.TenantId, x.ModelId },
                    principalTable: "CardModels",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterModels_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrinterStatus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BootId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                HeartbeatUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                Running = table.Column<bool>(type: "bit", nullable: false),
                QueueStatus = table.Column<byte>(type: "tinyint", nullable: false),
                DeviceReady = table.Column<bool>(type: "bit", nullable: false),
                LicenseValid = table.Column<bool>(type: "bit", nullable: false),
                CurrentStep = table.Column<byte>(type: "tinyint", nullable: false),
                ServiceVersion = table.Column<string>(type: "varchar(50)", nullable: true),
                SensorsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastError = table.Column<string>(type: "varchar(80)", nullable: true),
                Stamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrinterStatus", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrinterStatus_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterStatus_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FieldMappings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Direction = table.Column<string>(type: "char(1)", nullable: false),
                ExternalKey = table.Column<string>(type: "nvarchar(200)", nullable: false),
                InternalKey = table.Column<string>(type: "varchar(80)", nullable: false),
                RuleJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FieldMappings", x => x.Id);
                table.ForeignKey(
                    name: "FK_FieldMappings_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FieldMappings_ApiContracts_TenantId_ContractId",
                    columns: x => new { x.TenantId, x.ContractId },
                    principalTable: "ApiContracts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ImportRuns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceReference = table.Column<string>(type: "nvarchar(180)", nullable: true),
                Accepted = table.Column<int>(type: "int", nullable: false),
                Rejected = table.Column<int>(type: "int", nullable: false),
                FinishedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_ImportRuns_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ImportRuns_ApiContracts_TenantId_ContractId",
                    columns: x => new { x.TenantId, x.ContractId },
                    principalTable: "ApiContracts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrinterBranches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrinterBranches", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrinterBranches_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterBranches_Branches_TenantId_BranchId",
                    columns: x => new { x.TenantId, x.BranchId },
                    principalTable: "Branches",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrinterBranches_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintOrders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                OriginalOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ReservationRef = table.Column<string>(type: "nvarchar(128)", nullable: true),
                ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CardTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PriorityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FrontJobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BackJobId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                PreviewApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ScheduledUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                EncodeStatus = table.Column<byte>(type: "tinyint", nullable: false),
                FrontStatus = table.Column<byte>(type: "tinyint", nullable: false),
                BackStatus = table.Column<byte>(type: "tinyint", nullable: false),
                CardOutputStatus = table.Column<byte>(type: "tinyint", nullable: false),
                LastFour = table.Column<string>(type: "char(4)", nullable: true),
                DurationMs = table.Column<long>(type: "bigint", nullable: true),
                RequestRef = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: false),
                ItemRef = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false),
                BankStatus = table.Column<int>(type: "int", nullable: false),
                CurrentStep = table.Column<int>(type: "int", nullable: false),
                Weight = table.Column<int>(type: "int", nullable: false),
                IssueNo = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<string>(type: "char(8)", nullable: true),
                StartTime = table.Column<string>(type: "char(6)", nullable: true),
                EndDate = table.Column<string>(type: "char(8)", nullable: true),
                EndTime = table.Column<string>(type: "char(6)", nullable: true),
                Stamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintOrders", x => x.Id);
                table.UniqueConstraint("AK_PrintOrders_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_PrintOrders_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_ApiContracts_TenantId_ContractId",
                    columns: x => new { x.TenantId, x.ContractId },
                    principalTable: "ApiContracts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_Branches_TenantId_BranchId",
                    columns: x => new { x.TenantId, x.BranchId },
                    principalTable: "Branches",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_CardModels_TenantId_ModelId",
                    columns: x => new { x.TenantId, x.ModelId },
                    principalTable: "CardModels",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_CardTypes_TenantId_CardTypeId",
                    columns: x => new { x.TenantId, x.CardTypeId },
                    principalTable: "CardTypes",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_DataSources_TenantId_SourceId",
                    columns: x => new { x.TenantId, x.SourceId },
                    principalTable: "DataSources",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_EzCadJobs_TenantId_BackJobId",
                    columns: x => new { x.TenantId, x.BackJobId },
                    principalTable: "EzCadJobs",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_EzCadJobs_TenantId_FrontJobId",
                    columns: x => new { x.TenantId, x.FrontJobId },
                    principalTable: "EzCadJobs",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_FormVersions_TenantId_FormId",
                    columns: x => new { x.TenantId, x.FormId },
                    principalTable: "FormVersions",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_PrintBatches_TenantId_BatchId",
                    columns: x => new { x.TenantId, x.BatchId },
                    principalTable: "PrintBatches",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_PrintOrders_TenantId_OriginalOrderId",
                    columns: x => new { x.TenantId, x.OriginalOrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_Priorities_TenantId_PriorityId",
                    columns: x => new { x.TenantId, x.PriorityId },
                    principalTable: "Priorities",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrders_RequestTypes_TenantId_RequestTypeId",
                    columns: x => new { x.TenantId, x.RequestTypeId },
                    principalTable: "RequestTypes",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LicenseEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LicenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EventCode = table.Column<string>(type: "varchar(50)", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(255)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LicenseEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_LicenseEvents_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LicenseEvents_Licenses_TenantId_LicenseId",
                    columns: x => new { x.TenantId, x.LicenseId },
                    principalTable: "Licenses",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LicenseEvents_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ApiTransactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CorrelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Operation = table.Column<string>(type: "varchar(50)", nullable: false),
                HttpCode = table.Column<int>(type: "int", nullable: true),
                BankCode = table.Column<string>(type: "varchar(80)", nullable: true),
                ElapsedMs = table.Column<int>(type: "int", nullable: true),
                Success = table.Column<bool>(type: "bit", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApiTransactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApiTransactions_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ApiTransactions_ApiContracts_TenantId_ContractId",
                    columns: x => new { x.TenantId, x.ContractId },
                    principalTable: "ApiContracts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ApiTransactions_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "BankOutbox",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DeliveryKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NextTryUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                LeaseUntilUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ResponseRef = table.Column<string>(type: "nvarchar(128)", nullable: true),
                ConfirmedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BankOutbox", x => x.Id);
                table.ForeignKey(
                    name: "FK_BankOutbox_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_BankOutbox_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintAttempts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttemptKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BootId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DeadlineUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                FinishedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                Outcome = table.Column<byte>(type: "tinyint", nullable: true),
                CurrentStep = table.Column<byte>(type: "tinyint", nullable: false),
                ErrorCode = table.Column<string>(type: "varchar(60)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintAttempts", x => x.Id);
                table.UniqueConstraint("AK_PrintAttempts_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_PrintAttempts_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintAttempts_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintAttempts_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintOrderData",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                KeyRef = table.Column<string>(type: "nvarchar(200)", nullable: false),
                FirstName = table.Column<byte[]>(type: "varbinary(512)", nullable: true),
                LastName = table.Column<byte[]>(type: "varbinary(512)", nullable: true),
                PanNo = table.Column<byte[]>(type: "varbinary(256)", nullable: true),
                ExpDate = table.Column<byte[]>(type: "varbinary(256)", nullable: true),
                PartA = table.Column<byte[]>(type: "varbinary(1200)", nullable: true),
                PartB = table.Column<byte[]>(type: "varbinary(1200)", nullable: true),
                PartC = table.Column<byte[]>(type: "varbinary(1200)", nullable: true),
                PartD = table.Column<byte[]>(type: "varbinary(1200)", nullable: true),
                OptionalText = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                DynamicFields = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                PurgeAfterUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintOrderData", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrintOrderData_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintOrderData_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintTransfers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FromPrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ToPrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ActorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(300)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintTransfers", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrintTransfers_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintTransfers_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintTransfers_Printers_TenantId_FromPrinterId",
                    columns: x => new { x.TenantId, x.FromPrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintTransfers_Printers_TenantId_ToPrinterId",
                    columns: x => new { x.TenantId, x.ToPrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ReprintRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(300)", nullable: false),
                Decision = table.Column<string>(type: "char(1)", nullable: true),
                ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DecidedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                NewOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReprintRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReprintRequests_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ReprintRequests_PrintOrders_TenantId_NewOrderId",
                    columns: x => new { x.TenantId, x.NewOrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ReprintRequests_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StockMovements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Quantity = table.Column<int>(type: "int", nullable: false),
                MovementType = table.Column<string>(type: "varchar(30)", nullable: false),
                ActorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockMovements", x => x.Id);
                table.ForeignKey(
                    name: "FK_StockMovements_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Branches_TenantId_BranchId",
                    columns: x => new { x.TenantId, x.BranchId },
                    principalTable: "Branches",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ErrorLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrinterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ErrorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeviceCode = table.Column<string>(type: "varchar(60)", nullable: true),
                Details = table.Column<string>(type: "nvarchar(512)", nullable: true),
                ResolvedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ResolvedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ErrorLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ErrorLogs_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ErrorLogs_ErrorCatalog_TenantId_ErrorId",
                    columns: x => new { x.TenantId, x.ErrorId },
                    principalTable: "ErrorCatalog",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ErrorLogs_PrintAttempts_TenantId_AttemptId",
                    columns: x => new { x.TenantId, x.AttemptId },
                    principalTable: "PrintAttempts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ErrorLogs_Printers_TenantId_PrinterId",
                    columns: x => new { x.TenantId, x.PrinterId },
                    principalTable: "Printers",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OperatorReviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Resolution = table.Column<string>(type: "varchar(20)", nullable: false),
                Note = table.Column<string>(type: "nvarchar(500)", nullable: true),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OperatorReviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_OperatorReviews_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OperatorReviews_PrintAttempts_TenantId_AttemptId",
                    columns: x => new { x.TenantId, x.AttemptId },
                    principalTable: "PrintAttempts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PrintStatusHistory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                OldStatus = table.Column<byte>(type: "tinyint", nullable: true),
                NewStatus = table.Column<byte>(type: "tinyint", nullable: false),
                StepCode = table.Column<byte>(type: "tinyint", nullable: false),
                Actor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InsertDate = table.Column<string>(type: "char(8)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')"),
                InsertTime = table.Column<string>(type: "char(6)", nullable: true, defaultValueSql: "FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')"),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintStatusHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrintStatusHistory_AbpTenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "AbpTenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintStatusHistory_PrintAttempts_TenantId_AttemptId",
                    columns: x => new { x.TenantId, x.AttemptId },
                    principalTable: "PrintAttempts",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrintStatusHistory_PrintOrders_TenantId_OrderId",
                    columns: x => new { x.TenantId, x.OrderId },
                    principalTable: "PrintOrders",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogActions_AuditLogId",
            table: "AbpAuditLogActions",
            column: "AuditLogId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogActions_TenantId_ServiceName_MethodName_ExecutionTime",
            table: "AbpAuditLogActions",
            columns: new[] { "TenantId", "ServiceName", "MethodName", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogs_TenantId_ExecutionTime",
            table: "AbpAuditLogs",
            columns: new[] { "TenantId", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogs_TenantId_UserId_ExecutionTime",
            table: "AbpAuditLogs",
            columns: new[] { "TenantId", "UserId", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityChanges_AuditLogId",
            table: "AbpEntityChanges",
            column: "AuditLogId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityChanges_TenantId_EntityTypeFullName_EntityId",
            table: "AbpEntityChanges",
            columns: new[] { "TenantId", "EntityTypeFullName", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityPropertyChanges_EntityChangeId",
            table: "AbpEntityPropertyChanges",
            column: "EntityChangeId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpLinkUsers_SourceUserId_SourceTenantId_TargetUserId_TargetTenantId",
            table: "AbpLinkUsers",
            columns: new[] { "SourceUserId", "SourceTenantId", "TargetUserId", "TargetTenantId" },
            unique: true,
            filter: "[SourceTenantId] IS NOT NULL AND [TargetTenantId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnitRoles_RoleId_OrganizationUnitId",
            table: "AbpOrganizationUnitRoles",
            columns: new[] { "RoleId", "OrganizationUnitId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnits_Code",
            table: "AbpOrganizationUnits",
            column: "Code");

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnits_ParentId",
            table: "AbpOrganizationUnits",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpPermissionGrants_TenantId_Name_ProviderName_ProviderKey",
            table: "AbpPermissionGrants",
            columns: new[] { "TenantId", "Name", "ProviderName", "ProviderKey" },
            unique: true,
            filter: "[TenantId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AbpPermissionGroups_Name",
            table: "AbpPermissionGroups",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AbpPermissions_GroupName",
            table: "AbpPermissions",
            column: "GroupName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpPermissions_ResourceName_Name",
            table: "AbpPermissions",
            columns: new[] { "ResourceName", "Name" },
            unique: true,
            filter: "[ResourceName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AbpResourcePermissionGrants_TenantId_Name_ResourceName_ResourceKey_ProviderName_ProviderKey",
            table: "AbpResourcePermissionGrants",
            columns: new[] { "TenantId", "Name", "ResourceName", "ResourceKey", "ProviderName", "ProviderKey" },
            unique: true,
            filter: "[TenantId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AbpRoleClaims_RoleId",
            table: "AbpRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpRoles_NormalizedName",
            table: "AbpRoles",
            column: "NormalizedName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_Action",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "Action" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_ApplicationName",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "ApplicationName" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_Identity",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "Identity" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_UserId",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_Device",
            table: "AbpSessions",
            column: "Device");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_SessionId",
            table: "AbpSessions",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_TenantId_UserId",
            table: "AbpSessions",
            columns: new[] { "TenantId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpTenants_Name",
            table: "AbpTenants",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_AbpTenants_NormalizedName",
            table: "AbpTenants",
            column: "NormalizedName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserClaims_UserId",
            table: "AbpUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserLogins_LoginProvider_ProviderKey",
            table: "AbpUserLogins",
            columns: new[] { "LoginProvider", "ProviderKey" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserOrganizationUnits_UserId_OrganizationUnitId",
            table: "AbpUserOrganizationUnits",
            columns: new[] { "UserId", "OrganizationUnitId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserPasskeys_UserId",
            table: "AbpUserPasskeys",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserRoles_RoleId_UserId",
            table: "AbpUserRoles",
            columns: new[] { "RoleId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_Email",
            table: "AbpUsers",
            column: "Email");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_NormalizedEmail",
            table: "AbpUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_NormalizedUserName",
            table: "AbpUsers",
            column: "NormalizedUserName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_UserName",
            table: "AbpUsers",
            column: "UserName");

        migrationBuilder.CreateIndex(
            name: "IX_AccessRules_TenantId",
            table: "AccessRules",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_ApiContracts_TenantId_SourceId_VersionNo",
            table: "ApiContracts",
            columns: new[] { "TenantId", "SourceId", "VersionNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApiTransactions_TenantId_ContractId",
            table: "ApiTransactions",
            columns: new[] { "TenantId", "ContractId" });

        migrationBuilder.CreateIndex(
            name: "IX_ApiTransactions_TenantId_CorrelationId",
            table: "ApiTransactions",
            columns: new[] { "TenantId", "CorrelationId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApiTransactions_TenantId_OrderId",
            table: "ApiTransactions",
            columns: new[] { "TenantId", "OrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_BankOutbox_TenantId_DeliveryKey",
            table: "BankOutbox",
            columns: new[] { "TenantId", "DeliveryKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BankOutbox_TenantId_OrderId",
            table: "BankOutbox",
            columns: new[] { "TenantId", "OrderId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_TenantId_Code",
            table: "Branches",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_TenantId_RegionId",
            table: "Branches",
            columns: new[] { "TenantId", "RegionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CardModels_TenantId_Code",
            table: "CardModels",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CardTypes_TenantId_Code",
            table: "CardTypes",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clients_TenantId_ClientGuid",
            table: "Clients",
            columns: new[] { "TenantId", "ClientGuid" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clients_TenantId_ServicePrincipal",
            table: "Clients",
            columns: new[] { "TenantId", "ServicePrincipal" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Deployments_TenantId_ClientId",
            table: "Deployments",
            columns: new[] { "TenantId", "ClientId" });

        migrationBuilder.CreateIndex(
            name: "IX_Deployments_TenantId_PackageId",
            table: "Deployments",
            columns: new[] { "TenantId", "PackageId" });

        migrationBuilder.CreateIndex(
            name: "IX_ErrorCatalog_TenantId_Code",
            table: "ErrorCatalog",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ErrorLogs_TenantId_AttemptId",
            table: "ErrorLogs",
            columns: new[] { "TenantId", "AttemptId" });

        migrationBuilder.CreateIndex(
            name: "IX_ErrorLogs_TenantId_ErrorId",
            table: "ErrorLogs",
            columns: new[] { "TenantId", "ErrorId" });

        migrationBuilder.CreateIndex(
            name: "IX_ErrorLogs_TenantId_PrinterId",
            table: "ErrorLogs",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_EzCadJobs_TenantId_ModelId_Side",
            table: "EzCadJobs",
            columns: new[] { "TenantId", "ModelId", "Side" },
            unique: true,
            filter: "[IsDefault]=1");

        migrationBuilder.CreateIndex(
            name: "IX_EzCadJobs_TenantId_ModelId_Side_JobCode_VersionNo",
            table: "EzCadJobs",
            columns: new[] { "TenantId", "ModelId", "Side", "JobCode", "VersionNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FieldMappings_TenantId_ContractId_Direction_InternalKey",
            table: "FieldMappings",
            columns: new[] { "TenantId", "ContractId", "Direction", "InternalKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FormFields_TenantId_FormId_FieldKey",
            table: "FormFields",
            columns: new[] { "TenantId", "FormId", "FieldKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FormVersions_TenantId_ModelId_VersionNo",
            table: "FormVersions",
            columns: new[] { "TenantId", "ModelId", "VersionNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ImportRuns_TenantId_ContractId",
            table: "ImportRuns",
            columns: new[] { "TenantId", "ContractId" });

        migrationBuilder.CreateIndex(
            name: "IX_LicenseEvents_TenantId_LicenseId",
            table: "LicenseEvents",
            columns: new[] { "TenantId", "LicenseId" });

        migrationBuilder.CreateIndex(
            name: "IX_LicenseEvents_TenantId_PrinterId",
            table: "LicenseEvents",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_Licenses_TenantId_PrinterId",
            table: "Licenses",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_OperatorReviews_TenantId_AttemptId",
            table: "OperatorReviews",
            columns: new[] { "TenantId", "AttemptId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_AttemptKey",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "AttemptKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_BootId",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_OrderId",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "OrderId" },
            unique: true,
            filter: "[FinishedUtc] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PrintAttempts_TenantId_PrinterId",
            table: "PrintAttempts",
            columns: new[] { "TenantId", "PrinterId" },
            unique: true,
            filter: "[FinishedUtc] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PrintBatches_TenantId_SourceId_GroupCode",
            table: "PrintBatches",
            columns: new[] { "TenantId", "SourceId", "GroupCode" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterBranches_TenantId_BranchId",
            table: "PrinterBranches",
            columns: new[] { "TenantId", "BranchId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterBranches_TenantId_PrinterId_BranchId",
            table: "PrinterBranches",
            columns: new[] { "TenantId", "PrinterId", "BranchId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_BootId",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_CommandKey",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "CommandKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "GroupKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_GroupKey_PrinterId",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "GroupKey", "PrinterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterCommands_TenantId_PrinterId",
            table: "PrinterCommands",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterEvents_TenantId_PrinterId",
            table: "PrinterEvents",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterModels_TenantId_ModelId",
            table: "PrinterModels",
            columns: new[] { "TenantId", "ModelId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrinterModels_TenantId_PrinterId_ModelId",
            table: "PrinterModels",
            columns: new[] { "TenantId", "PrinterId", "ModelId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Printers_TenantId_ClientId",
            table: "Printers",
            columns: new[] { "TenantId", "ClientId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Printers_TenantId_Code",
            table: "Printers",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Printers_TenantId_SerialNumber",
            table: "Printers",
            columns: new[] { "TenantId", "SerialNumber" },
            unique: true,
            filter: "[SerialNumber] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PrinterStatus_TenantId_BootId",
            table: "PrinterStatus",
            columns: new[] { "TenantId", "BootId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrinterStatus_TenantId_PrinterId",
            table: "PrinterStatus",
            columns: new[] { "TenantId", "PrinterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrderData_TenantId_OrderId",
            table: "PrintOrderData",
            columns: new[] { "TenantId", "OrderId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_BackJobId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "BackJobId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_BatchId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "BatchId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_BranchId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "BranchId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_CardTypeId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "CardTypeId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_ContractId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "ContractId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_FormId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "FormId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_FrontJobId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "FrontJobId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_ModelId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "ModelId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_OrderKey",
            table: "PrintOrders",
            columns: new[] { "TenantId", "OrderKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_OriginalOrderId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "OriginalOrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_PrinterId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_PriorityId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "PriorityId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_RequestRef_ItemRef_IssueNo",
            table: "PrintOrders",
            columns: new[] { "TenantId", "RequestRef", "ItemRef", "IssueNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_RequestTypeId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "RequestTypeId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_SourceId",
            table: "PrintOrders",
            columns: new[] { "TenantId", "SourceId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintOrders_TenantId_Status_Weight_CreatedUtc",
            table: "PrintOrders",
            columns: new[] { "TenantId", "Status", "Weight", "CreatedUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintStatusHistory_TenantId_AttemptId",
            table: "PrintStatusHistory",
            columns: new[] { "TenantId", "AttemptId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintStatusHistory_TenantId_OrderId",
            table: "PrintStatusHistory",
            columns: new[] { "TenantId", "OrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintTransfers_TenantId_FromPrinterId",
            table: "PrintTransfers",
            columns: new[] { "TenantId", "FromPrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintTransfers_TenantId_OrderId",
            table: "PrintTransfers",
            columns: new[] { "TenantId", "OrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_PrintTransfers_TenantId_ToPrinterId",
            table: "PrintTransfers",
            columns: new[] { "TenantId", "ToPrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_Priorities_TenantId_Code",
            table: "Priorities",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Regions_TenantId_Code",
            table: "Regions",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ReportArchive_TenantId_ReportId",
            table: "ReportArchive",
            columns: new[] { "TenantId", "ReportId" });

        migrationBuilder.CreateIndex(
            name: "IX_ReprintRequests_TenantId_NewOrderId",
            table: "ReprintRequests",
            columns: new[] { "TenantId", "NewOrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_ReprintRequests_TenantId_OrderId",
            table: "ReprintRequests",
            columns: new[] { "TenantId", "OrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_RequestTypes_TenantId_Code",
            table: "RequestTypes",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SecurityPolicies_TenantId",
            table: "SecurityPolicies",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_Sessions_TenantId_TokenHash",
            table: "Sessions",
            columns: new[] { "TenantId", "TokenHash" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SoftwarePackages_TenantId_Component_VersionCode",
            table: "SoftwarePackages",
            columns: new[] { "TenantId", "Component", "VersionCode" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StatusLabels_TenantId_Category_Code",
            table: "StatusLabels",
            columns: new[] { "TenantId", "Category", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_TenantId_BranchId",
            table: "StockMovements",
            columns: new[] { "TenantId", "BranchId" });

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_TenantId_OrderId",
            table: "StockMovements",
            columns: new[] { "TenantId", "OrderId" });

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_TenantId_PrinterId",
            table: "StockMovements",
            columns: new[] { "TenantId", "PrinterId" });

        migrationBuilder.CreateIndex(
            name: "IX_UserModels_TenantId_ModelId",
            table: "UserModels",
            columns: new[] { "TenantId", "ModelId" });

        migrationBuilder.CreateIndex(
            name: "IX_UserModels_TenantId_UserId_ModelId",
            table: "UserModels",
            columns: new[] { "TenantId", "UserId", "ModelId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AbpAuditLogActions");

        migrationBuilder.DropTable(
            name: "AbpAuditLogExcelFiles");

        migrationBuilder.DropTable(
            name: "AbpClaimTypes");

        migrationBuilder.DropTable(
            name: "AbpEntityPropertyChanges");

        migrationBuilder.DropTable(
            name: "AbpLinkUsers");

        migrationBuilder.DropTable(
            name: "AbpOrganizationUnitRoles");

        migrationBuilder.DropTable(
            name: "AbpPermissionGrants");

        migrationBuilder.DropTable(
            name: "AbpPermissionGroups");

        migrationBuilder.DropTable(
            name: "AbpPermissions");

        migrationBuilder.DropTable(
            name: "AbpResourcePermissionGrants");

        migrationBuilder.DropTable(
            name: "AbpRoleClaims");

        migrationBuilder.DropTable(
            name: "AbpSecurityLogs");

        migrationBuilder.DropTable(
            name: "AbpSessions");

        migrationBuilder.DropTable(
            name: "AbpTenantConnectionStrings");

        migrationBuilder.DropTable(
            name: "AbpUserClaims");

        migrationBuilder.DropTable(
            name: "AbpUserDelegations");

        migrationBuilder.DropTable(
            name: "AbpUserLogins");

        migrationBuilder.DropTable(
            name: "AbpUserOrganizationUnits");

        migrationBuilder.DropTable(
            name: "AbpUserPasskeys");

        migrationBuilder.DropTable(
            name: "AbpUserPasswordHistories");

        migrationBuilder.DropTable(
            name: "AbpUserRoles");

        migrationBuilder.DropTable(
            name: "AbpUserTokens");

        migrationBuilder.DropTable(
            name: "AccessRules");

        migrationBuilder.DropTable(
            name: "ApiTransactions");

        migrationBuilder.DropTable(
            name: "BankOutbox");

        migrationBuilder.DropTable(
            name: "Deployments");

        migrationBuilder.DropTable(
            name: "ErrorLogs");

        migrationBuilder.DropTable(
            name: "FieldMappings");

        migrationBuilder.DropTable(
            name: "FormFields");

        migrationBuilder.DropTable(
            name: "ImportRuns");

        migrationBuilder.DropTable(
            name: "LicenseEvents");

        migrationBuilder.DropTable(
            name: "OperatorReviews");

        migrationBuilder.DropTable(
            name: "PrinterBranches");

        migrationBuilder.DropTable(
            name: "PrinterCommands");

        migrationBuilder.DropTable(
            name: "PrinterEvents");

        migrationBuilder.DropTable(
            name: "PrinterModels");

        migrationBuilder.DropTable(
            name: "PrinterStatus");

        migrationBuilder.DropTable(
            name: "PrintOrderData");

        migrationBuilder.DropTable(
            name: "PrintStatusHistory");

        migrationBuilder.DropTable(
            name: "PrintTransfers");

        migrationBuilder.DropTable(
            name: "ReportArchive");

        migrationBuilder.DropTable(
            name: "ReprintRequests");

        migrationBuilder.DropTable(
            name: "SecurityPolicies");

        migrationBuilder.DropTable(
            name: "Sessions");

        migrationBuilder.DropTable(
            name: "StatusLabels");

        migrationBuilder.DropTable(
            name: "StockMovements");

        migrationBuilder.DropTable(
            name: "UserModels");

        migrationBuilder.DropTable(
            name: "AbpEntityChanges");

        migrationBuilder.DropTable(
            name: "AbpOrganizationUnits");

        migrationBuilder.DropTable(
            name: "AbpRoles");

        migrationBuilder.DropTable(
            name: "AbpUsers");

        migrationBuilder.DropTable(
            name: "SoftwarePackages");

        migrationBuilder.DropTable(
            name: "ErrorCatalog");

        migrationBuilder.DropTable(
            name: "Licenses");

        migrationBuilder.DropTable(
            name: "PrintAttempts");

        migrationBuilder.DropTable(
            name: "ReportDefinitions");

        migrationBuilder.DropTable(
            name: "AbpAuditLogs");

        migrationBuilder.DropTable(
            name: "PrintOrders");

        migrationBuilder.DropTable(
            name: "ApiContracts");

        migrationBuilder.DropTable(
            name: "Branches");

        migrationBuilder.DropTable(
            name: "CardTypes");

        migrationBuilder.DropTable(
            name: "EzCadJobs");

        migrationBuilder.DropTable(
            name: "FormVersions");

        migrationBuilder.DropTable(
            name: "PrintBatches");

        migrationBuilder.DropTable(
            name: "Printers");

        migrationBuilder.DropTable(
            name: "Priorities");

        migrationBuilder.DropTable(
            name: "RequestTypes");

        migrationBuilder.DropTable(
            name: "Regions");

        migrationBuilder.DropTable(
            name: "CardModels");

        migrationBuilder.DropTable(
            name: "DataSources");

        migrationBuilder.DropTable(
            name: "Clients");

        migrationBuilder.DropTable(
            name: "AbpTenants");
    }
}
