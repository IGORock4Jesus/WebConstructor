using System.Text.Json;
using StackExchange.Redis;

namespace WebConstructor.Services;

public sealed class NotificationService : IDisposable
{
    private readonly ISubscriber subscriber;
    private readonly IServiceScope scope;
    private readonly IDatabase database;
    private const string ChannelName = "data_updates_channel";
    public event Action<string, object>? OnDataChanged;

    public NotificationService(IServiceProvider serviceProvider)
    {
        this.scope = serviceProvider.CreateScope();
        IConnectionMultiplexer redis =
            this.scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>();
        this.database = redis.GetDatabase(14578304);
        this.subscriber = redis.GetSubscriber();

        this.subscriber.Subscribe(RedisChannel.Literal(ChannelName), HandleNotification);
    }

    private void HandleNotification(RedisChannel channel, RedisValue message)
    {
        UpdateMessage? payload = JsonSerializer.Deserialize<UpdateMessage>(
            (ReadOnlySpan<byte>)message!
        );
        if (payload is not null)
        {
            this.OnDataChanged?.Invoke(payload.Type, payload.Data);
        }
    }

    public async Task Notify(string type, object data)
    {
        UpdateMessage payload = new(type, data);
        string json = JsonSerializer.Serialize(payload);

        _ = await this.subscriber.PublishAsync(RedisChannel.Literal(ChannelName), json);
    }

    public void Dispose()
    {
        this.subscriber.Unsubscribe(RedisChannel.Literal(ChannelName), HandleNotification);
        this.scope.Dispose();
    }

    public record UpdateMessage(string Type, object Data);
}
