using MongoDB.Bson;

namespace WebConstructor.Services;

public interface ICrudModel
{
    ObjectId Id { get; }
}
