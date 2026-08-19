using Microsoft.EntityFrameworkCore;
using RBBH.TestAutomation.Core.Domain;
using RBBH.TestAutomation.Core.Domain.Enums;

namespace RBBH.TestAutomation.Core.Infrastructure;

public class TestForgeDbContext(DbContextOptions<TestForgeDbContext> options) : DbContext(options)
{
    public DbSet<TestGroup> Groups => Set<TestGroup>();
    public DbSet<TestScenario> Scenarios => Set<TestScenario>();
    public DbSet<ScheduleConfig> Schedules => Set<ScheduleConfig>();
    public DbSet<RunResult> RunResults => Set<RunResult>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TestGroup>(e =>
        {
            e.ToTable("tf_groups");
            e.HasKey(x => x.Id);
            e.Property(x => x.Naziv).HasMaxLength(200).IsRequired();
            e.Property(x => x.Opis).HasMaxLength(2000);
            e.Property(x => x.Boja).HasMaxLength(20);
            e.Property(x => x.Tag).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.KreiranOd).HasMaxLength(100);
            e.Property(x => x.IzmjenjenOd).HasMaxLength(100);
            e.Property(x => x.NotificationConfigJson).HasColumnType("text");
            e.HasOne(x => x.ParentGroup)
                .WithMany(x => x.ChildGroups)
                .HasForeignKey(x => x.ParentGroupId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.Scenarios)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Schedules)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.RunResults)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<TestScenario>(e =>
        {
            e.ToTable("tf_scenarios");
            e.HasKey(x => x.Id);
            e.Property(x => x.Naziv).HasMaxLength(200).IsRequired();
            e.Property(x => x.Tip).HasMaxLength(30).IsRequired();
            e.Property(x => x.Target).HasMaxLength(500);
            e.Property(x => x.KreiranOd).HasMaxLength(100);
            e.Property(x => x.RunSequentially).HasDefaultValue(false);
        });

        b.Entity<ScheduleConfig>(e =>
        {
            e.ToTable("tf_schedules");
            e.HasKey(x => x.Id);
            e.Property(x => x.CronExpression).HasMaxLength(100).IsRequired();
            e.Property(x => x.Timezone).HasMaxLength(60);
        });

        b.Entity<ApiKey>(e =>
        {
            e.ToTable("tf_api_keys");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.KeyHash).HasMaxLength(128).IsRequired();
            e.Property(x => x.Prefix).HasMaxLength(12).IsRequired();
            e.Property(x => x.CreatedBy).HasMaxLength(100);
            e.HasIndex(x => x.KeyHash).IsUnique();
        });

        b.Entity<RunResult>(e =>
        {
            e.ToTable("tf_run_results");
            e.HasKey(x => x.Id);
            e.Property(x => x.State).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.TriggerType).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.OptionsJson).HasColumnType("text");
            e.Property(x => x.DetailsJson).HasColumnType("text");
        });
    }
}
