using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ProjectMaster> ProjectMasters { get; set; }
        public DbSet<ProjectsMaster> ProjectsMaster { get; set; } // Fixed: added closing } and ;

        // Project Child Tables
        public DbSet<ProjectMilestone> ProjectMilestones { get; set; }
        public DbSet<ProjectIssue> ProjectIssues { get; set; }
        public DbSet<ProjectResource> ProjectResources { get; set; }
        public DbSet<Document> Documents { get; set; }

        // Other Tables
        public DbSet<Department> Departments { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<EmployeeMaster> EmployeeMasters { get; set; }
        public DbSet<RbiIteData> RbiIteData { get; set; }
        public DbSet<AuditIs> AuditIs { get; set; }
        public DbSet<VerticalMappingRbiIte> VerticalMappings { get; set; }
        public DbSet<AuditRbi> AuditRbi { get; set; }
        public DbSet<ManpowerDetail> ManpowerDetail { get; set; }
        public DbSet<BudgetUtilization> BudgetUtilizations { get; set; }
        public DbSet<FmsDetail> FmsDetails { get; set; }
        public DbSet<AmcAts> AmcAtsEntries { get; set; }
        public DbSet<ApplicationInventory> ApplicationInventories { get; set; }
        public DbSet<SmsExpenditure> SmsExpenditures { get; set; }
        public DbSet<NetworkInventory> NetworkInventories { get; set; }
        public DbSet<PmsTicket> PmsTickets { get; set; }
        public DbSet<SocialMedia> SocialMedia { get; set; }
        public DbSet<ProcessDetail> HyperAutomationDetails { get; set; }

        public DbSet<GroupMaster> GroupMasters { get; set; }
        public DbSet<GroupMemberMaster> GroupMemberMasters { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Parent Table Mapping
            modelBuilder.Entity<ProjectsMaster>().ToTable("PROJECTS_MASTER", "DIT_DIARY");

            modelBuilder.Entity<ProjectMilestone>(entity =>
            {
                entity.ToTable("PROJECT_MILESTONE_DETAILS", "DIT_DIARY");

                // Identity column
                entity.Property(p => p.MilestoneId).ValueGeneratedOnAdd();

                // Mark as Virtual/Computed column so EF Core doesn't include it in INSERT/UPDATE
                entity.Property(p => p.MilestoneCode).ValueGeneratedOnAddOrUpdate();
            });

            // Issue Mapping
            modelBuilder.Entity<ProjectIssue>(entity =>
            {
                entity.ToTable("PROJECT_ISSUE_DETAILS", "DIT_DIARY");
                entity.Property(p => p.IssueId).ValueGeneratedOnAdd();
                entity.Property(p => p.IssueCode).ValueGeneratedOnAddOrUpdate(); // Virtual
            });

            // Resource Mapping
            modelBuilder.Entity<ProjectResource>(entity =>
            {
                entity.ToTable("PROJECT_RESOURCE_DETAILS", "DIT_DIARY");
                entity.Property(p => p.ResourceId).ValueGeneratedOnAdd();
                entity.Property(p => p.ResourceCode).ValueGeneratedOnAddOrUpdate(); // Virtual
            });

            // Document Mapping
            modelBuilder.Entity<Document>(entity =>
            {
                entity.ToTable("DOCUMENT", "DIT_DIARY");
                entity.Property(p => p.DocId).ValueGeneratedOnAdd();
                entity.Property(p => p.DocCode).ValueGeneratedOnAddOrUpdate(); // Virtual
            });

            // Identity/Sequence Column Configurations
            modelBuilder.Entity<ProjectIssue>().Property(p => p.IssueId).ValueGeneratedOnAdd();
            modelBuilder.Entity<ProjectResource>().Property(p => p.ResourceId).ValueGeneratedOnAdd();
            modelBuilder.Entity<Document>().Property(p => p.DocId).ValueGeneratedOnAdd();

            // Child Tables - Ensure these match your SQL 'CREATE TABLE' statements exactly
            modelBuilder.Entity<ProjectMilestone>().ToTable("PROJECT_MILESTONE_DETAILS", "DIT_DIARY");
            modelBuilder.Entity<ProjectIssue>().ToTable("PROJECT_ISSUE_DETAILS", "DIT_DIARY");
            modelBuilder.Entity<ProjectResource>().ToTable("PROJECT_RESOURCE_DETAILS", "DIT_DIARY");
            modelBuilder.Entity<Document>().ToTable("DOCUMENT", "DIT_DIARY");

            // Configure Virtual/Trigger-generated Columns to prevent ORA-54013
            modelBuilder.Entity<ProjectsMaster>().Property(p => p.ProjectCode).ValueGeneratedOnAddOrUpdate();
            modelBuilder.Entity<ProjectMilestone>().Property(p => p.MilestoneCode).ValueGeneratedOnAddOrUpdate();
            modelBuilder.Entity<ProjectIssue>().Property(p => p.IssueCode).ValueGeneratedOnAddOrUpdate();
            modelBuilder.Entity<ProjectResource>().Property(p => p.ResourceCode).ValueGeneratedOnAddOrUpdate();
            modelBuilder.Entity<Document>().Property(p => p.DocCode).ValueGeneratedOnAddOrUpdate();

            base.OnModelCreating(modelBuilder);

            // Define Composite Key for Member Master
            modelBuilder.Entity<GroupMemberMaster>()
                .HasKey(gm => new { gm.GroupCode, gm.PfNumber });
        }

        public async Task<List<ProjectGroupDetailDto>> GetProjectMemberDetailsAsync()
        {
            var query = from p in ProjectsMaster
                        join g in GroupMasters on p.ProjectCode equals g.AppCode
                        join m in GroupMemberMasters on g.GroupCode equals m.GroupCode
                        where g.IsActive == 1 && m.Status == "ACTIVE"
                        select new ProjectGroupDetailDto
                        {
                            ProjectCode = p.ProjectCode,
                            ProjectName = p.ProjectName,
                            GroupName = g.GroupName,
                            MemberName = m.MemberName,
                            PfNumber = m.PfNumber
                        };

            return await query.ToListAsync();
        }
    }
}