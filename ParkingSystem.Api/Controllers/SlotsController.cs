using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingSystem.Application.Common.Interfaces;
using ParkingSystem.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ParkingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SlotsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SlotsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var slots = await _unitOfWork.Repository<ParkingSlot>()
                .Query(s => s.IsActive)
                .OrderBy(s => s.Level).ThenBy(s => s.Code)
                .ToListAsync(cancellationToken);
            return Ok(slots);
        }

        // api/slots/available?startTimeUtc=...&durationHours=1&vehiclePlateNumber=...
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable([FromQuery] DateTime startTimeUtc, [FromQuery] int durationHours = 1, [FromQuery] string? vehiclePlateNumber = null, CancellationToken cancellationToken = default)
        {
            // Use the datetime as provided (local time)
            var start = startTimeUtc;
            var endTimeUtc = start.AddHours(durationHours);

            var slots = _unitOfWork.Repository<ParkingSlot>().Query(s => s.IsActive);

            // Get all active bookings that overlap with the requested time
            var bookings = _unitOfWork.Repository<Booking>().Query(b => b.Status == Domain.Enums.BookingStatus.Active
                && ((b.StartTimeUtc < endTimeUtc) && (b.EndTimeUtc > start)));

            // If vehicle plate is provided, exclude slots only if they're booked by DIFFERENT vehicles
            // This allows the same vehicle to see their own booked slots for extension
            var unavailableSlotIds = await bookings
                .Where(b => string.IsNullOrEmpty(vehiclePlateNumber) || b.VehiclePlateNumber.ToLower() != vehiclePlateNumber.ToLower())
                .Select(b => b.ParkingSlotId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var available = await slots.Where(s => !unavailableSlotIds.Contains(s.Id))
                .OrderBy(s => s.Level).ThenBy(s => s.Code)
                .ToListAsync(cancellationToken);

            return Ok(available);
        }
    }
}


