using System;

namespace ParkingSystem.Api.Contracts.Bookings
{
    public class CreateBookingRequest
    {
        public Guid ParkingSlotId { get; set; }
        public string VehiclePlateNumber { get; set; } = string.Empty;
        public DateTime StartTimeUtc { get; set; }
        public int DurationHours { get; set; }
        public bool ConfirmExtend { get; set; } = false;
    }
}


