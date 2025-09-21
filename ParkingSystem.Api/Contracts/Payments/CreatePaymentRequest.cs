using System;

namespace ParkingSystem.Api.Contracts.Payments
{
    public class CreatePaymentRequest
    {
        public Guid BookingId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
    }
}


