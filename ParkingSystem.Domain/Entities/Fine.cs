using ParkingSystem.Domain.Common;
using System;

namespace ParkingSystem.Domain.Entities
{
    public class Fine : BaseEntity
    {
        public string VehiclePlateNumber { get; private set; } = string.Empty;
        public DateTime IssuedAtUtc { get; private set; } = DateTime.Now;
        public decimal Amount { get; private set; }
        public string? Reason { get; private set; }
        public Guid? ParkingSlotId { get; private set; }
        public ParkingSlot? ParkingSlot { get; private set; }
        public Guid? BookingId { get; private set; }
        public Booking? Booking { get; private set; }

        private Fine() { }

        public Fine(string vehiclePlateNumber, decimal amount, string? reason, Guid? parkingSlotId = null, Guid? bookingId = null)
        {
            VehiclePlateNumber = vehiclePlateNumber;
            Amount = amount;
            Reason = reason;
            ParkingSlotId = parkingSlotId;
            BookingId = bookingId;
        }
    }
}


