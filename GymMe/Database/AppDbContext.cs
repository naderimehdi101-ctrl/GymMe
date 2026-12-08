
namespace GymMe.Data;

public class AppDbContext : DbContext
{
    public DbSet<GymPlan> Plans { get; set; } = null!;
    public DbSet<Member> Members { get; set; } = null!;
    public DbSet<Membership> Memberships { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<TrainingSession> TrainingSessions { get; set; } = null!;
    public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    /*Why its protected:
    so that OnModelCreating shoulf be only inheritable by
    DbContext and classes that inherits DbContext*/
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Member
        modelBuilder.Entity<Member>()
            .HasOne(x => x.GymPlan)
            .WithMany()
            .HasForeignKey(x => x.GymPlanId)
            .OnDelete(DeleteBehavior.Restrict);
        // Membership
        modelBuilder.Entity<Membership>()
            .HasOne(x => x.Member)
            .WithMany()
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Membership>()
            .HasOne(x => x.GymPlan)
            .WithMany()
            .HasForeignKey(x => x.GymPlanId)
            .OnDelete(DeleteBehavior.Restrict);
        //User
        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();
        modelBuilder.Entity<User>()
            .Property(x => x.Role)
            .HasConversion<string>();
        //Training session
        modelBuilder.Entity<TrainingSession>()
            .HasOne(x => x.Trainer)
            .WithMany()
            .HasForeignKey(x => x.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TrainingSession>()
            .Property(x => x.Status)
            .HasConversion<string>(); 
        modelBuilder.Entity<TrainingSession>()
            .HasOne(x => x.Member)
            .WithMany()
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Restrict);  
        //Idempotency records
        modelBuilder.Entity<IdempotencyRecord>()
            .HasIndex(x => new { x.Key, x.UserId })
            .IsUnique();
        modelBuilder.Entity<IdempotencyRecord>()
            .HasIndex(x => x.ExpiresAt);  
    } 
}