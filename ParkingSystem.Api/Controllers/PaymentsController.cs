using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Api.Contracts.Payments;
using ParkingSystem.Application.Common.Interfaces;
using ParkingSystem.Domain.Entities;
using ParkingSystem.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ParkingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
        {
            var booking = await _unitOfWork.Repository<Booking>().GetByIdAsync(request.BookingId, cancellationToken);
            if (booking == null) return NotFound("Booking not found");

            var payment = new Payment(request.BookingId, request.Amount, request.Currency);
            payment.MarkCompleted(Guid.NewGuid().ToString());

            await _unitOfWork.Repository<Payment>().AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Ok(payment);
        }
    }
}


