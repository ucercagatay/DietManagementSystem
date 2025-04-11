using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Domain.Common;

namespace DietManagementSystem.Persistence.Context;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Dietitian> Dietitians => Set<Dietitian>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<DietPlan> DietPlans => Set<DietPlan>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<DietPlanMeals> DietPlanMeals => Set<DietPlanMeals>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<IAuditableEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<AppUser>(entity =>
        {
            entity.HasOne(e => e.DietitianProfile)
                .WithOne(d => d.User)
                .HasForeignKey<Dietitian>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ClientProfile)
                .WithOne(c => c.User)
                .HasForeignKey<Client>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Dietitian>(entity =>
        {
            entity.Property(d => d.Profession).IsRequired().HasMaxLength(100);
        });
        builder.Entity<DietPlan>(entity =>
        {
            entity.HasOne(dp => dp.Dietitian)
                .WithMany(d => d.DietPlans)
                .HasForeignKey(dp => dp.DietitianId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(dp => dp.Client)
                .WithMany(c => c.DietPlans)
                .HasForeignKey(dp => dp.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<DietPlanMeals>(entity =>
        {
            entity.ToTable("DietPlanMeals");

            entity.HasKey(e => new { e.DietPlanId, e.MealId });

            entity.HasOne(e => e.DietPlan)
                .WithMany(dp => dp.DietPlanMeals)
                .HasForeignKey(e => e.DietPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Meal)
                .WithMany(m => m.DietPlanMeals)
                .HasForeignKey(e => e.MealId)
                .OnDelete(DeleteBehavior.Cascade);
        });


    }

}