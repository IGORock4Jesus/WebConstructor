namespace WebConstructor.Services;

public sealed class StackExcangeOptions
{
    public required string Username { get; init; }
    public required string Password { get; init; }
    public required string Host { get; init; }
    public required ushort Port { get; init; }
    public required string Prefix { get; init; }
}
