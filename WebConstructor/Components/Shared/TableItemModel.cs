using System.Linq.Expressions;

namespace WebConstructor.Components.Shared;

public record class TableItemModel<T>(string Title, Expression<Func<T, object>> Selector);
