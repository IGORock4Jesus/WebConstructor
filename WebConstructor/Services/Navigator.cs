using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace WebConstructor.Services;

public sealed class Navigator : IDisposable
{
    private readonly Stack<string> history = [];
    private readonly NavigationManager navigationManager;

    public void Go(string path)
    {
        navigationManager.NavigateTo(path);
    }

    public void Back()
    {
        this.navigationManager.LocationChanged -= this.NavigationManager_LocationChanged;
        this.navigationManager.NavigateTo(this.history.Pop());
        this.navigationManager.LocationChanged += this.NavigationManager_LocationChanged;
    }

    public Navigator(NavigationManager navigationManager)
    {
        this.navigationManager = navigationManager;
        this.navigationManager.LocationChanged += this.NavigationManager_LocationChanged;

        this.history.Push(navigationManager.Uri);
    }

    private void NavigationManager_LocationChanged(object? sender, LocationChangedEventArgs e)
    {
        this.history.Push(navigationManager.Uri);
    }

    public void Dispose()
    {
        this.navigationManager.LocationChanged -= this.NavigationManager_LocationChanged;
    }
}
