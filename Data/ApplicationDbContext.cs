using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using FYPProject.Models;

namespace FYPProject.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Presentation> Presentations { get; set; } = null!;
        public DbSet<GeneratedImage> GeneratedImages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var isSqlServer = Database.IsSqlServer();
            var nowSql = isSqlServer ? "GETDATE()" : "datetime('now')";

            // Presentation configuration
            builder.Entity<Presentation>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Title).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Topic).IsRequired().HasMaxLength(500);
                entity.Property(p => p.SlidesJson).HasColumnName("Content").IsRequired();
                entity.Property(p => p.Status).HasDefaultValue("draft");
                entity.Property(p => p.CreatedAt).HasDefaultValueSql(nowSql);
                
                // Relationship with ApplicationUser
                entity.HasOne<ApplicationUser>()
                    .WithMany(u => u.Presentations)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // GeneratedImage configuration
            builder.Entity<GeneratedImage>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Prompt).IsRequired().HasMaxLength(500);
                entity.Property(g => g.ImageUrl).IsRequired();
                entity.Property(g => g.Status).HasDefaultValue("completed");
                entity.Property(g => g.CreatedAt).HasDefaultValueSql(nowSql);
                entity.Property(e => e.UserEmail).HasColumnName("UserEmail").HasMaxLength(256);
                
                // Relationship with Presentation
                entity.HasOne<Presentation>()
                    .WithMany(p => p.Images)
                    .HasForeignKey(g => g.PresentationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}