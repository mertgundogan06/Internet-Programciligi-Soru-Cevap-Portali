using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SoruCevapPortali.Hubs
{
    public class GenelHub : Hub
    {
        private static int _onlineCount = 0;
        public static int OnlineCount => _onlineCount;

        public override async Task OnConnectedAsync()
        {
            Interlocked.Increment(ref _onlineCount);

            if (Context.User != null && Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Adminler");
            }

            await Clients.Group("Adminler").SendAsync("OnlineSayisi", _onlineCount);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Interlocked.Decrement(ref _onlineCount);
            await Clients.Group("Adminler").SendAsync("OnlineSayisi", _onlineCount);
            await base.OnDisconnectedAsync(exception);
        }

        [Authorize(Roles = "Admin")]
        public async Task DuyuruGonder(string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj)) return;
            await Clients.All.SendAsync("Duyuru", mesaj.Trim(), Context.User.Identity.Name);
        }
    }
}
