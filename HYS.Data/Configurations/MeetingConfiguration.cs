using HYS.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MeetingEntityConfiguration : IEntityTypeConfiguration<MeetingEntity>
{
    public void Configure(EntityTypeBuilder<MeetingEntity> builder)
    {
        builder.HasKey(m => m.Id);             
        builder.Property(m => m.Id)
               .ValueGeneratedOnAdd();        

        builder.Property(m => m.ParticipantIds)
               .IsRequired();

        builder.Property(m => m.StartTime)
               .IsRequired();

        builder.Property(m => m.EndTime)
               .IsRequired();
    }
}