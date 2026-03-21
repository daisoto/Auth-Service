using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<LoginPolicy> LoginPolicies => Set<LoginPolicy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.Login).IsUnique();
            builder.Property(u => u.Login).IsRequired().HasMaxLength(50);
            builder.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<LoginPolicy>(builder =>
        {
            builder.HasKey(p => p.UserId);
            builder.Property(p => p.FailedAttempts).IsRequired();
        });
    }
}