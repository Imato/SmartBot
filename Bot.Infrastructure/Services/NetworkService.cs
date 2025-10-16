using Bot.Domain.Interfaces;

namespace Bot.Infrastructure.Services
{
    public class NetworkService(IHttpClientFactory httpClientFactory, PollyService pollyService) : INetworkService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly PollyService _pollyService = pollyService;

        public async Task<string> GetCurrentAddressAsync()
        {
            return await _pollyService.RetryPolicy().ExecuteAsync(async () =>
            {
                using var httpClient = _httpClientFactory.CreateClient();
                return await httpClient.GetStringAsync("http://ipv4.icanhazip.com/");
            });
        }
    }
}