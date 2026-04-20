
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
		}

	}
}