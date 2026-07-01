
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
		public DbSet<WorkoutExercise> WorkoutExercises { get; set; }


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

			modelBuilder.Entity<Exercise>()
				.HasOne<User>()
				.WithMany()
				.HasForeignKey(t => t.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<WorkoutExercise>()
				.HasOne(we => we.Session)
				.WithMany(s => s.Exercises)
				.HasForeignKey(we => we.WorkoutSessionId)
				.OnDelete(DeleteBehavior.Cascade);


			modelBuilder.Entity<WorkoutExercise>()
				.HasOne(we => we.Exercise)
				.WithMany(e => e.WorkoutExercises)
				.HasForeignKey(we => we.ExerciseId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<WorkoutSet>()
				.HasOne(s => s.WorkoutExercise)
				.WithMany(we => we.Sets)
				.HasForeignKey(s => s.WorkoutExerciseId)
				.OnDelete(DeleteBehavior.Cascade);;

			modelBuilder.Entity<Goal>()
				.HasMany(g => g.Steps)
				.WithOne(s => s.Goal)
				.HasForeignKey(s => s.GoalId)
				.IsRequired();

		}

	}
}