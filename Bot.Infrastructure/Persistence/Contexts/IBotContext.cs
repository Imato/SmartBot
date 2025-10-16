namespace Bot.Infrastructure.Persistence.Contexts
{
    public interface IBotContext
    {
        Task<T> GetValueAsync<T>(string? name = null);

        Task SetValueAsync<T>(T value, string? name = null);
    }
}