using Microsoft.EntityFrameworkCore;
using ParkingSystem.Domain.Entities;
using ParkingSystem.Infrastructure.Persistence;

namespace ParkingSystem.Api.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(ParkingDbContext context)
        {
            if (await context.ParkingSlots.AnyAsync())
                return;

            var slots = new List<ParkingSlot>();
            
            // Level 1: A1-A10
            for (int i = 1; i <= 10; i++)
            {
                slots.Add(new ParkingSlot($"A{i}", 1));
            }
            
            // Level 2: B1-B10
            for (int i = 1; i <= 10; i++)
            {
                slots.Add(new ParkingSlot($"B{i}", 2));
            }
            
            // Level 3: C1-C10
            for (int i = 1; i <= 10; i++)
            {
                slots.Add(new ParkingSlot($"C{i}", 3));
            }

            context.ParkingSlots.AddRange(slots);
            await context.SaveChangesAsync();
        }
    }
}
