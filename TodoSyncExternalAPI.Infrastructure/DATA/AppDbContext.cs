using Microsoft.EntityFrameworkCore;
using TodoSyncExternalAPI.Domain.Models;

namespace TodoSyncExternalAPI.Infrastructure.DATA
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Todo> Todos => Set<Todo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Todo>(entity =>
            {
                entity.ToTable("Todos");

                entity.HasKey(e => e.Id);

                // NOT auto-increment — we use the external API's Id as PK
                entity.Property(e => e.Id)
                      .ValueGeneratedNever();

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(e => e.SyncedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                // Index for common query pattern
                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Todos_UserId");
                entity.HasIndex(e => e.IsCompleted).HasDatabaseName("IX_Todos_IsCompleted");
            });
        }
       
    }
}
