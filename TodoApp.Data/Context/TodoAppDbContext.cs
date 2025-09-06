using Microsoft.EntityFrameworkCore;
using TodoApp.Data.Entities;
using TaskStatusEntity = TodoApp.Data.Entities.TaskStatus;

namespace TodoApp.Data.Context
{
    public class TodoAppDbContext : DbContext
    {
        public TodoAppDbContext(DbContextOptions<TodoAppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<TodoTask> TodoTasks { get; set; }
        public DbSet<TodoTaskCategory> TodoTaskCategories { get; set; }
        public DbSet<TaskStatusEntity> TaskStatuses { get; set; }
        public DbSet<TaskTimeTracking> TaskTimeTrackings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Configure Role entity
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Configure UserRole entity (Many-to-Many)
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId });
                entity.Property(e => e.AssignedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.User)
                    .WithMany(e => e.UserRoles)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Role)
                    .WithMany(e => e.UserRoles)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure TodoTask entity
            modelBuilder.Entity<TodoTask>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.User)
                    .WithMany(e => e.TodoTasks)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Category)
                    .WithMany(e => e.TodoTasks)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Status)
                    .WithMany(e => e.TodoTasks)
                    .HasForeignKey(e => e.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure TodoTaskCategory entity
            modelBuilder.Entity<TodoTaskCategory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Configure TaskStatus entity
            modelBuilder.Entity<TaskStatusEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Configure TaskTimeTracking entity
            modelBuilder.Entity<TaskTimeTracking>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.TodoTask)
                    .WithMany(e => e.TimeTrackings)
                    .HasForeignKey(e => e.TodoTaskId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Status)
                    .WithMany(e => e.TaskTimeTrackings)
                    .HasForeignKey(e => e.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin", Description = "کاربر ادمین", CreatedAt = DateTime.UtcNow },
                new Role { Id = 2, Name = "User", Description = "کاربر عادی", CreatedAt = DateTime.UtcNow },
                new Role { Id = 3, Name = "Manager", Description = "مدیر نرم‌افزار", CreatedAt = DateTime.UtcNow }
            );

            // Seed Categories
            modelBuilder.Entity<TodoTaskCategory>().HasData(
                new TodoTaskCategory { Id = 1, Title = "Debugging", Description = "Debug related tasks", Color = "#007bff", CreatedAt = DateTime.UtcNow },
                new TodoTaskCategory { Id = 2, Title = "Develop", Description = "App development tasks", Color = "#28a745", CreatedAt = DateTime.UtcNow },
                new TodoTaskCategory { Id = 3, Title = "Testing", Description = "App testing tasks", Color = "#ffc107", CreatedAt = DateTime.UtcNow },
                new TodoTaskCategory { Id = 4, Title = "DevOps", Description = "CI/CD operations", Color = "#dc3545", CreatedAt = DateTime.UtcNow }
            );

            // Seed Task Statuses
            modelBuilder.Entity<TaskStatusEntity>().HasData(
                new TaskStatusEntity { Id = 1, Name = "To Do", Description = "Task is not started yet", Color = "#6c757d", CreatedAt = DateTime.UtcNow },
                new TaskStatusEntity { Id = 2, Name = "In Progress", Description = "Task is currently being worked on", Color = "#007bff", CreatedAt = DateTime.UtcNow },
                new TaskStatusEntity { Id = 3, Name = "Done", Description = "Task is completed", Color = "#28a745", CreatedAt = DateTime.UtcNow },
                new TaskStatusEntity { Id = 4, Name = "Blocked", Description = "Task is blocked and cannot proceed", Color = "#dc3545", CreatedAt = DateTime.UtcNow },
                new TaskStatusEntity { Id = 5, Name = "On Hold", Description = "Task is temporarily paused", Color = "#ffc107", CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
