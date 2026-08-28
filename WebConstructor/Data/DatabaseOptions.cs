namespace WebConstructor.Data;

public sealed class DatabaseOptions
{
    public required string ConnectionString { get; init; }
    public required string DatabaseName { get; init; }
}
