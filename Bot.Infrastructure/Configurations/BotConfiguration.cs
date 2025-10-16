namespace Bot.Infrastructure.Configurations
{
    public class BotConfiguration
    {
        public static string LOCAL_IP = "0.0.0.0";
        public string BotIp { get; set; } = LOCAL_IP;
    }
}