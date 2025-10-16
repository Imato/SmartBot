using Bot.Domain.Interfaces;
using Bot.Infrastructure.Configurations;
using Bot.Infrastructure.Persistence.Contexts;
using Microsoft.Extensions.Hosting;

namespace Bot.Core.Workers
{
    public class NetworkWorker(INetworkService networkService, IBotContext botContext) : BackgroundService
    {
        private readonly IBotContext _botContext = botContext;
        private readonly INetworkService _networkService = networkService;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var ip = await _networkService.GetCurrentAddressAsync();
            var config = await _botContext.GetValueAsync<BotConfiguration>();
            if (!ip.Equals(config.BotIp, StringComparison.OrdinalIgnoreCase))
            {
                config.BotIp = ip;
                await _botContext.SetValueAsync(config);
            }
            await Task.Delay(TimeSpan.FromMinutes(27), stoppingToken);
        }
    }
}