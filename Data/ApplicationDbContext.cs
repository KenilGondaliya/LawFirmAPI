using Microsoft.EntityFrameworkCore;
using LawFirmAPI.Models;

namespace LawFirmAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Authentication & Authorization
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }

        // Firm & Settings
        public DbSet<Firm> Firms { get; set; }
        public DbSet<UserFirm> UserFirms { get; set; }
        public DbSet<FirmSettings> FirmSettings { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // Contacts
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactType> ContactTypes { get; set; }
        public DbSet<ContactAddress> ContactAddresses { get; set; }
        public DbSet<ContactPhone> ContactPhones { get; set; }
        public DbSet<ContactEmail> ContactEmails { get; set; }
        public DbSet<ContactRelationship> ContactRelationships { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContactTag> ContactTags { get; set; }

        // Matters
        public DbSet<Matter> Matters { get; set; }
        public DbSet<MatterType> MatterTypes { get; set; }
        public DbSet<MatterStage> MatterStages { get; set; }
        public DbSet<PracticeArea> PracticeAreas { get; set; }
        public DbSet<MatterParty> MatterParties { get; set; }
        public DbSet<MatterNote> MatterNotes { get; set; }
        public DbSet<MatterTimeline> MatterTimelines { get; set; }

        // Tasks
        public DbSet<Models.Task> Tasks { get; set; }
        public DbSet<Models.TaskStatus> TaskStatuses { get; set; }
        public DbSet<TaskPriority> TaskPriorities { get; set; }
        public DbSet<TaskAssignee> TaskAssignees { get; set; }
        public DbSet<TaskComment> TaskComments { get; set; }
        public DbSet<TaskAttachment> TaskAttachments { get; set; }
        public DbSet<TaskReminder> TaskReminders { get; set; }

        // Documents
        public DbSet<Document> Documents { get; set; }
        public DbSet<Folder> Folders { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<DocumentVersion> DocumentVersions { get; set; }
        public DbSet<DocumentShare> DocumentShares { get; set; }
        public DbSet<DocumentComment> DocumentComments { get; set; }

        // Calendar
        public DbSet<CalendarEvent> CalendarEvents { get; set; }
        public DbSet<EventAttendee> EventAttendees { get; set; }
        public DbSet<EventReminder> EventReminders { get; set; }
        public DbSet<EventRecurrence> EventRecurrences { get; set; }

        // Billing
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillStatus> BillStatuses { get; set; }
        public DbSet<BillItem> BillItems { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // Communications
        public DbSet<Communication> Communications { get; set; }
        public DbSet<CommunicationThread> CommunicationThreads { get; set; }
        public DbSet<CommunicationRecipient> CommunicationRecipients { get; set; }
        public DbSet<CommunicationAttachment> CommunicationAttachments { get; set; }

        // Dashboard
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<RecentActivity> RecentActivities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite keys
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<UserFirm>()
                .HasKey(uf => new { uf.UserId, uf.FirmId });

            modelBuilder.Entity<ContactTag>()
                .HasKey(ct => new { ct.ContactId, ct.TagId });

            modelBuilder.Entity<TaskAssignee>()
                .HasKey(ta => new { ta.TaskId, ta.UserId });

            modelBuilder.Entity<EventAttendee>()
                .HasKey(ea => new { ea.EventId, ea.UserId });

            // Configure indexes for performance
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.Token)
                .IsUnique();

            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.Email);

            modelBuilder.Entity<Contact>()
                .HasIndex(c => new { c.FirstName, c.LastName });

            modelBuilder.Entity<Matter>()
                .HasIndex(m => m.MatterNumber)
                .IsUnique();

            modelBuilder.Entity<Matter>()
                .HasIndex(m => new { m.FirmId, m.Status });

            modelBuilder.Entity<Bill>()
                .HasIndex(b => b.BillNumber)
                .IsUnique();

            modelBuilder.Entity<Models.Task>()
                .HasIndex(t => t.DueDate);

            modelBuilder.Entity<CalendarEvent>()
                .HasIndex(ce => new { ce.StartDateTime, ce.EndDateTime });

            modelBuilder.Entity<RecentActivity>()
                .HasIndex(ra => new { ra.FirmId, ra.CreatedAt });

            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });

            // Configure relationships with cascade delete behaviors
            modelBuilder.Entity<User>()
                .HasMany(u => u.UserRoles)
                .WithOne(ur => ur.User)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contact>()
                .HasMany(c => c.Addresses)
                .WithOne(a => a.Contact)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contact>()
                .HasMany(c => c.Phones)
                .WithOne(p => p.Contact)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contact>()
                .HasMany(c => c.Emails)
                .WithOne(e => e.Contact)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Matter>()
                .HasMany(m => m.MatterParties)
                .WithOne(mp => mp.Matter)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Matter>()
                .HasMany(m => m.Tasks)
                .WithOne(t => t.Matter)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Models.Task>()
                .HasMany(t => t.Comments)
                .WithOne(c => c.Task)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasMany(d => d.Versions)
                .WithOne(v => v.Document)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Bill>()
                .HasMany(b => b.BillItems)
                .WithOne(bi => bi.Bill)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Bill>()
                .HasMany(b => b.Payments)
                .WithOne(p => p.Bill)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure self-referencing relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.CreatedByUser)
                .WithMany()
                .HasForeignKey(u => u.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.Task>()
                .HasOne(t => t.ParentTask)
                .WithMany(t => t.SubTasks)
                .HasForeignKey(t => t.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Folder>()
                .HasOne(f => f.ParentFolder)
                .WithMany(f => f.SubFolders)
                .HasForeignKey(f => f.ParentFolderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}