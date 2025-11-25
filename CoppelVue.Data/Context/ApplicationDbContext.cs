using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;
using Task = CoppelVue.Data.Models.Task;
using TaskStatus = CoppelVue.Data.Models.TaskStatus;

namespace CoppelVue.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Task> Tasks => Set<Task>();
        public DbSet<TaskStatus> TaskStatuses => Set<TaskStatus>();
        public DbSet<UserTask> UserTasks => Set<UserTask>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("Coppel");

            modelBuilder.Entity<Task>(entity =>
            {
                entity.HasOne(t => t.TaskStatus)
                .WithMany()
                .HasForeignKey(t => t.TaskStatusId)
                .IsRequired();
            });

            modelBuilder.Entity<UserTask>(entity =>
            {
                entity.HasOne(ut => ut.Task)
                .WithMany()
                .HasForeignKey(ut => ut.TaskId)
                .IsRequired();
            });
        }        
    }
}
