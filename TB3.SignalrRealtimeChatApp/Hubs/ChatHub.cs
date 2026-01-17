using Microsoft.AspNetCore.SignalR;

namespace TB3.SignalrRealtimeChatApp.Hubs
{
    public class ChatHub : Hub
    {
        // client send to server // receive message
        public async Task ServerReceiveMessage(string user, string message)
        {
            // server send to clients // send message
            await Clients.All.SendAsync("ClientReceiveMessage", user, message);
        }
    }
}
