using MongoDB.Bson;
using MudBlazor;

namespace WebConstructor.Services;

public interface ICrudService<T>
{
    Task Delete(ObjectId id);
    Task<GridData<T>> GetList(GridState<T> state, CancellationToken cancellationToken);
}
