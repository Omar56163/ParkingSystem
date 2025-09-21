using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ParkingSystem.Api.RealTime
{
    public class NotificationHub : Hub
    {
        public async Task SubscribeVehicle(string plateNumber)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"vehicle:{plateNumber}");
        }

        public async Task UnsubscribeVehicle(string plateNumber)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"vehicle:{plateNumber}");
        }
    }
}


