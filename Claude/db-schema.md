# Database Schema Reference — DIT DIARY PORTAL

Oracle Database. Main user/schema: `DIT_DIARY`.
Some tables use no schema qualifier (legacy tables).

---

## Tables With Schema `DIT_DIARY`

| Table | Entity Class | DbSet Name | Key | Notes |
|-------|-------------|-----------|-----|-------|
| `PROJECTS_MASTER` | `ProjectsMaster` | `ProjectsMaster` | `ProjectId` (int, identity) | `ProjectCode` = Oracle trigger-generated |
| `PROJECT_MILESTONE_DETAILS` | `ProjectMilestone` | `ProjectMilestones` | `MilestoneId` (int, identity) | `MilestoneCode` = Oracle trigger-generated |
| `PROJECT_ISSUE_DETAILS` | `ProjectIssue` | `ProjectIssues` | `IssueId` (int, identity) | `IssueCode` = Oracle trigger-generated |
| `PROJECT_RESOURCE_DETAILS` | `ProjectResource` | `ProjectResources` | `ResourceId` (int, identity) | `ResourceCode` = Oracle trigger-generated |
| `DOCUMENT` | `Document` | `Documents` | `DocId` (int, identity) | `DocCode` = Oracle trigger-generated; `FileContent` = byte[] BLOB |
| `APPLICATION_INVENTORY` | `ApplicationInventory` | `ApplicationInventories` | — | — |
| `FMS_DETAILS` | `FmsDetail` | `FmsDetails` | — | Vendor FMS contracts |
| `GROUP_MASTER` | `GroupMaster` | `GroupMasters` | `GroupCode` | `AppCode` links to `ProjectCode` |
| `GROUP_MEMBER_MASTER` | `GroupMemberMaster` | `GroupMemberMasters` | Composite: `(GroupCode, PfNumber)` | `Status` = "ACTIVE" |

---

## Tables Without Schema Qualifier (Legacy)

| Table | Entity Class | DbSet Name | Key | Notes |
|-------|-------------|-----------|-----|-------|
| `PROJECT_MASTER` | `ProjectMaster` | `ProjectMasters` | — | Legacy flat, 81 cols, bulk Excel only; cost as string |
| `MANPOWER_DETAILS` | `ManpowerDetail` | `ManpowerDetail` | `PF_NO` (string) | 29 HR fields |
| `BUDGET_UTILIZATION` | `BudgetUtilization` | `BudgetUtilizations` | — | Fresh/Spill/Total/Actual budget per vertical per month |
| `NETWORK_INVENTORY` | `NetworkInventory` | `NetworkInventories` | — | 27 fields for branch network config |
| `SMS_EXPENDITURE` | `SmsExpenditure` | `SmsExpenditures` | — | `YEAR_VAL`, `MONTH_NAME`, `SMS_SENT`, `EXPENDITURE_INCURRED`, `INCOME_EARNED`, `PROFIT_LOSS` |
| `SOCIAL_MEDIA` | `SocialMedia` | `SocialMedia` | — | `SCREENSHOT` stored as string (not BLOB); `STATUS` = "Resolved" or "Pending" |
| `PMS_TICKET_STATUS` | `PmsTicket` | `PmsTickets` | — | `IS_RELEASED_TO_PROD` defaults "N" |
| `HYPER_AUTOMATION_DETAILS` | `ProcessDetail` | `HyperAutomationDetails` | — | — |
| `AMC_ATS` | `AmcAts` | `AmcAtsEntries` | — | `AMC_ATC` field = "AMC" or other (ATS) |
| `AUDIT_IS` | `AuditIs` | `AuditIs` | — | Date fields stored as string due to Oracle type mismatch |
| `AUDIT_RBI` | `AuditRbi` | `AuditRbi` | — | `DATE_OF_ENTRY` as `DateTime?` |
| `RBI_ITE_DATA` | `RbiIteData` | `RbiIteData` | — | Global class (no namespace) |
| `VERTICAL_MAPPING_RBI_ITE` | `VerticalMappingRbiIte` | `VerticalMappings` | — | `status_code` 101–110 = Open/Closed logic |
| `DEPARTMENTS` | `Department` | `Departments` | — | — |
| `SECTIONS` | `Section` | `Sections` | — | FK → Department |
| `EMPLOYEE_MASTER` | `EmployeeMaster` | `EmployeeMasters` | — | FK → Section → Department |

---

## Connection Strings (appsettings.json)

| Key | Host | Port | Service | User |
|-----|------|------|---------|------|
| `OracleDb` (ACTIVE) | localhost | 1521 | orcl | DIT_DIARY |
| `UATConn_New` | 172.27.206.146 | 1525 | ORCL19 | DIT_DIARY |
| `LiveConn` | (empty) | — | — | — |

**WARNING**: Plaintext passwords stored in appsettings.json (Security Issue S1).

---

## Oracle-Specific Patterns

### Trigger-Generated Codes
All `*Code` fields (ProjectCode, MilestoneCode, IssueCode, ResourceCode, DocCode) are populated by Oracle INSERT triggers. EF Core cannot insert them — they're marked `ValueGeneratedOnAddOrUpdate`. Must call `ReloadAsync()` to read them back after save.

### Raw ADO.NET in AuditService
`AuditService` bypasses EF Core and uses Dapper with a raw `OracleConnection` for RBI audit queries. The connection string is pulled directly from `IConfiguration`.

### Cascade Deletes
Project cascade delete (deleting a project + all its milestones, issues, resources, documents) uses an **EF Core transaction** in `ProjectMasterService`. Not DB-level cascade constraints.
