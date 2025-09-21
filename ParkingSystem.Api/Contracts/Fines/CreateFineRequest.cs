using System;

namespace ParkingSystem.Api.Contracts.Fines
{
    public class CreateFineRequest
    {
        public string VehiclePlateNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
        public Guid? ParkingSlotId { get; set; }
        public Guid? BookingId { get; set; }
    }
}


