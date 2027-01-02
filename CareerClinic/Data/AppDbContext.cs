using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CareerClinic.Models;

namespace CareerClinic.Data;
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<UserPortfolio> UserPortfolios { get; set; }
    public DbSet<UserEducation> UserEducations { get; set; }
    public DbSet<UserExperience> UserExperiences { get; set; }
    public DbSet<UserProject> UserProjects { get; set; }
    public DbSet<UserSkill> UserSkills { get; set; }
    public DbSet<UserCertificate> UserCertificates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserProfile>()
            .HasIndex(p => p.Email)
            .IsUnique();

        // ApplicationUser -> UserProfile (1:1)
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // ApplicationUser -> UserPortfolio (1:N)
        modelBuilder.Entity<ApplicationUser>()
            .HasMany(u => u.UserPortfolios)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserPortfolio>(entity =>
        {
            entity.HasMany(p => p.Educations)
                .WithOne(e => e.UserPortfolio)
                .HasForeignKey(e => e.UserPortfolioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(p => p.Experiences)
                .WithOne(e => e.UserPortfolio)
                .HasForeignKey(e => e.UserPortfolioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(p => p.Projects)
                .WithOne(pr => pr.UserPortfolio)
                .HasForeignKey(pr => pr.UserPortfolioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(p => p.Skills)
                .WithOne(s => s.UserPortfolio)
                .HasForeignKey(s => s.UserPortfolioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(p => p.Certificates)
                .WithOne(c => c.UserPortfolio)
                .HasForeignKey(c => c.UserPortfolioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}