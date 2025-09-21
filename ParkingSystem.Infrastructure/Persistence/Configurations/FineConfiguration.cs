using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingSystem.Domain.Entities;

namespace ParkingSystem.Infrastructure.Persistence.Configurations
{
    public class FineConfiguration : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.HasKey(f => f.Id);
            builder.Property(f => f.VehiclePlateNumber).HasMaxLength(20).IsRequired();
            builder.Property(f => f.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(f => f.Reason).HasMaxLength(200);

            builder.HasOne(f => f.ParkingSlot)
                   .WithMany()
                   .HasForeignKey(f => f.ParkingSlotId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.Booking)
                   .WithMany()
                   .HasForeignKey(f => f.BookingId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


