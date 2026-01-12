using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.SqlServer.Context.Configuration;
public class UserEntityConfiguration : AuditableEntityConfiguration<UserEntity> {
    public override void Configure(EntityTypeBuilder<UserEntity> builder) {
        base.Configure(builder);

        // Tabla
        builder.ToTable("Users");

        // Propiedades
        builder.Property(x => x.UserName).HasMaxLength(20).IsRequired();
    }
}
