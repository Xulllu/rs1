using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class TicketTypeConfiguration : IEntityTypeConfiguration<TicketTypeEntity>
{
    //Configures the TicketTypeEntity for the database context.Name and description cofigurations.
    //isRowVersion() - this tells SQL servcer to auto-manage the concurrency token and reject simeultaneous overselling updates.
    public void Configure(EntityTypeBuilder<TicketTypeEntity> builder)
    {
        builder.ToTable("TicketTypes");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(TicketTypeEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Description)
            .HasMaxLength(TicketTypeEntity.Constraints.DescriptionMaxLength);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasOne(x => x.Event)
            .WithMany(e => e.TicketTypes)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}