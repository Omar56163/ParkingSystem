using ParkingSystem.Domain.Common;
using ParkingSystem.Domain.Enums;
using System;

namespace ParkingSystem.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid BookingId { get; private set; }
        public Booking? Booking { get; private set; }

        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = "USD";
        public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
        public DateTime? PaidAtUtc { get; private set; }
        public string? Reference { get; private set; }

        private Payment() { }

        public Payment(Guid bookingId, decimal amount, string currency)
        {
            BookingId = bookingId;
            Amount = amount;
            Currency = currency;
        }

        public void MarkCompleted(string reference)
        {
            Status = PaymentStatus.Completed;
            Reference = reference;
            PaidAtUtc = DateTime.UtcNow;
            Touch();
        }

        public void MarkFailed()
        {
            Status = PaymentStatus.Failed;
            Touch();
        }
    }
}


