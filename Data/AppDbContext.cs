using InternManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InternManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Intern> Interns { get; set; }
        public DbSet<TaskModel> Tasks { get; set; }
        public DbSet<TaskComment> TaskComments { get; set; }
        public DbSet<TaskSubmission> TaskSubmissions { get; set; }
        public DbSet<AttendanceNote> AttendanceNotes { get; set; }
        public DbSet<SupervisorTask> SupervisorTasks { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<AttendanceReport> AttendanceReports { get; set; }
        public DbSet<SavedReport> SavedReports { get; set; }
        public DbSet<AdminTask> AdminTasks { get; set; }
        public DbSet<Supervisor> Supervisors { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Meeting> Meetings { get; set; }

		public DbSet<SupervisorRatings> SupervisorRatings { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Intern>()
                .HasMany(i => i.Tasks)
                .WithMany(t => t.Interns)
                .UsingEntity(j => j.ToTable("InternTasks"));

            modelBuilder.Entity<TaskComment>()
                .HasOne(tc => tc.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskComment>()
                .HasOne(tc => tc.Intern)
                .WithMany(i => i.TaskComments)
                .HasForeignKey(tc => tc.InternId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AttendanceNote>()
                .HasOne(an => an.Intern)
                .WithMany(i => i.AttendanceNotes)
                .HasForeignKey(an => an.InternId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskSubmission>()
                .HasOne(ts => ts.Intern)
                .WithMany(i => i.TaskSubmissions)
                .HasForeignKey(ts => ts.InternId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskSubmission>()
                .HasOne(ts => ts.Task)
                .WithMany(t => t.Submissions)
                .HasForeignKey(ts => ts.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupervisorTask>()
                .HasOne(st => st.Intern)
                .WithMany(i => i.AssignedTasks)
                .HasForeignKey(st => st.InternId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupervisorTask>()
                .HasOne(st => st.Supervisor)
                .WithMany(s => s.AssignedTasks)
                .HasForeignKey(st => st.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupervisorTask>()
                .HasOne(st => st.Task)
                .WithMany(t => t.SupervisorTasks)
                .HasForeignKey(st => st.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Intern>()
                .HasOne(i => i.User)
                .WithOne(u => u.Intern)
                .HasForeignKey<Intern>(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Supervisor>()
                 .HasOne(s => s.User)
                 .WithOne(u => u.Supervisor)
                 .HasForeignKey<Supervisor>(s => s.UserId)
                 .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Admin>()
                .HasOne(a => a.User)
                .WithOne(u => u.Admin)
                .HasForeignKey<Admin>(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Meeting>()
                .HasOne(m => m.Supervisor)
                .WithMany()
                .HasForeignKey(m => m.SupervisorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<AdminTask>()
                .HasOne(at => at.Supervisor)
                .WithMany()
                .HasForeignKey(at => at.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<SupervisorRatings>()
                .HasKey(sr => new { sr.InternId, sr.SupervisorId });

            modelBuilder.Entity<SupervisorRatings>()
                .HasOne(sr => sr.Supervisor)
                .WithMany(s => s.SupervisorRatings)
                .HasForeignKey(sr => sr.SupervisorId);

            modelBuilder.Entity<SupervisorRatings>()
                .HasOne(sr => sr.Intern)
                .WithMany(i => i.SupervisorRatings)
                .HasForeignKey(sr => sr.InternId);
            modelBuilder.Entity<SupervisorRatings>()
                .Property(sr => sr.RatingData)
                .HasComputedColumnSql("CASE WHEN [InternId] IS NOT NULL THEN CAST(GETDATE() AS date) ELSE NULL END");

		}
    }
}
