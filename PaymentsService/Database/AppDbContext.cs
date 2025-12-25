using Microsoft.EntityFrameworkCore;

internal class AppDbContext : DbContext
{
    public DbSet<Account> Accounts { get; set; }
    public DbSet<PaymentInboxMessage> Inbox { get; set; }
    public DbSet<PaymentOutboxMessage> Outbox { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.UserId).IsUnique();
            e.Property(a => a.Balance).HasColumnType("decimal(18,2)");
        });
        modelBuilder.Entity<PaymentInboxMessage>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.Id).ValueGeneratedNever();
        });
        modelBuilder.Entity<PaymentOutboxMessage>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.Id).ValueGeneratedOnAdd();
        });
    }
}