using Core.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace Infrastructure.Persistence.SqlServer.Context.Configuration;

public abstract class AuditableEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : AuditableEntity {
    public virtual void Configure(EntityTypeBuilder<TEntity> builder) {
        // Clave primaria para la clase base
        builder.HasKey(a => a.Id);

        builder.Property(r => r.Id)
            .HasValueGenerator<SequentialGuidValueGenerator>();

        // Configuramos el campo CreatedDate para que se asigne automáticamente con la fecha actual
        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("GETDATE()")
            .IsRequired();

        // UpdatedDate será opcional (nullable) y solo se actualizará cuando se modifique el registro
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
    }
}
