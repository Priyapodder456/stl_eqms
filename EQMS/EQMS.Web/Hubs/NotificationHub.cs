using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EQMS.Hubs
{
    public class NotificationHub : Hub
    {

        public async Task SendMessage(List<int> User_list, string message)
        {
            await Clients.All.SendAsync("ReceiveMessageHandler", User_list, message);
        }
    }
}
