using Stacker.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Stacker.Infrastructure.Persistence;

public class StackerDbContext(DbContextOptions<StackerDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<UserSkill> UserSkills { get; set; }
    public DbSet<ProjectComment> ProjectComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>().HasKey(p => p.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Skill>().HasKey(s => s.Id);
        modelBuilder.Entity<UserSkill>().HasKey(us => new { us.IdUser, us.IdSkill });
        modelBuilder.Entity<ProjectComment>().HasKey(pc => pc.Id);


        modelBuilder.Entity<Project>()
            .HasOne(p => p.Client)
            .WithMany(u => u.OwnedProjects)
            .HasForeignKey(p => p.IdClient)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.Freelancer)
            .WithMany(u => u.FreelanceProjects)
            .HasForeignKey(p => p.IdFreelancer)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProjectComment>()
            .HasOne(pc => pc.Project)
            .WithMany(p => p.Comments)
            .HasForeignKey(pc => pc.IdProject);

        modelBuilder.Entity<ProjectComment>()
            .HasOne(pc => pc.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(pc => pc.IdUser);

        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.User)
            .WithMany(u => u.Skills)
            .HasForeignKey(us => us.IdUser);

        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.Skill)
            .WithMany(s => s.Users)
            .HasForeignKey(us => us.IdSkill);
    }
}