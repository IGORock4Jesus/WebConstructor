using MongoDB.Bson;
using MongoDB.Driver;
using MudBlazor;
using WebConstructor.Data;
using static System.Net.Mime.MediaTypeNames;
using Application = WebConstructor.Data.Application;

namespace WebConstructor.Services;

public sealed class ApplicationService(Database database, AuthService auth, ISnackbar snackbar)
    : ICrudService<Application>
{
    public async Task<GridData<Application>> GetList(
        GridState<Application> state,
        CancellationToken cancellationToken
    )
    {
        try
        {
            ObjectId userId = await auth.GetUserId();
            IFindFluent<Application, Application> query = database.Applications.Find(x =>
                x.UserId == userId
            );
            long totalCount = await query.CountDocumentsAsync(cancellationToken);
            // TODO: add filters
            List<Application> items = await query
                .Skip(state.Page * state.PageSize)
                .Limit(state.PageSize)
                .ToListAsync(cancellationToken);
            return new GridData<Application> { Items = items, TotalItems = (int)totalCount };
        }
        catch (Exception ex)
        {
            _ = snackbar.Add(ex.Message, Severity.Error);
            return new();
        }
    }

    public async Task Delete(ObjectId id)
    {
        throw new NotImplementedException();
    }

    public async Task<Application?> Get(ObjectId id)
    {
        try
        {
            ObjectId userId = await auth.GetUserId();
            Application? application = await database
                .Applications.Find(x => x.UserId == userId && x.Id == id)
                .FirstOrDefaultAsync();
            if (application is null)
            {
                snackbar.Add("Application is not found", Severity.Warning);
                return null;
            }

            snackbar.Add("Application is loaded");
            return application;
        }
        catch (Exception ex)
        {
            snackbar.Add(ex.Message, Severity.Error);
            return null;
        }
    }
}
