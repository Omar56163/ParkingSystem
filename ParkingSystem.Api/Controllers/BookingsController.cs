using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingSystem.Api.Contracts.Bookings;
using ParkingSystem.Application.Common.Interfaces;
using ParkingSystem.Domain.Entities;
using ParkingSystem.Domain.Enums;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ParkingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken cancellationToken)
        {
            if (request.DurationHours <= 0)
                return BadRequest("DurationHours must be > 0");

            // Parse the datetime as local time (not UTC)
            var start = DateTime.Parse(request.StartTimeUtc.ToString());
            var end = start.AddHours(request.DurationHours);

            // Check for existing active booking overlap
            var existing = await _unitOfWork.Repository<Booking>()
                .Query(b => b.ParkingSlotId == request.ParkingSlotId && b.Status == BookingStatus.Active && ((b.StartTimeUtc < end) && (b.EndTimeUtc > start)))
                .OrderByDescending(b => b.EndTimeUtc)
                .FirstOrDefaultAsync(cancellationToken);

            if (existing != null)
            {
                // Offer extension if same slot currently booked by same vehicle
                if (!request.ConfirmExtend || !string.Equals(existing.VehiclePlateNumber, request.VehiclePlateNumber, StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new
                    {
                        message = "Slot is already booked. Confirm to extend existing booking.",
                        existingBookingId = existing.Id,
                        currentEndTimeUtc = existing.EndTimeUtc
                    });
                }

                existing.Extend(TimeSpan.FromHours(request.DurationHours));
                _unitOfWork.Repository<Booking>().Update(existing);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Ok(existing);
            }

            var booking = new Booking(request.ParkingSlotId, request.VehiclePlateNumber, start, TimeSpan.FromHours(request.DurationHours));
            await _unitOfWork.Repository<Booking>().AddAsync(booking, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var booking = await _unitOfWork.Repository<Booking>().GetByIdAsync(id, cancellationToken);
            if (booking == null) return NotFound();
            return Ok(booking);
        }

        [HttpPost("cleanup")]
        public async Task<IActionResult> CleanupOldBookings(CancellationToken cancellationToken)
        {
            var oldExpired = await _unitOfWork.Repository<Booking>()
                .Query(b => b.EndTimeUtc < DateTime.Now && b.Status == Domain.Enums.BookingStatus.Active)
                .ToListAsync(cancellationToken);
            
            foreach (var booking in oldExpired)
            {
                booking.Expire();
            }
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Ok(new { message = $"Cleaned up {oldExpired.Count} expired bookings" });
        }

        [HttpGet("debug/active")]
        public async Task<IActionResult> GetActiveBookings(CancellationToken cancellationToken)
        {
            var activeBookings = await _unitOfWork.Repository<Booking>()
                .Query(b => b.Status == Domain.Enums.BookingStatus.Active)
                .Select(b => new { 
                    b.Id, 
                    b.VehiclePlateNumber, 
                    b.StartTimeUtc, 
                    b.EndTimeUtc,
                    MinutesUntilExpiry = (int)EF.Functions.DateDiffMinute(DateTime.Now, b.EndTimeUtc),
                    IsExpired = b.EndTimeUtc < DateTime.Now
                })
                .ToListAsync(cancellationToken);
            
            return Ok(new { 
                count = activeBookings.Count,
                bookings = activeBookings,
                currentTime = DateTime.Now
            });
        }

        [HttpGet("debug/expired")]
        public async Task<IActionResult> GetExpiredBookings(CancellationToken cancellationToken)
        {
            var expiredBookings = await _unitOfWork.Repository<Booking>()
                .Query(b => b.Status == Domain.Enums.BookingStatus.Expired && 
                           b.EndTimeUtc >= DateTime.Now.AddHours(-24)) // Only show bookings expired within last 24 hours
                .Select(b => new { 
                    b.Id, 
                    b.VehiclePlateNumber, 
                    b.StartTimeUtc, 
                    b.EndTimeUtc,
                    b.ParkingSlotId,
                    MinutesSinceExpiry = (int)EF.Functions.DateDiffMinute(b.EndTimeUtc, DateTime.Now),
                    IsExpired = true
                })
                .ToListAsync(cancellationToken);
            
            return Ok(new { 
                count = expiredBookings.Count,
                bookings = expiredBookings,
                currentTime = DateTime.Now
            });
        }
    }
}


