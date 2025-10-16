using Bot.Infrastructure.Services;
using Polly;
using System.Text.Json;

namespace Bot.Infrastructure.Persistence.Contexts
{
    public class FileContext(PollyService pollyService) : IBotContext
    {
        public static string DATA_DIR = "./data";
        private readonly AsyncPolicy _retryPolicy = pollyService.RetryPolicy();

        static FileContext()
        {
            if (!Directory.Exists(DATA_DIR))
            {
                Directory.CreateDirectory(DATA_DIR);
            }
        }

        public async Task<T> GetValueAsync<T>(string? name = null)
        {
            name = name ?? typeof(T).Name;
            var path = GetPath<T>(name);
            T value = (T)Activator.CreateInstance(typeof(T));
            if (!File.Exists(path))
            {
                await SetValueAsync(value, name);
                return value;
            }

            return await _retryPolicy.ExecuteAsync(async () =>
            {
                var json = await File.ReadAllTextAsync(path);
                return JsonSerializer.Deserialize<T>(json) ?? value;
            });
        }

        public Task SetValueAsync<T>(T value, string? name = null)
        {
            return _retryPolicy.ExecuteAsync(() =>
            {
                var str = JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true });
                return File.WriteAllTextAsync(GetPath<T>(name), str);
            });
        }

        private string GetPath<T>(string? name = null) => Path.Combine(DATA_DIR, $"{name ?? typeof(T).Name}.json");
    }
}