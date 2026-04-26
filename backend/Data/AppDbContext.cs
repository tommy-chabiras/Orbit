
using Microsoft.EntityFrameworkCore;
using backend.Models.Entities;

namespace backend.Data
{
	public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
	{
		public DbSet<Todo> Todos { get; set; }
		public DbSet<User> Users { get; set; }
		public DbSet<ChecklistEntry> ChecklistEntries { get; set; }
		public DbSet<ChecklistCompletion> ChecklistCompletions { get; set; }
		public DbSet<ActivityLog> ActivityLogs { get; set; }
		public DbSet<Exercise> Exercises { get; set; }
		public DbSet<WorkoutSession> WorkoutSessions { get; set; }
		public DbSet<WorkoutSet> WorkoutSets { get; set; }
		public DbSet<Goal> Goals { get; set; }
		public DbSet<GoalStep> GoalSteps { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Todo>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(t => t.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ChecklistEntry>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(t => t.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ChecklistCompletion>()
				.HasOne<ChecklistEntry>()
				.WithMany()
				.HasForeignKey(t => t.ChecklistEntryId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ActivityLog>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(t => t.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<WorkoutSet>()
				.HasOne<WorkoutSession>()
				.WithMany()
				.HasForeignKey(w => w.WorkoutSessionId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<WorkoutSet>()
				.HasOne<Exercise>()
				.WithMany()
				.HasForeignKey(w => w.ExerciseId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Exercise>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(e => e.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<WorkoutSession>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(w => w.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<User>()
				.HasMany(u => u.Goals)
				.WithOne(g => g.User)
				.IsRequired();

			modelBuilder.Entity<Goal>()
				.HasMany(g => g.Steps)
				.WithOne(s => s.Goal)
				.IsRequired();

		}

	}
}