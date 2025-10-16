namespace Bot.Domain.Interfaces
{
    public interface INetworkService
    {
        Task<string> GetCurrentAddressAsync();
    }
}