using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Api.Contracts.Fines;
using ParkingSystem.Application.Common.Interfaces;
using ParkingSystem.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ParkingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFineRequest request, CancellationToken cancellationToken)
        {
            // Create the fine
            var fine = new Fine(request.VehiclePlateNumber, request.Amount, request.Reason, request.ParkingSlotId, request.BookingId);
            await _unitOfWork.Repository<Fine>().AddAsync(fine, cancellationToken);

            // Mark the associated booking as fined if bookingId is provided
            if (request.BookingId.HasValue)
            {
                var booking = await _unitOfWork.Repository<Booking>().GetByIdAsync(request.BookingId.Value, cancellationToken);
                if (booking != null)
                {
                    booking.MarkAsFined();
                    _unitOfWork.Repository<Booking>().Update(booking);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Ok(fine);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var fines = await _unitOfWork.Repository<Fine>()
                .Query()
                .OrderByDescending(f => f.IssuedAtUtc)
                .ToListAsync(cancellationToken);
            return Ok(fines);
        }
    }
}


