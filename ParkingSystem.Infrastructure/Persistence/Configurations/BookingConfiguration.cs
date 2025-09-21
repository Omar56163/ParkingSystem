using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingSystem.Domain.Entities;

namespace ParkingSystem.Infrastructure.Persistence.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.VehiclePlateNumber).HasMaxLength(20).IsRequired();
            builder.Property(b => b.StartTimeUtc).IsRequired();
            builder.Property(b => b.EndTimeUtc).IsRequired();
            builder.HasOne(b => b.ParkingSlot)
                   .WithMany()
                   .HasForeignKey(b => b.ParkingSlotId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


