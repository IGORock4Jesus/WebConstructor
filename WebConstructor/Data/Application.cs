using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using WebConstructor.Services;

namespace WebConstructor.Data;

public sealed class Application : ICrudModel
{
    public ObjectId Id { get; init; }

    [BsonElement("name")]
    [BsonRequired]
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public required string Name { get; set; }

    [BsonElement("user_id")]
    [BsonRequired]
    public required ObjectId UserId { get; set; }
}
