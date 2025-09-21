using ParkingSystem.Domain.Common;
using ParkingSystem.Domain.Enums;
using System;

namespace ParkingSystem.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public Guid ParkingSlotId { get; private set; }
        public ParkingSlot? ParkingSlot { get; private set; }

        public string VehiclePlateNumber { get; private set; } = string.Empty;
        public DateTime StartTimeUtc { get; private set; }
        public DateTime EndTimeUtc { get; private set; }
        public BookingStatus Status { get; private set; } = BookingStatus.Active;

        private Booking() { }

        public Booking(Guid parkingSlotId, string vehiclePlateNumber, DateTime startTimeUtc, TimeSpan duration)
        {
            ParkingSlotId = parkingSlotId;
            VehiclePlateNumber = vehiclePlateNumber;
            StartTimeUtc = startTimeUtc;
            EndTimeUtc = startTimeUtc.Add(duration);
        }

        public TimeSpan Remaining() => EndTimeUtc - DateTime.Now;

        public void Extend(TimeSpan additionalDuration)
        {
            EndTimeUtc = EndTimeUtc.Add(additionalDuration);
            Touch();
        }

        public void Expire()
        {
            Status = BookingStatus.Expired;
            Touch();
        }

        public void Cancel()
        {
            Status = BookingStatus.Cancelled;
            Touch();
        }

        public void MarkAsFined()
        {
            Status = BookingStatus.Fined;
            Touch();
        }
    }
}


