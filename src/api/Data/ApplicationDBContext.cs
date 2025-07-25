using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions) {}
    
    public DbSet<JobApplicationForm> JobApplicationForms { get; set; }
    public DbSet<JobApplicationFile> JobApplicationFiles { get; set; }
    public DbSet<InternshipApplicationForm> InternshipApplicationForms { get; set; }
    public DbSet<InternshipApplicationFile> InternshipApplicationFiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobApplicationForm>().ToTable("JobApplications").UseTpcMappingStrategy();
        modelBuilder.Entity<InternshipApplicationForm>().ToTable("InternshipApplications").UseTpcMappingStrategy();
        
        modelBuilder.Entity<JobApplicationFile>()
            .HasOne(f => f.JobApplicationForm)
            .WithMany(f => f.Files)
            .HasForeignKey(f => f.JobApplicationFormId);

        modelBuilder.Entity<InternshipApplicationFile>()
            .HasOne(f => f.InternshipApplicationForm)
            .WithMany(f => f.Files)
            .HasForeignKey(f => f.InternshipApplicationFormId);

        base.OnModelCreating(modelBuilder);
    }
}