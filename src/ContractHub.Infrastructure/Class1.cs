using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractHub.Infrastructure;

public class ContractHubDbContext : DbContext
{
    public ContractHubDbContext(DbContextOptions<ContractHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContractHubDbContext).Assembly);
    }
}

