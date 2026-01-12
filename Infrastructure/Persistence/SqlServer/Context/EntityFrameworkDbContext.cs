using Core.Entities;
using Core.Entities.Base;
using Infrastructure.Persistence.SqlServer.Context.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.SqlServer.Context;
public class EntityFrameworkDbContext : DbContext {
    public EntityFrameworkDbContext(DbContextOptions<EntityFrameworkDbContext> options) : base(options) { }

    public DbSet<UserEntity> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Ignore<AuditableEntity>();

        modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
    }
}
