using Polly;
using Polly.Retry;

namespace Bot.Infrastructure.Services
{
    public class PollyService
    {
        private static AsyncRetryPolicy _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMicroseconds(Math.Pow(retryAttempt, 10)));

        public AsyncPolicy RetryPolicy() => _retryPolicy;
    }
}