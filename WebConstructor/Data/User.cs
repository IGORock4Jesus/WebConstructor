using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebConstructor.Data;

public sealed class User
{
    public ObjectId Id { get; init; }

    [BsonElement("email")]
    [BsonRequired]
    public required string Email { get; set; }

    [BsonElement("roles")]
    [BsonRequired]
    public List<string> Roles { get; set; } = [];

    [BsonElement("password-hash")]
    [BsonRequired]
    public required string PasswordHash { get; set; }
}
