using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace WebConstructor.Data;

public class Database
{
    private readonly MongoClient client;
    private readonly IMongoDatabase mongoDatabase;

    public IMongoCollection<User> Users { get; }
    public IMongoCollection<Application> Applications { get; }

    public Database(IOptions<DatabaseOptions> options)
    {
        this.client = new MongoClient(options.Value.ConnectionString);
        this.mongoDatabase = this.client.GetDatabase(options.Value.DatabaseName);

        this.Users = this.mongoDatabase.GetCollection<User>("users");
        this.Applications = this.mongoDatabase.GetCollection<Application>("applications");
    }
}
