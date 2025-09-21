using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ParkingSystem.Api.RealTime;
using ParkingSystem.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ParkingSystem.Api.Services
{
    public class BookingExpiryNotifier : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<BookingExpiryNotifier> _logger;
        private readonly DateTime _startTime;

        public BookingExpiryNotifier(IServiceProvider serviceProvider, IHubContext<NotificationHub> hubContext, ILogger<BookingExpiryNotifier> logger)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            _logger = logger;
            _startTime = DateTime.Now;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Clean up old expired bookings on startup
            await CleanupExpiredBookings();
            _logger.LogInformation("BookingExpiryNotifier initialized and cleanup completed");
            
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();

                    // First, clean up any old expired bookings
                    await CleanupExpiredBookings();

                    // Only notify when booking expires in 5 minutes or less
                    var threshold = DateTime.Now.AddMinutes(5);
                    var expiring = await db.Bookings
                        .Where(b => b.EndTimeUtc <= threshold && b.EndTimeUtc > DateTime.Now)
                        .Select(b => new { b.VehiclePlateNumber, MinutesLeft = (int)EF.Functions.DateDiffMinute(DateTime.Now, b.EndTimeUtc) })
                        .ToListAsync(stoppingToken);

                    // Debug: Log all active bookings
                    var allActive = await db.Bookings
                        .Where(b => b.Status == Domain.Enums.BookingStatus.Active)
                        .Select(b => new { b.VehiclePlateNumber, b.EndTimeUtc, MinutesLeft = (int)EF.Functions.DateDiffMinute(DateTime.Now, b.EndTimeUtc) })
                        .ToListAsync(stoppingToken);
                    
                    _logger.LogInformation($"DEBUG: Found {allActive.Count} total active bookings");
                    foreach (var booking in allActive)
                    {
                        _logger.LogInformation($"DEBUG: Active booking - Vehicle: {booking.VehiclePlateNumber}, Ends: {booking.EndTimeUtc}, Minutes left: {booking.MinutesLeft}");
                    }

                    if (expiring.Any())
                    {
                        _logger.LogInformation($"Found {expiring.Count} bookings expiring soon");
                        
                        // Only send notifications if we've been running for at least 2 minutes (to avoid old notifications)
                        if (DateTime.Now.Subtract(_startTime).TotalMinutes >= 2)
                        {
                            foreach (var item in expiring)
                            {
                                _logger.LogInformation($"Sending notification for vehicle {item.VehiclePlateNumber}, expires in {item.MinutesLeft} minutes");
                                await _hubContext.Clients.Group($"vehicle:{item.VehiclePlateNumber}")
                                    .SendAsync("ParkingExpiring", new { minutes = item.MinutesLeft }, stoppingToken);
                            }
                        }
                        else
                        {
                            _logger.LogInformation("Skipping notifications during initialization period");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in BookingExpiryNotifier");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }

        private async Task CleanupExpiredBookings()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();
                
                // Mark old expired bookings as expired
                var oldExpired = await db.Bookings
                    .Where(b => b.EndTimeUtc < DateTime.Now && b.Status == Domain.Enums.BookingStatus.Active)
                    .ToListAsync();
                
                foreach (var booking in oldExpired)
                {
                    booking.Expire();
                }
                
                if (oldExpired.Any())
                {
                    await db.SaveChangesAsync();
                    _logger.LogInformation($"Cleaned up {oldExpired.Count} expired bookings");
                }

                // Also remove very old bookings (older than 24 hours) to prevent database bloat
                var veryOldBookings = await db.Bookings
                    .Where(b => b.EndTimeUtc < DateTime.Now.AddHours(-24))
                    .ToListAsync();
                
                if (veryOldBookings.Any())
                {
                    db.Bookings.RemoveRange(veryOldBookings);
                    await db.SaveChangesAsync();
                    _logger.LogInformation($"Removed {veryOldBookings.Count} very old bookings");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired bookings");
            }
        }
    }
}


