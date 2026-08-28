using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using WebConstructor.Data;

namespace WebConstructor.Services;

public sealed class UserService(Database database, IOptions<UserServiceOptions> options)
{
    public enum Results
    {
        UserAlreadyExists,
    }

    public async Task<bool> Register(
        string email,
        string password,
        CancellationToken cancellationToken
    )
    {
        email = email.ToLower();
        bool exists = await database.Users.Find(x => x.Email == email).AnyAsync(cancellationToken);
        if (exists)
        {
            return false;
        }

        User user = new()
        {
            Id = ObjectId.GenerateNewId(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, options.Value.CryptionSalt),
            Roles = [Roles.User],
        };

        await database.Users.InsertOneAsync(user, null, cancellationToken);
        return true;
    }

    public async Task<User?> Authenticate(
        string email,
        string password,
        CancellationToken cancellationToken
    )
    {
        email = email.ToLower();
        User user = await database
            .Users.Find(x => x.Email == email)
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }

        bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        return isValid ? user : null;
    }
}
