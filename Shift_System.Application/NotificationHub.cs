using Microsoft.AspNetCore.SignalR;

namespace Shift_System.Application
{
    public class NotificationHub : Hub
    {
        // İstemcilerle haberleşmek için metodlar ekleyebilirsiniz
        public async Task SendNotification(string userId, string message)
        {
            // Belirli bir kullanıcıya mesaj gönder
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }
    }
}
